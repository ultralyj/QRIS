"""Original, event-driven Foley and location beds. No third-party recordings."""
import numpy as np
from scipy import signal as sig
import soundfile as sf
from Render import SR, TAU, TMP, SOUNDS, filter_audio, rms, at, hz, db, axis, sine, frames, hall, encode
rng=np.random.default_rng(1118)
def noise(t,lo,hi):
    out=filter_audio(rng.standard_normal(len(t),dtype='f'),[lo,hi],'bandpass')
    return out/max(.00001,rms(out))

def layer(n):
    return np.zeros((frames(n),2),'f')

def expenv(t,attack=.01,fall=3):
    return (1-np.exp(-t/attack))*np.exp(-t*fall)

def pan(x):return rng.uniform(-x,x)

def chime(a,when,n,amp,where=0,tail=1.4,metal=.17):
    length=min(len(a)/SR-when,tail*4.1)
    if length<.01:return
    t=axis(length);f=hz(n)
    hit=np.zeros(len(t))
    for k,(harm,gain,dec) in enumerate([(1,1,1.9),(1.00144,.37,2.6),(2.006,.36,3.3),(3.025,.17,6.9),
                                         (4.17,metal*.62,9),(5.33,.047,13),(7.293,.028,19)]):
        if f*harm>11800:continue
        hit+=sine(f*harm,t)*gain*expenv(t,.0029,dec/tail)
    at(a,hit,when,amp,where)

def cloud(a,when,lo,hi,length,amp,where=0,bend=1):
    x=axis(length)
    at(a,np.sin(np.pi*x/length)**bend*noise(x,lo,hi),when,amp,where)

def save(name,a,peak=-6,reverb=0,length=1.5):
    if reverb:a=hall(a,length,reverb,1089+len(name),.014)
    waves=np.max(np.abs(a))
    assert np.isfinite(waves) and waves>0
    a*=db(peak)/waves
    m=frames(.0014);a[:m]*=np.linspace(0,1,m)[:,None]
    m=min(len(a)//4,frames(.094));a[-m:]*=np.linspace(1,0,m)[:,None]
    sf.write(SOUNDS/(name+'.wav'),a,SR,'PCM_16')

def bells():
    for i,n in enumerate((76,81,83)):
        a=layer(3.6);chime(a,0,n,1,pan(.15),1.9,.38)
        chime(a,.048,n-12,.35,0,1.65)
        save('tone'+str(i+1),a,-6,.61,3.7)
    for name,notes,start,gap,decay,power in [
            ('move',[76],0,.04,.45,-12),('turn',[64,71],0,.11,.64,-9),
            ('arrival',[71,69,76],.02,.208,1.16,-7),('bloom',[76,81,83,90],0,.055,.92,-9),
            ('chord',[64,69,71,78],0,.14,1.84,-5.8),('resolve',[52,57,64,69,71,78,85],0,.159,2.45,-6.2),
            ('echo',[69,76],.031,.171,1.255,-8.9)]:
        a=layer(start+gap*len(notes)+decay*2.37)
        for j,n in enumerate(notes):
            chime(a,start+gap*j,n,1-.076*j,.42*(2*j/max(1,len(notes)-1)-1),decay,.1)
        if name in ('resolve','echo','bloom','chord'):
            t=axis(decay*2.1)
            for i,offset in enumerate([-12,-5,0]):
                wave=sine(hz(notes[0]+offset),t)+.32*sine(hz(notes[0]+offset)*2.013,t)
                at(a,wave*expenv(t,.32,2.7/decay),.015,.49-.09*i,pan(.47))
            cloud(a,0,320,3700,.7,.014)
        save(name,a,power,.58 if name!='move' else .28,3.3 if decay>1 else 1.25)
    a=layer(6.9)
    t=axis(6.89)
    for h,vol,rate in [(1,.86,.74),(1.008,.41,.8),(1.985,.35,1.28),(2.68,.182,1.62),
                       (3.88,.123,2.3),(5.2,.08,3.97),(7.83,.093,6.3),(12.35,.037,8)]:
        at(a,sine(146.833*h,t)*expenv(t,.008,rate),0,vol,pan(.36))
    cloud(a,.01,125,620,.23,.14)
    save('temple',a,-5,.76,5.9)

def footfalls():
    """Reprint just the shoe bank. The two feet use different dry contacts."""
    from pathlib import Path
    take,rate=sf.read(Path(__file__).with_name('FlatSoles.flac'))
    assert rate==SR
    # Material, left/right contact in the source, playback speed (percent),
    # colour of sole and floor, high cut, and relative floor resonance.
    for name,cuts,speed,notes,cutoff,tone in [
        ('wood',      (1.600,4.320), 113, (181,302,591,1070), 5100, .26),
        ('step',      (3.870, .680), 119, (207,376,812,1651), 6800, .25),
        ('lightstep', (7.590,1.125), 128, (271,481,978,1943), 6500, .31),
        ('slush',     (1.125,7.590), 108, (219,447,957,1827), 5600, .21),
        ('grass',     (5.755,6.680), 115, (184,363,590,1130), 2700, .16),
        ('snow',      (2.955,5.755), 123, (199,331,652,1315), 3200, .13),
        ('land',      (3.870,),      101, (161,303,646,1261), 4900, .34),
    ]:
        for right,mark in enumerate(cuts):
            a=layer(.208)
            dry=take[frames(mark-.009):frames(mark+.19)].mean(axis=1)
            dry=sig.resample_poly(dry,100,speed)
            dry=filter_audio(dry,(95,cutoff),'bandpass')
            u=np.arange(len(dry))/SR
            dry*=np.clip((.136-u)/.071,0,1)**1.6
            dry*=np.clip(u/.004,0,1)
            dry/=rms(dry)*np.sqrt(len(dry)/frames(.025))
            dry=np.tanh(.55*dry)
            at(a,dry)
            # A softer forefoot follows the heel. Taper both the pitch and
            # the impact so a run stays percussive even on the light bridges.
            t=axis(.145)
            for f,g,tau in zip(notes,(.83,.59,.33,.18),(.019,.016,.009,.005)):
                phase=f*(t+.0013*(1-np.exp(-t/.004)))
                body=np.sin(TAU*phase)*expenv(t,.0008,1/tau)
                at(a,body,.009,tone*g*1.46)
                at(a,body,.028 if right else .032,tone*g*1.12)
            if name=='slush':
                for start,f in ((.012,1181),(.036,1479)):
                    at(a,sine(f*(1+6*t),t)*expenv(t,.0009,161),start,.077)
            if name=='lightstep':
                at(a,sine(1482,t)*expenv(t,.001,39),.011,.026)
            # Quiet, close reflections retain the transient without a wash.
            at(a,dry,.0103,.074,-.35)
            at(a,dry,.0167,.048,.39)
            level=-23.8 if name in ('grass','snow') else -21.6 if name=='land' else -22.2
            crest=20*np.log10(np.max(np.abs(a))/(rms(a)*np.sqrt(len(a)/frames(.25))))
            save(name+('R' if right else ''),a,min(-3.6,level+crest))

def steps():
    footfalls()
    # Resume the original scene recording after its six retired footfalls.
    # This preserves the seeded wind, cloth and ambience on a full reprint.
    rng.bit_generator.advance(263320)
    # Loose fabric and silk moving, the opening of an umbrella.
    for name,dur,tone,amount in [('lift',.45,560,.22),('swoop',1.26,440,.16),('wind',2.27,480,.19),
                                ('hush',.636,663,.14),('parasol',.58,1902,.083)]:
        a=layer(dur+.38)
        for j in range(6):
            span=dur*(.76-.065*j)
            cloud(a,.05*dur*j,102+j*44,880+338*j,span,.109-.009*j,pan(.56),2+j*.17)
        t=axis(dur)
        f0=tone*(.56+.083*np.sin(t/dur*3.5))
        if name=='swoop':f0*=.81-.25*t/dur
        at(a,sine(f0,t)*np.sin(t/dur*np.pi)**2,0,amount*.35)
        if name=='wind':
            chime(a,.24,69,.22,-.27,1.4);chime(a,.47,76,.17,.3,1.4)
        if name=='parasol':
            t=axis(.3);at(a,noise(t,80,380)*expenv(t,.0031,22),.18,.33)
        save(name,a,-7.9 if name!='wind' else -8.8,.29,1.87)
    a=layer(1.48)
    for j in range(9):
        cloud(a,.03*j,405+j*71,4200,rng.uniform(.09,.28),.036,pan(.46))
    chime(a,.18,83,.16,0,.71)
    save('page',a,-6.3,.24,1.19)

def details():
    a=layer(1.58)
    t=axis(.98)
    at(a,noise(t,116,1304)*expenv(t,.032,5.7),0,.44)
    for k in range(125):
        u=axis(rng.uniform(.05,.19))
        tone=rng.uniform(269,2390)
        wave=sine(tone*(1+u*rng.uniform(.1,1.2)),u)*expenv(u,.0028,rng.uniform(23,65))
        at(a,wave,rng.uniform(.014,.75)**2,rng.uniform(.014,.13),pan(.86))
    for k in range(15):
        cloud(a,k*.018,580,3763,rng.uniform(.063,.34),rng.uniform(.02,.064),pan(.76))
    save('splash',a,-6.3,.32,1.84)
    a=layer(7.95)
    t=axis(7.85)
    for j in range(2):
        rumble=noise(t,38,136)+.31*noise(t,173,544)+.101*noise(t,780,3118)
        a[:len(t),j]+=rumble*np.sin(np.pi*t/7.85)**.8*.46
    for j in range(19):
        q=j/19;tm=.079+7.23*(.67*q+.33*q**.58)
        for k in range(2):
            cloud(a,tm+k*.108,73,701,.089,.45,pan(.59),1.2)
    for n in [221,331.5,445]:
        v=sine(n*(1+.0008*t+.0015*np.sin(.72*t)),t)*np.sin(t*np.pi/7.85)**1.1
        at(a,v,0,.15,pan(.37))
    save('train',a,-6,.18,1.28)
    a=layer(2.42)
    t=axis(1.58)
    at(a,noise(t,30,140)*expenv(t,.002,3.9),.037,.69)
    at(a,noise(t,76,2154)*expenv(t,.001,8.1),.04,.24)
    for i in range(62):
        cloud(a,rng.uniform(.09,1.4),1432,6712,rng.uniform(.01,.081),rng.uniform(.013,.114),pan(.77))
    save('fire',a,-4.6,.54,2.96)
    a=layer(1.41)
    for atime,center,len_,pan_ in [(0,423,.184,-.19),(.29,546,.146,.13)]:
        t=axis(len_)
        f=center*(.79+.287*np.sin(np.pi*t/len_)-.369*t/len_)
        phase=np.cumsum(TAU*f/SR)
        bark=sum((1.23/j)*np.sin(phase*j+.24*np.sin(t*140.1)) for j in range(1,7))
        at(a,(bark+.53*noise(t,611,2904))*np.sin(np.pi*t/len_)**1.25,atime,.55,pan_)
    save('puppy',a,-8.6,.44,1.35)
    a=layer(1.97);twitter(a,.09,1,.16);twitter(a,.52,.89,-.32)
    save('bird',a,-10.5,.55,1.87)

def twitter(a,start,gain,where):
    t=axis(.23)
    f=rng.uniform(1870,2490)*(1+.123*np.sin(23*t)-t*.15+.03*np.sin(t*122))
    phi=np.cumsum(TAU*f/SR)
    song=(np.sin(phi)+.219*np.sin(2.022*phi))*np.sin(np.pi*t/.23)**2.69
    at(a,song,start,gain,where)

def atmosphere():
    # All beds wrap, and run independently from the score and its volume.
    length=31
    for i,loc in enumerate(['Surf','Air','Field','City','Rainfall','Depth']):
        a=layer(length+3)
        t=axis(length+3)
        for ch in range(2):
            noise1=noise(t,47,239)
            noise2=noise(t,335,1126)
            shh=noise(t,791,4712)
            lift=(.5+.5*np.sin(.837*t+np.sin(.38*t)+ch*.55))**1.88
            a[:,ch]=noise1*(.23+lift*.16)+noise2*(.056+.029*lift)+shh*.012
            if loc=='Surf':
                waves=(.5+.5*np.sin(1.471*t+.58*np.sin(.372*t)+ch*.49))**2.62
                a[:,ch]+=(noise1*.64+noise2*.49+shh*.14)*waves
                a[:,ch]+=.13*noise(t,90,661)*(.45+lift)
            if loc=='Air':
                a[:,ch]+=noise1*.39*lift+noise(t,247,470)*lift*.17+noise2*.19*lift
                a[:,ch]+=.037*noise(t,411,472)
            if loc=='Field':
                a[:,ch]+=noise(t,1603,4730)*lift*.09+.081*noise(t,678,1670)
                a[:,ch]+=(.46+.33*lift)*.036*(sine(3802.5,t)+sine(3711,t))*np.maximum(0,sine(4.4,t))**7
            if loc=='City':
                a[:,ch]+=noise(t,66,241)*(.36+lift*.31)+noise(t,357,826)*.105*lift
                a[:,ch]+=.036*(sine(100,t)+sine(181,t))*.83
            if loc=='Rainfall':
                a[:,ch]+=(shh*.215+noise(t,160,1041)*.32+noise(t,3500,7968)*.16)*(.83+.17*lift)
                for j in range(2100):
                    offset=frames(rng.uniform(0,length+2.835));x=axis(rng.uniform(.011,.11))
                    a[offset:offset+len(x),ch]+=sine(rng.uniform(812,3507)*(1+x*2.4),x)*expenv(x,.0011,133)*rng.uniform(.12,.58)
                a[:,ch]+=.427*noise(t,39,87)*np.maximum(0,np.sin(.156*t+.32))**4
            if loc=='Depth':
                a[:,ch]=.29*noise(t,38,167)+.076*noise(t,170,780)+.143*noise(t,98,268)*lift
                a[:,ch]+=.056*(sine(146.8,t)+sine(221.2,t))*(.38+lift)
        if loc in ('Field','City'):
            for j in range(11 if loc=='Field' else 4):
                when=rng.uniform(1,length-1)
                where=pan(.88)
                for k in range(1+j%3):twitter(a,when+.32*k,rng.uniform(.026,.105),where)
        if loc=='Depth':
            for k in range(106):
                x=axis(.21)
                at(a,sine(rng.uniform(492,1492)*(1+x*2.11),x)*expenv(x,.003,48),
                       rng.uniform(.11,length-.215),rng.uniform(.061,.28),pan(.83))
        # Equal-power three-second blend across the seam.
        n=frames(3);theta=np.linspace(0,np.pi/2,n)[:,None]
        a[:n]=a[:n]*np.sin(theta)+a[-n:]*np.cos(theta)
        a=a[:-n]
        a*=db(-21.3)/rms(a)
        a=np.tanh(.88*a)
        wav=TMP/(loc+'.wav')
        sf.write(wav,a,SR,subtype='PCM_16')
        encode(wav,SOUNDS/(loc+'.mp3'),loc,'160k',i+12)
        print(loc,round(20*np.log10(rms(a)),1),'dBFS',flush=True)

def moments():
    # Distant applause. Each seat has a distinct pair of resonances, position,
    # pulse and onset. Late arrivals prevent a mechanical unison.
    global rng
    rng=np.random.default_rng(78031)
    a=layer(3.56)
    for j in range(33):
        x=axis(.11)
        f=rng.uniform(480,1020)
        clap=(.61*noise(x,360,1240)+.39*noise(x,1400,5480))*expenv(x,.0014,64)
        clap+=sum(.42*sine(f*h,x)*expenv(x,.00083,86) for h in (.92,1.32,2.06))
        where=pan(.88)
        onset=.046+rng.uniform(0,.85)
        period=rng.uniform(.189,.415)
        for i in range(14):
            q=onset+i*period+rng.uniform(-.031,.031)
            if q>3.13:break
            at(a,clap,q,.116*rng.uniform(.51,1)*min(1,3.21-q),where)
    save('applause',a,-9,.68,2.13)

    a=layer(.54)
    x=axis(.089)
    for j,offset in enumerate((.003,.019,.086,.12,.132)):
        clack=(noise(x,310,2311)+sine(280-j*26,x)*1.83)*expenv(x,.001,65)
        at(a,clack,offset,(.46,.32,.21,.38,.19)[j],-.16)
        at(a,noise(x,2070,7546)*expenv(x,.0011,88),offset,.12)
    cloud(a,.012,430,1420,.15,.055,0,1.7)
    save('shutter',a,-7.5,.18,.83)

    a=layer(1.93)
    for delay,pitch,scale,where in ((0,1,.86,-.38),(.31,1.126,1,.38)):
        x=axis(1.48)
        strike=noise(x,1129,8700)*expenv(x,.00065,163)*.42
        for ratio,gain,damp in ((1,.72,9),(1.016,.24,7),(2.13,.41,17),(3.17,.26,31),(5.26,.18,24)):
            strike+=sine(1268*pitch*ratio,x)*expenv(x,.0007,damp)*gain
        at(a,strike,.004+delay,scale,where)
        at(a,strike,.072+delay,scale*.23,where)
    save('china',a,-8.5,.38,1.1)

if __name__=='__main__':
    bells();steps();details();atmosphere();moments()
