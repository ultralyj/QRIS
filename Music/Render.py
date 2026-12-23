"""Offline score rendering, ambience and mastering utilities for QRIS."""
from pathlib import Path
import argparse, json, math, os, re, struct, subprocess
import numpy as np
import soundfile as sf
from scipy import signal as sig
from scipy.ndimage import maximum_filter1d, uniform_filter1d
from Score import HERE, BOOK, HARMONY

ROOT=HERE.parent
TMP=ROOT/'.work/mix'
SOUNDS=ROOT/'Assets/Resources/Sounds'
FONT=Path(os.getenv('QRIS_FONT',ROOT/'../../marryme/film/assets/soundfont/MuseScore_General_Lite.sf3')).resolve()
SR=48_000
TAU=2*math.pi
CUES=json.loads((HERE/'cues.json').read_text())['cues']
TMP.mkdir(parents=True,exist_ok=True)
SOUNDS.mkdir(parents=True,exist_ok=True)

def call(cmd):
    return subprocess.run(list(map(str,cmd)),text=True,capture_output=True,check=True)

def notices():
    with FONT.open('rb') as f:data=f.read(65536)
    fields=[]
    for tag in (b'INAM',b'IENG',b'ICOP',b'ICMT'):
        if tag not in data:continue
        offset=data.index(tag)+4
        size=struct.unpack_from('<I',data,offset)[0]
        fields.append(data[offset+4:offset+4+size].decode('utf-8').strip('\x00 \n'))
    (ROOT/'docs/MuseScore-General-Lite.txt').write_text('\n\n'.join(fields)+'\n')

def voices(name):
    raw=TMP/(name+'-dry.wav')
    command=['fluidsynth','-n','-i','-q','-F',raw,'-r',SR,'-T','wav','-O','float',
        '-g',.58,'-R',1,'-C',1,'-o','synth.reverb.level=0.18','-o','synth.reverb.room-size=0.74',
        '-o','synth.reverb.damp=0.57',FONT,HERE/'MIDI'/(name+'.mid')]
    done=call(command)
    if done.stderr:print(done.stderr)
    print('Rendered',name,flush=True)

def filter_audio(a,freq,mode='lowpass',order=2):
    return sig.sosfilt(sig.butter(order,freq,mode,fs=SR,output='sos').astype('f'),a,axis=0)

def rms(a):return np.sqrt(np.mean(a*a))
def frames(seconds):return round(seconds*SR)
def axis(seconds):return np.arange(frames(seconds),dtype='d')/SR
def sine(freq,t):return np.sin(TAU*freq*t)
def hz(n):return 440*2**((n-69)/12)
def db(x):return 10**(x/20)
def at(a,mono,when=0,volume=1,pan=0):
    start=frames(when)
    length=min(len(mono),len(a)-start)
    if length<=0:return
    a[start:start+length,0]+=mono[:length]*(volume*math.sqrt(1-pan))
    a[start:start+length,1]+=mono[:length]*(volume*math.sqrt(1+pan))

def hall(a,seconds=4.5,send=.34,seed=420,early=.031):
    # Split the late tail into three diffusion bands. A small wooden room
    # precedes the long, dark decay so the near piano remains articulate.
    rng=np.random.default_rng(seed)
    tm=axis(seconds).astype('f')
    b=np.zeros_like(a)
    for ch in range(2):
        noise=rng.standard_normal(len(tm),dtype='f')
        ir=filter_audio(noise,6700)*np.exp(-tm*11/seconds)*.53
        ir+=filter_audio(noise,2300)*np.exp(-tm*6.42/seconds)*.75
        ir+=filter_audio(noise,635)*np.exp(-tm*5.62/seconds)*.94
        ir=filter_audio(ir,138,'highpass')
        ir*=np.minimum(1,np.maximum(0,(tm-early)/.093))
        ir/=np.sqrt(np.sum(ir*ir))
        for k,vol in enumerate([.35,-.31,.21,.15,-.12,.085]):
            ir[frames(early*(1+(.55+.008*ch)*k)+.004*ch)]+=vol
        src=a[:,ch]*.67+a[:,1-ch]*.33
        b[:,ch]=sig.oaconvolve(src,ir,'full')[:len(src)]
    return a+b*(send*rms(a)/max(.0000001,rms(b)))

def air_strings(cue,source,rng):
    # Several moving partials bloom in the breath between notes. This layer
    # is drawn directly from the harmony, with no recorded voice or sample.
    name=cue['id']
    part=BOOK[name];level=rms(source)
    v=np.zeros_like(source)
    for i,shape in enumerate(part.chords.split()):
        if i>30:break
        begin=cue['bars'][i]
        length=cue['bars'][i+1]-begin+1.89
        x=axis(length)
        chords=HARMONY[shape]
        curve=part.curve[i//4]
        for j,n in enumerate((chords[1],chords[3],chords[4]+12,chords[5]+12)):
            drift=rng.uniform(-.028,.028)
            freq=hz(n);wave=np.zeros(len(x),'f')
            for k in range(2):
                phase=TAU*(x*(freq+drift+(k-.5)*freq*.0017)+rng.uniform(0,.16))
                phase+=.058*np.sin(x*TAU*rng.uniform(3.32,4.14)+j)
                wave+=np.sin(phase)+.17*np.sin(2.002*phase)+.06*np.sin(3*phase)
            env=np.sin(np.pi*np.clip(x/length,0,1))**1.93
            amp=[.38,.55,.31,.09][j]*(.85+.35*curve)
            at(v,wave*env,begin,amp,rng.uniform(-.68,.68))
    weights={'Prelude':.113,'WestWind':.099,'Window':.045,'Rail':.139,
           'Tide':.15,'North':.225,'Table':.065,'Lantern':.142}
    return source+v*(level*weights.get(name,.083)/rms(v))

def meter(file):
    raw=call(['ffmpeg','-hide_banner','-nostats','-i',file,'-af','ebur128=peak=true','-f','null','-']).stderr
    summary=raw.split('Summary:')[-1]
    def value(key):return float(re.search(key+r':\s*(-?[\d.]+)',summary).group(1))
    info=json.loads(call(['ffprobe','-v','error','-show_entries','format=duration,bit_rate:stream=sample_rate,channels,codec_name',
                                '-of','json',file]).stdout)
    stream=next(x for x in info['streams'] if 'sample_rate' in x)
    return dict(I=value('I'),TP=value('Peak'),LRA=value('LRA'),
                sample_rate=int(stream['sample_rate']),channels=stream['channels'],
                codec=stream['codec_name'],duration=round(float(info['format']['duration']),4))

def limiter(w,ceiling=-1.58):
    # 4 ms of look-ahead, linked stereo peak detection with a slow second release.
    limit=db(ceiling)
    local=np.max(np.abs(w),axis=1)
    pk=np.maximum(limit,maximum_filter1d(local,size=frames(.024)))
    gain=uniform_filter1d(limit/pk,size=frames(.014))
    slow=uniform_filter1d(maximum_filter1d(1-gain,size=frames(.105)),size=frames(.128))
    return w*np.minimum(gain,1-.42*slow)[:,None]

def master(w,dest,target=-14.7,lra=9.2):
    temp=dest.with_name(dest.stem+'-pre.wav')
    sf.write(temp,w,SR,subtype='FLOAT')
    reading=meter(temp)
    # Phrase-level compression/expansion over seconds, then the much shorter
    # linked limiter. Keep the sound of the attack and the pedal release.
    if abs(reading['LRA']-lra)>1.6:
        noise_floor=rms(w)*.18
        energy=np.mean(w*w,axis=1)
        env=np.sqrt(np.maximum(noise_floor**2,uniform_filter1d(energy,size=frames(2.3))))
        q=np.clip(lra/reading['LRA']-1,-.33,.24)
        w=w*((env/rms(w))**q)[:,None]
        sf.write(temp,w,SR,subtype='FLOAT');reading=meter(temp)
    w=w*db(target-reading['I'])
    out=limiter(w,-1.84)
    sf.write(dest,out,SR,subtype='PCM_24')
    check=meter(dest)
    if abs(check['I']-target)>.24:
        out=limiter(out*db(target-check['I']),-1.84)
        sf.write(dest,out,SR,subtype='PCM_24')
        check=meter(dest)
    temp.unlink()
    return check

def encode(source,dest,title='',bitrate='224k',num=0):
    call(['ffmpeg','-loglevel','error','-y','-i',source,'-ar',SR,'-ac',2,'-codec:a','libmp3lame',
            '-b:a',bitrate,'-metadata','title='+title,'-metadata','album=QRIS · 风从海上来',
            '-metadata','track='+str(num),'-metadata','artist=QRIS',dest])

def polish(index,cue):
    name=cue['id'];raw=TMP/(name+'-dry.wav')
    if not raw.exists():voices(name)
    w,sr=sf.read(raw,dtype='float32');assert sr==SR
    size=cue['loopSamples']
    w=np.pad(w[:size+frames(5)],((0,max(0,size+frames(5)-len(w))),(0,0)))
    w=filter_audio(w,34,'highpass',2)
    w=.7*w+.31*filter_audio(w,2800)+.11*filter_audio(w,[86,196],'bandpass')
    w-=.13*filter_audio(w,[2010,3740],'bandpass')
    # Tame hard hammer transients, leave their early reflections in the room.
    w=np.tanh(w*3.7)/3.7
    rng=np.random.default_rng(263+index)
    w=air_strings(cue,w,rng)
    amounts={'North':.59,'Window':.28,'Prelude':.49,'Answer':.38,'Tide':.55,
             'Table':.44,'WestWind':.46,'Lantern':.52,'Rail':.445}
    space=amounts.get(name,.41)
    w=hall(w,4.4 if space<.45 else 5.25,space,seed=432+index)
    # Fold the room tail around the exact musical boundary. Leading and
    # trailing micro-ramps suppress a click even if the playback device seeks.
    remainder=w[size:]
    w=w[:size].copy()
    w[:len(remainder)]+=remainder*np.linspace(1,0,len(remainder),dtype='f')[:,None]
    m=frames(.035);w[:m]*=np.linspace(0,1,m)[:,None];w[-m:]*=np.linspace(1,0,m)[:,None]
    masterfile=TMP/(name+'.wav')
    check=master(w,masterfile)
    gamefile=SOUNDS/(name+'.mp3')
    encode(masterfile,gamefile,cue['title'],num=index+1)
    check2=meter(gamefile)
    report={'master':check,'game':check2,'seconds':cue['seconds']}
    (TMP/(name+'.json')).write_text(json.dumps(report,indent=2))
    print(f"{name:10} I {check['I']:5.1f} / {check2['I']:5.1f}, LRA {check['LRA']:4.1f} / {check2['LRA']:4.1f}, peak {check2['TP']:4.1f} dBTP, {check2['duration']:6.2f}s",flush=True)

if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('tracks',nargs='*')
    parser.add_argument('--dry',action='store_true')
    parser.add_argument('--fresh',action='store_true')
    args=parser.parse_args()
    notices()
    for i,cue in enumerate(CUES):
        n=cue['id']
        if args.tracks and n not in args.tracks:continue
        if args.fresh or args.dry:voices(n)
        if not args.dry:polish(i,cue)
