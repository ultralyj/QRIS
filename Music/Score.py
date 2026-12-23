"""QRIS / 风从海上来. Score for piano, small strings and glass.
Run with python Music/Score.py. Performance MIDI and the cue list are
part of the source. Only rendered music enters the game build.
"""
from pathlib import Path
from dataclasses import dataclass
from itertools import accumulate
from math import sin, ceil, pi
import json, random
import mido

HERE=Path(__file__).resolve().parent
TPQ=960

# Left hand, colour tones and melody are voiced separately. No song samples.
# Each chord is ordered bass, fifth, tenor, third, colour and top.
HARMONY={
    'D': (38,45,52,54,57,64),    'D6':(38,45,50,54,59,64),
    'DF':(42,50,54,57,62,64),    'DA':(45,50,54,57,61,66),
    'D9':(38,45,49,54,57,64),    'Dm':(38,45,50,53,57,64),
    'A': (45,52,57,61,64,71),    'A2':(33,40,47,52,57,61),
    'AC':(37,45,52,57,59,64),    'A4':(33,45,52,55,59,62),
    'AE':(40,45,52,57,61,64),    'Am':(45,52,55,60,62,67),
    'B': (35,42,49,50,57,62),    'B7':(35,42,50,54,57,61),
    'Bp':(35,42,50,54,59,64),    'Bb':(34,41,48,50,57,62),
    'F': (42,49,52,57,61,66),    'Fs':(42,49,52,59,61,66),
    'F7':(42,49,52,58,61,64),    'E':(40,47,50,55,59,66),
    'E7':(40,47,52,55,62,67),    'EA':(45,52,55,59,62,67),
    'G': (43,50,55,59,62,69),    'G6':(43,50,52,55,59,64),
    'G9':(43,50,54,59,62,69),    'Gm':(43,50,53,58,62,69),
    'GD':(38,43,50,55,59,64),    'GB':(35,43,50,55,59,62),
    'C': (36,43,50,52,55,62),    'C9':(36,43,47,52,55,62),
    'Fmaj':(41,48,52,57,60,67),  'Bs':(35,42,49,52,57,64)
}
NOTES=dict(zip("1234567defgabcDEFGABC",(50,52,54,55,57,59,61,62,64,66,67,69,71,73,74,76,78,79,81,83,85)))
NOTES.update({'i':65,'j':70,'h':72,'I':77,'H':84,'l':58,'m':60,'q':53,'v':56,'u':68})
# Each character occupies an eighth. A hyphen continues the previous note.
# The unanswered fourth and upward second (E–A–B) recur at the station,
# at the three small bells, on the lanterns and in the last two bars.
@dataclass(frozen=True)
class Part:
    title:str
    meter:int
    tempo:int
    chords:str
    lines:tuple
    style:str
    curve:tuple

BOOK={
'Prelude':Part("风从海上来",4,69,
    "D6 G9 B7 A4 G9 DF E A4   D9 AC B G6 E Bp G9 A   "
    "B7 G9 D A F G9 E A4   G6 DF E A DA G9 D6 D6",
    ("..e--a-b | F---E--- | D-----a- | b---a... | .f--.a-b | a--fe--- | d---e--- | .......e",
     "a---b-D- | E--c.b-a | f---.e-d | e-----.a | b--g.-f- | a-----.d | e--a-b-- | c---E---",
     "F---E-D- | b----a.b | D--a-DEF | E---.c-- | a--f.e-- | .g--f-e- | d---.g-b | a-------",
     "b--D...a | f--e--d- | e--...g- | a------- | ....e--a | b----.f- | e----.d- | ........"),
    "paper",(0,.5,.36,.76,.97,1,.55,.09)),
'Tide':Part("潮声",4,71,
    "D6 GD D GD B7 AC G9 A4   D D9 GD G6 B7 F E A2   "
    "G DA B7 F G6 DF E7 A4   D G9 Bp F G6 EA D D6",
    ("e------- | ...a-b-- | a--f.... | ........ | .d--.f-e | ....a--- | g--f..e- | e---....",
     "....a--f | e-d--.e- | ..b--a-- | g-----.. | .f--.D-- | c---a--- | ...e--a- | b---....",
     "D---b--a | f------- | .b-c-D-- | E----.a- | g--a.b-- | a-.f--e- | d--g-b-a | e----...",
     "f--.a--b | D----..b | f---e--- | c---.... | b--a..g- | e---d--- | ....e-a- | b---...."),
    "tide",(0,.21,.46,.74,.97,.82,.48,.13)),
'Answer':Part("同一声笑",3,68,
    "G D9 B7 A G6 DF E A4   G9 B7 F A G DF E7 A   "
    "B7 G9 D6 AC Bp G6 E7 A4   G9 DF B7 A G6 DA A4 D6",
    ("e--a-b | a---.. | ..e-a- | b----. | .g--f- | e---d- | .b--g- | a-----",
     "D--E-F | E--D.. | c--a-f | e---.. | .g-a-b | a--fe- | d--g-e | e-----",
     "f--D-- | b--a-- | f-a-D- | E--c-- | D--a-f | g--b-- | g-e-d- | e--a-b",
     ".D--b- | a--f-e | d----. | .e--.. | .e-a-b | a----- | .g-e-- | d-----"),
    "answer",(.15,.31,.59,.76,.95,1,.53,.09)),
'WestWind':Part("别的海",4,79,
    "B7 G6 D9 AC B G6 D A4   E G9 D AC Bp F G9 A4   "
    "D9 AC B7 G6 E7 G9 B A   D9 G6 E7 B G6 DA A4 D6",
    ("..f---a- | b---D--- | ....a-e- | e------- | D---c--a | b--a.g-- | f---e-d- | e--.....",
     "...eg--b | D-----a- | .a--f-d- | c-----.. | .b-c-D-- | E-----.F | E--D--b- | a---....",
     "F----E-D | E---a--c | D--F-E-D | b----.a- | g--b.D-- | .E-F--E- | D--b--a- | a-----..",
     "....a-D- | E--D--b- | g--e..d- | f------- | g--b-a-- | f--e..d- | e------- | ..a--b--"),
    "wind",(.04,.44,.67,.56,.98,1,.72,.26)),
'Window':Part("一碗清汤，一碗红汤",4,76,
    "G9 A DF B7 E7 A4 D6 D9   G9 F E7 A D6 AC Bp B7   "
    "G6 A Bp DF E7 F G9 EA   D G6 E7 A G9 DF E7 A4",
    (".b--a... | .e-a-b-- | .a----f- | d---.e-- | ..g--.e- | d--e..b- | a---f--e | d---....",
     "D---b--a | ..c--a-- | b--g--.e | e--a..b- | a--f..e- | c---.e-d | b--a-f-- | f----...",
     ".D--.b-a | E--c-.a- | .F--E-D- | a---.f-- | g---b..D | E---c--a | b--a..g- | e-------",
     "..f--.e- | d---.g-a | b..g..e- | e--a..b- | b--a.... | .f--ed-- | e---.... | ....a-b-"),
    "window",(.07,.32,.44,.71,.89,1,.52,.1)),
'Rail':Part("两城的雨",4,88,
    "B7 Bs G9 E B7 F G6 F7   B7 G9 D AC E7 G9 B7 F   "
    "E G6 B DF G6 F E7 A4   G9 D9 Bp A G6 DF E7 A4",
    ("f------- | ....e--- | d--.a--- | g---.... | ..b-D--- | c---.a-- | g-f-e-d- | e-------",
     ".d-f--b- | a------- | ..e-a-b- | a---.e-- | g----b-- | D--a-.b- | .f--e-d- | c---....",
     "e--g-b-D | E--D--b- | f--a-D-- | a-----.. | g-b-D-E- | F---.a-- | g---.b-D | E-------",
     ".F--E-D- | a------. | .b--D--a | e----... | .e--a-b- | a--f--d- | e---d--- | ....e---"),
    "rail",(0,.21,.41,.67,.92,1,.78,.24)),
'Corolla':Part("花信",3,62,
    "D6 G6 Bp A4 D9 G6 E A   D G6 B7 A G9 F E7 A4   "
    "G9 A B7 D6 G9 E7 B7 A   G6 DF E A4 Bp G6 D D6",
    ("a--f-e | d--..e | f----. | e--... | .a--bD | E--D-- | .b--g- | a---..",
     "..e-a- | b----a | .f--d- | e---.. | g-a-b- | a---c- | .b--g- | e----.",
     "b--D-E | E--a-c | D-F-E- | D--a-- | b-a-g- | e--g-b | a--f-d | e-----",
     ".g--b- | a--f-- | .e--d- | e--a-b | D--a-- | g-e-.. | d----- | ......"),
    "flower",(.11,.26,.52,.65,1,.96,.68,.1)),
'Lantern':Part("小路尽头的灯",4,66,
    "D6 Dm Bb C9 Gm Dm EA A4   D6 G6 D9 B7 G9 DF E7 A   "
    "G9 A B7 DF E7 DF G9 A4   D6 DF G6 A G9 A4 D9 D6",
    ("e---a-b- | a----i-- | d--h-a-- | g------- | .j-D--j- | a------. | .e--a-b- | a---....",
     ".f--a--- | b----.g- | a--f--e- | d------- | .b--a-D- | a----f-- | g--e-d-- | e-------",
     ".b---D-- | E--c--a- | F-----E- | D--a--f- | g---b-D- | E-F--E-- | D----b-- | a-------",
     "f---e-d- | a----... | ...b--a- | e----... | .e--a-b- | a--g--e- | d------- | ........"),
    "lantern",(.01,.22,.46,.7,.89,1,.68,.08)),
'Swallow':Part("她牵着风跑",3,76,
    "G6 D G9 A4 B7 E7 G9 A   D6 G6 DF A G9 DF Bp A4   "
    "G9 B7 D6 A E7 DF G9 A4   B7 G6 E7 A D9 G9 A D6",
    (".e-a-b | a--f-- | g--a-b | e---.. | D--b-a | g--e-d | .b--g- | a-----",
     "f-a--D | E--D-b | a--f-e | .c--a- | b--g-- | .a--f- | d-f-a- | b--a--",
     "D-E-F- | F---E- | D--a-- | .c-a-b | g--e-d | f-a-D- | E--D-b | a----.",
     "D--F-E | D--b-- | g--e-- | ..e-ab | a--f-e | g--b-- | a--e-- | d-----"),
    "kite",(.14,.37,.54,.73,1,.91,.73,.22)),
'North':Part("保温瓶里的极光",4,57,
    "E G9 Bp F E7 G6 B7 A4   GD C9 E7 Bp G9 DA E7 A4   "
    "G6 E7 Bp F G9 A B7 A4   D9 G6 E7 Bp G6 DA E7 A4",
    ("e------- | ......b- | f----... | ....a--- | g---.... | d------- | ....e--a | b-------",
     "..b-D--- | h-----.. | b--.g--- | f------- | ....b-a- | .D---a-- | g--e---- | ....a-b-",
     "E----D-- | .b----.. | F---E--D | a------- | .D-E-F-- | E----.a- | b--D---E | E-------",
     "a---.f-e | d----... | .b---g-- | f------- | .e--a-b- | a-----.. | e---.d-- | ........"),
    "north",(.08,.13,.33,.66,.87,1,.67,.13)),
'Table':Part("下一站",4,64,
    "D6 G9 DF A4 D9 G6 E7 A   G9 A B7 DF E7 G9 DA A4   "
    "D9 AC B7 G6 E7 DF G6 A   D G6 Bp A4 GD D6 D6 D6",
    ("..e--a-b | a----.f- | e---d--- | .......e | a---b-D- | E---D--- | b--g--e- | e---....",
     "g---b--a | e--a-b-- | f--.e-d- | a---.... | .g--.b-D | E---D--b | a--f--e- | e-----..",
     "F--E--D- | E---a--c | D--a--b- | g----.a- | .b-D--E- | a--.f--e | d---.e-a | b-------",
     "a------. | .b-a-g-- | f---.e-d | e-----.. | .e--a-b- | a--f--e- | d------- | ........"),
    "table",(.06,.38,.5,.44,.93,1,.52,.01))
}

# Program, fader, stereo position, reflection, modulation
PLAYERS={
    'RH':(0,105,69,49,0),'LH':(0,96,57,43,0),'cel':(8,71,80,80,16),
    'harp':(46,79,44,69,11),'cello':(42,74,77,71,13),
    'strings':(49,76,49,75,26),'alto':(48,57,80,78,11),
    'nylon':(24,81,43,54,0),'rhodes':(4,78,55,82,15),
    'voice':(53,54,68,88,34),'glass':(11,64,92,86,0),'reed':(73,55,77,76,15)
}
CHANNEL={x:k+(k>=9) for k,x in enumerate(PLAYERS)}

class Performance:
    def __init__(self,p,seed):
        self.p=p
        self.rng=random.Random(seed)
        self.tracks={name:[] for name in PLAYERS}
        self.notes={name:[] for name in PLAYERS}
        self.tracks['Conductor']=[]
        self.send('Conductor',0,mido.MetaMessage('time_signature',numerator=p.meter,denominator=4))
        self.beats=p.meter
        self.length=self.beats*32
        self.times=[0.]
        for tick in range(self.length):
            i=tick//self.beats
            motion=self.dynamics(tick/self.beats)
            # Pull the end of a phrase back, then take a little time on the downbeat.
            phase=tick%(8*p.meter)/(8*p.meter)
            tempo=p.tempo*(.991+.028*motion+.016*sin(tick*.51)+.012*sin(i*1.23))
            if phase>.85:tempo*=1-(phase-.85)*.52
            if i>=30:tempo*=1-.109*((tick/self.beats)-30)/2
            micros=round(6e7/tempo)
            self.times.append(self.times[-1]+micros/1e6)
            self.send('Conductor',tick,mido.MetaMessage('set_tempo',tempo=micros))

    def dynamics(self,bar):
        k=min(bar*.25,7)
        j=int(k)
        return self.p.curve[j]+(self.p.curve[min(7,j+1)]-self.p.curve[j])*(k-j)
    def send(self,part,t,m):
        self.tracks[part].append((max(0,round(t*TPQ)),m))
    def cc(self,part,t,ctl,value):
        self.send(part,t,mido.Message('control_change',channel=CHANNEL[part],
             control=ctl,value=max(0,min(127,round(value)))))
    def play(self,part,t,n,dur,v):
        t+=self.rng.uniform(-.016,.019)
        self.notes[part].append((max(.025,t),n,self.rng.uniform(.964,1.014)*dur,
                                   min(97,max(9,round(v+self.rng.uniform(-2.2,2.2))))))
    def save(self,dest):
        score=mido.MidiFile(type=1,ticks_per_beat=TPQ,charset="utf-8")
        for x in ['Conductor',*PLAYERS]:
            if x!='Conductor' and not self.notes[x]:continue
            tr=mido.MidiTrack()
            tr.name=self.p.title if x=='Conductor' else x
            if x!='Conductor':
                pg,vol,pan,rev,chorus=PLAYERS[x]
                ch=CHANNEL[x]
                self.send(x,0,mido.Message('program_change',channel=ch,program=pg))
                for cc,val in [(7,vol),(10,pan),(91,rev),(93,chorus)]:
                    self.cc(x,0,cc,val)
                # A fresh attack always releases an earlier finger on the same key.
                next_key={}
                for t,n,d,v in reversed(sorted(self.notes[x])):
                    end=min(t+d,next_key.get(n,t+d+.01)-.017)
                    if end<t+.046:continue
                    self.send(x,t,mido.Message('note_on',channel=ch,note=n,velocity=v))
                    self.send(x,end,mido.Message('note_off',channel=ch,note=n,velocity=0))
                    next_key[n]=t
            prev=0
            for tick,msg in sorted(self.tracks[x],key=lambda event:event[0]):
                msg.time=tick-prev;prev=tick;tr.append(msg)
            tr.append(mido.MetaMessage('end_of_track',time=max(0,round(self.length*TPQ)-prev)))
            score.tracks.append(tr)
        score.save(dest)

# Rhythmic cells index a specific voice of the left-hand chord.
def arrange(p,seed):
    score=Performance(p,seed)
    b=p.meter;mode=p.style
    melody='|'.join(p.lines).replace(' ','').split('|')
    chord_names=p.chords.split()
    assert len(melody)==len(chord_names)==32
    assert all(len(q)==b*2 for q in melody)
    play,cc=score.play,score.cc
    for i,name in enumerate(chord_names):
        t=i*b;shape=score.dynamics(i)
        lift=sin(pi*(i%8+.5)/8)
        strength=shape*(.89+lift*.11)
        peak=i in range(16,24)
        last=i>28
        chord=HARMONY[name]
        if i in (0,8,16,24):score.send('Conductor',t,mido.MetaMessage('marker',text=['breath','answer','open','return'][i//8]))
        # Dampers lift just behind the hand. Longer overlaps at the quiet end of phrases.
        for part in ('RH','LH'):
            cc(part,t+.12,64,96)
            cc(part,t+b-.071,64,0)
        def arp(hand,pattern,vel,length=1.95,register=0,delay=0,voicing=chord):
            for j,v in enumerate(pattern):
                if v!='.':
                    onset=t+delay+j*b/len(pattern)
                    note=voicing[int(v)]+register
                    if note<=42 and register<0:note+=12
                    swing=.061 if j%2==1 and mode in ('window','answer') else .0
                    gain=1 if j==0 else .69 if j%2==1 else .81
                    play(hand,onset+swing,note,min(t+b-onset+.025,length),vel*gain)
        # The same pitch sounds different in the attic, on a train and at sea.
        power=34+25*strength
        if mode=='rail':
            arp('LH',('0.12.12.' if i%4 in (0,2) else '012.12..') if i<8 else
                ('01231242' if peak else '012.142.'),power+2,1.06)
            if 6<=i<24:arp('harp','..34.234' if peak else '..3...4.',power*.75,1.14)
        elif mode=='window':
            arp('nylon',('0.213.2.' if i%2 else '0.1.432.'),power+4,1.36)
            for j in (2,3,4):
                play('rhodes',t+.06*j,chord[j],b-.2,power*.7)
            if i>=8:arp('LH','0..1..2.' if peak else '0...1...',power*.97)
        elif mode in ('flower','answer','kite'):
            arp('LH',('0.1.2.' if i%2 else '012.3.') if not peak else '012342',power)
            if mode=='flower' or i>=6:
                pat=['2.3.5.','3.45..','..3.45','..4.3.'][i%4]
                arp('harp',pat,power*.76,1.7,12 if mode=='flower' and peak else 0,.04)
            if mode=='kite':arp('nylon','0..23.' if i%3==0 else '..3..4',power*.8,1.5)
        elif mode=='wind':
            arp('LH','012.321.' if i%2==0 else '0.12.34.',power,2.28)
            if 5<i<26:
                arp('harp','..235432' if peak else '...3.4..',power*.84,1.57,0,.12)
        elif mode=='north':
            arp('LH','0..1....' if not peak else '0.1.3.2.',power*.84,3.6)
            if i%4!=3:arp('glass','..3..5..' if i%2 else '....4...',power*.75,2.2,12)
            if i%2==0:arp('rhodes','2...3...',power*.7,4)
        else:
            cell=('0.1.3..2','0...2..3','0.12.4..','0.1..2..')[i%4]
            if i<4 or last:cell=('0...2...' if i%2==0 else '.1..3...') if i<31 else '........'
            if peak:cell=('012.342.','0.123.4.','0123.42.','0.1321..')[i%4]
            if mode=='lantern' and i<8:cell='0.1.....' if i%2 else '0...1...'
            if mode=='tide' and i<4:cell='..1.....'
            arp('LH',cell,power,2.45)
            if i%2==0 and mode in ('lantern','tide'):
                arp('harp','....34..' if i<16 else '.23.54..',power*.85,2)
            if i<30 and mode=='table':
                arp('nylon','...12.3.' if peak else '....2...',power*.63,1.37)
        # Melody, breath marks and selective octave doubles.
        for j,sym in enumerate(melody[i]):
            if sym in '.-':continue
            n=NOTES[sym]
            dur=1
            while j+dur<b*2 and melody[i][j+dur]=='-':dur+=1
            amp=44+24*strength+(3 if j==0 else 0)+(1 if dur>=3 else -3)
            if last:amp-=5
            v=t+.5*j+.048
            play('RH',v,n,max(.23,.5*dur-.045),amp)
            if dur>=2 and (mode in ('flower','lantern','north') or peak or
                            (mode in ('paper','answer') and i%3==0)):
                play('cel',v+.06,n+12,.38*dur,amp*(.64 if mode=='north' else .53))
            if mode=='tide' and (i<5 or i%4==1):
                play('glass',v+.09,n+12,.49*dur,amp*.46)
            if (mode in ('wind','kite','paper','lantern') and peak and dur>=2):
                play('alto',v-.03,n,.5*dur+.049,amp*.66)
            if mode in ('flower','answer') and peak and dur>=3:play('reed',v+.07,n-12,dur*.43,amp*.65)
            if j==0 and dur>1 and peak and n>=72:
                play('RH',v-.027,n-12,.56*dur,amp*.56)

        # Long lines use CC11 to breathe at the bar line. Chord tones are
        # voiced with small movements instead of following the bass in octaves.
        strings=((i>=4 or mode in ('wind','rail','north','lantern')) and i<30 and
                 (mode not in ('tide','table','answer','window') or i>=11))
        if strings:
            parts=[chord[2],chord[3],chord[4]]
            if chord[3]-chord[2]<2:parts[0]=chord[1]
            for k,n in enumerate(parts):
                play('strings',t+k*.046,n,b+.13,43+26*strength-3*k)
            if peak and mode in ('north','wind','lantern','rail'):
                play('strings',t+.17,chord[5],b-.09,43+14*strength)
            if i%4!=3 or mode in ('rail','wind'):
                play('cello',t+.039,chord[0]+(12 if chord[0]<38 else 0),b*.78,38+24*strength)
                if i%3==2 and shape>.41:
                    play('cello',t+b*.785,chord[1],b*.22,35+13*shape)
            if mode=='north' or (mode in ('lantern','wind','paper','flower') and peak):
                play('voice',t+.21,chord[3]+12,b+.22,51+13*strength)
                if peak:play('voice',t+.26,chord[4]+12,b+.19,41+13*strength)
            for j in range(22):
                s=j/22
                volume=(51+48*strength)*( .79+.23*sin(s*pi) )
                for part in ['strings','cello','voice','alto','reed']:
                    cc(part,t+b*s,11,volume)
        if i in (7,15,23) and mode not in ('rail','window','north','table'):
            for k in range(5):
                play('harp',t+b-.73+k*.126,chord[k+1],.46,24+9*strength-k*.45)
        if i==30 and mode in ('table','paper'):
            for k,n in enumerate(chord[1:]):
                play('LH',t+.081*k,n,b*1.41,32-k)
    return score

def compose():
    (HERE/'MIDI').mkdir(exist_ok=True)
    cues=[]
    for i,(track,p) in enumerate(BOOK.items()):
        score=arrange(p,1840+i*3301)
        midi=HERE/'MIDI'/f'{track}.mid'
        score.save(midi)
        duration=score.times[-1]
        print(f'{track:10s} {p.title}  {duration:.3f} s / {sum(map(len,score.notes.values()))} notes')
        cues.append(dict(id=track,title=p.title,meter=p.meter,bpm=p.tempo,
            source='MIDI/'+midi.name,seconds=round(duration,6),loopSamples=round(duration*48000),
            bars=[round(score.times[n*p.meter],6) for n in range(33)]))
    (HERE/'cues.json').write_text(json.dumps(dict(sampleRate=48000,channels=2,cues=cues),
        ensure_ascii=False,indent=2)+'\n')

if __name__=='__main__':compose()
