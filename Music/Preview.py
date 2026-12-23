"""Mix the edit from Unity frame events. All times in the edit are 60 Hz ticks."""
from pathlib import Path
import csv,json,subprocess
import soundfile as sf
import numpy as np
from scipy import signal
from Render import ROOT,TMP,SOUNDS,SR,master,meter,db,frames,call

FILM=ROOT/'.work/film'
EDIT=ROOT/'tools/preview.tsv'
OUT=ROOT/'Builds'/'QRIS-preview.mp4'
RATE=60
stride=SR//RATE
beds={
    'Title':('Surf',.23),'W0':('Surf',.19),'S0':('City',.057),
    'W1':('Field',.08),'W2':('Air',.17),'S2':('Surf',.16),
    'W3':('City',.115),'S3':('City',.065),'W4':('Rainfall',.26),
    'W5':('Field',.125),'S5':('Rainfall',.16),'W6':('City',.12),
    'W7':('Air',.19),'W8':('Depth',.27),'End':('Surf',.18)}
gains=dict(lift=.24,wood=.53,step=.51,land=.34,slush=.63,grass=.54,
    resolve=.38,wind=.54,chord=.52,turn=.4,page=.39,hush=.33,snow=.73,
    bird=.94,puppy=.57,tone1=.63,tone2=.68,tone3=.71,china=.38,bloom=.52,
    fire=.41,splash=.78,train=.73,parasol=.72,echo=.56)

def source(name):
    path=TMP/(name+'.wav')
    if not path.exists():path=SOUNDS/(name+'.wav')
    if not path.exists():path=SOUNDS/(name+'.mp3')
    w,sr=sf.read(path,dtype='float32',always_2d=True)
    assert sr==SR and w.shape[1]==2
    return w

def read():
    rows=[]
    with EDIT.open() as f:
        for row in csv.reader(f,delimiter='\t'):
            if row[0].startswith('#'):continue
            rows.append((row[0],int(row[1]),int(row[2])))
    with (FILM/'events.tsv').open() as f:
        fx=list(csv.DictReader(f,delimiter='\t'))
    return rows,fx

def insert(bus,x,at,gain):
    start=max(0,at)
    end=min(len(bus),at+len(x))
    if end<=start:return
    bus[start:end]+=x[start-at:end-at]*gain

def mix(rows,events):
    length=sum(row[2] for row in rows)*stride
    track=source('WestWind')
    assert abs(len(track)-length)<SR//30
    music=np.zeros((length,2),'f')
    music[:min(length,len(track))]=track[:length]
    foley=np.zeros_like(music)
    air=np.zeros_like(music)
    cues={}
    frame=0;count=0
    for i,(screen,start,size) in enumerate(rows):
        when=frame*stride
        loc,gain=beds[screen]
        if screen=='W8' and start>900:loc,gain='Air',.136
        if screen=='W4' and 1000<start<2100:gain=.126
        if screen=='W3' and start>2600:gain=.058
        span=size*stride
        bed=source(loc)
        begin=frames(i*1.34)%len(bed)
        fade=frames(.64)
        n=span+2*fade
        portion=np.take(bed,np.arange(begin,begin+n),axis=0,mode='wrap')
        env=np.ones(n,'f')
        env[:2*fade]=np.sin(np.linspace(0,np.pi/2,2*fade))**2
        env[-2*fade:]=np.cos(np.linspace(0,np.pi/2,2*fade))**2
        insert(air,portion*env[:,None],when-fade,gain)
        for e in events:
            off=int(e['frame'])-start
            if e['screen']!=screen or off<0 or off>=size:continue
            name=e['sound']
            # The game is still going when a cut arrives. Carry a little of
            # each tail into the next scene but no footsteps from the cut.
            if name not in cues:cues[name]=source(name)
            pitch=float(e['pitch'])
            fx=cues[name]
            if abs(1-pitch)>.001:
                fx=signal.resample_poly(fx,100,round(100*pitch),axis=0)
            pan=float(e['pan'])
            panvec=np.sqrt(np.array([1-pan,1+pan],'f')).reshape(1,2)
            level=gains.get(name,.6)*float(e['gain'])
            insert(foley,fx*panvec,when+off*stride,level)
            count+=1
        if i==13: # wheels are already rolling at the cut
            rumble=source('train')[frames(1.83):frames(1.83)+span+fade].copy()
            rumble[:fade]*=np.linspace(0,1,fade)[:,None]
            rumble[-fade:]*=np.linspace(1,0,fade)[:,None]
            insert(foley,rumble,when,.31)
        frame+=size
    for key,bus in [('music',music),('foley',foley),('air',air)]:
        sf.write(FILM/(key+'.wav'),bus,SR,subtype='PCM_24')
    w=music+foley+air
    w[:frames(.32)]*=np.linspace(0,1,frames(.32))[:,None]
    w[-frames(2.81):]*=np.sin(np.linspace(np.pi/2,0,frames(2.81)))[:,None]**1.4
    print('Foley events',count,'Frames',frame,flush=True)
    proof=master(w,FILM/'mix.wav',-14.8,9)
    print('Pre-mux',proof,flush=True)
    return proof

def mux(rows):
    OUT.parent.mkdir(exist_ok=True)
    wanted=sum(row[2] for row in rows)
    picture=FILM/'picture.mp4'
    meta=json.loads(call(['ffprobe','-v','error','-select_streams','v:0','-show_entries',
        'stream=nb_frames,width,height,avg_frame_rate','-of','json',picture]).stdout)['streams'][0]
    assert int(meta['nb_frames'])==wanted and meta['avg_frame_rate']=='60/1',meta
    cmd=['ffmpeg','-y','-nostdin','-v','error','-i',picture,'-i',FILM/'mix.wav',
         '-map','0:v','-map','1:a','-c:v','libx264','-preset','medium','-threads','6','-crf','18',
         '-maxrate','16M','-bufsize','32M','-pix_fmt','yuv420p','-profile:v','high',
         '-c:a','aac','-b:a','256k','-ar','48000','-ac','2','-movflags','+faststart',
         '-metadata','title=QRIS · 风从海上来','-metadata','artist=QRIS',OUT]
    subprocess.run([str(q) for q in cmd],check=True)
    after=meter(OUT)
    print('Post-mux',after,flush=True)
    print('Video',meta,flush=True)
    assert abs(after['duration']-wanted/RATE)<.05 and after['sample_rate']==SR and after['channels']==2
    assert -15.5<=after['I']<=-13.5 and 7<=after['LRA']<=12 and after['TP']<=-1
    return after

if __name__=='__main__':
    rows,events=read()
    sourcecheck=mix(rows,events)
    delivery=mux(rows)
    (FILM/'levels.json').write_text(json.dumps(dict(pre=sourcecheck,post=delivery),indent=2))
