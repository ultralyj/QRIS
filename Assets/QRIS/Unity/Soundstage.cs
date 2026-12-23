using System.Collections.Generic;
using UnityEngine;

namespace Qris
{
    sealed class Soundstage
    {
        // Two independently fading loops, plus a pool of one-shot voices.
        sealed class Voice
        {
            public readonly AudioSource source;
            public float gain,goal,rate;
            public Voice(GameObject parent)
            {
                source=parent.AddComponent<AudioSource>();
                source.playOnAwake=false;source.spatialBlend=0;
                source.bypassReverbZones=true;source.dopplerLevel=0;
            }
            public void Fade(float target,float duration)
            {
                goal=target;rate=Mathf.Abs(gain-goal)/Mathf.Max(.01f,duration);
            }
        }
        readonly Voice[] loops=new Voice[2], effects=new Voice[20], beds=new Voice[6];
        static readonly string[] Locations={"Surf","Air","Field","City","Rainfall","Depth"};
        readonly float[] target=new float[6];
        readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
        float music=.7f,fx=.7f;
        int active,voice;
        public Soundstage(Transform parent)
        {
            var score=new GameObject("Music");score.transform.SetParent(parent,false);
            var foley=new GameObject("Foley");foley.transform.SetParent(parent,false);
            var places=new GameObject("Locations");places.transform.SetParent(parent,false);
            for(int i=0;i<beds.Length;i++){
                beds[i]=new Voice(places);beds[i].source.loop=true;beds[i].source.priority=32;
            }
            for(int i=0;i<loops.Length;i++){
                loops[i]=new Voice(score);loops[i].source.priority=1;
            }
            for(int i=0;i<effects.Length;i++)effects[i]=new Voice(foley);
        }
        AudioClip Clip(string name)
        {
            if(!clips.TryGetValue(name,out var clip))
                clips.Add(name,clip=Resources.Load<AudioClip>("Sounds/"+name));
            return clip;
        }
        public void Music(string track,float gain,float seconds,bool loop)
        {
            AudioClip clip=Clip(track);if(!clip)return;
            loops[active].Fade(0,seconds);
            active=1-active;
            var v=loops[active];
            if(v.source.clip!=clip||!v.source.isPlaying) {
                v.source.Stop();
                v.source.clip=clip;v.gain=v.source.volume=0;
                v.source.loop=loop;v.source.Play();
            }
            v.Fade(gain,seconds);
        }
        public void Sound(string name,float gain,float pan,float pitch)
        {
            if(fx<=0||gain<=0)return;
            AudioClip clip=Clip(name);
            if(!clip)return;
            int i=voice;
            for(int j=0;j<effects.Length;j++) {
                int k=(j+voice)%effects.Length;
                if(!effects[k].source.isPlaying){i=k;break;}
                if(effects[k].gain<effects[i].gain)i=k;
            }
            voice=(i+1)%effects.Length;
            Voice v=effects[i];v.gain=gain;
            v.source.Stop();v.source.clip=clip;
            v.source.volume=gain*fx;v.source.panStereo=pan;
            v.source.pitch=pitch;v.source.Play();
        }
        public void Mix(float newMusic,float newFx)
        {
            music=newMusic;fx=newFx;
            foreach(var v in loops)v.source.volume=music*v.gain;
            foreach(var v in effects)if(v.source.isPlaying)v.source.volume=fx*v.gain;
            foreach(var v in beds)if(v.source.isPlaying)v.source.volume=fx*v.gain;
        }
        void Ambience(Game g,float dt)
        {
            System.Array.Clear(target,0,target.Length);
            var p=g.walk;
            if(p==null) {
                if(g.screen==Page.Title)target[0]=.111f;
                if(g.screen==Page.Table)target[3]=.073f;
                if(g.screen==Page.Home)target[g.chosen==2?3:g.chosen==0?1:0]=.1f;
            }else {
                switch(p.index) {
                    case 0:target[0]=.228f-.16f*Q.Smooth(4400,8370,p.x);target[3]=.084f*Q.Smooth(2600,6500,p.x);break;
                    case 1:target[2]=.087f;target[3]=.116f;break;
                    case 2:target[0]=.161f;target[1]=.112f+.29f*p.wind+.063f*p.glide;break;
                    case 3:target[2]=.074f;target[3]=.15f-.107f*Q.Smooth(8900,9650,p.x);break;
                    case 4:target[4]=(.32f+(p.storm?.13f:0)-.089f*p.umbrella)*(p.riding?.43f:1);target[1]=p.storm?.14f:0;break;
                    case 5:target[2]=.107f;target[4]=.127f*Q.Smooth(1950,7340,p.x);break;
                    case 6:target[3]=.117f;target[1]=.054f;break;
                    case 7:target[2]=.148f;target[1]=.096f+.255f*p.wind;break;
                    case 8:target[5]=.27f*p.wet;target[0]=.143f*(1-p.wet);target[1]=.12f*(1-p.wet);break;
                }
            }
            float duck=g.screen==Page.Still?.58f:g.InBook||g.Dark?.38f:1;
            for(int j=0;j<beds.Length;j++){
                var v=beds[j];
                float delta=target[j]*duck-v.gain;
                if(delta==0)continue;
                if(!v.source.clip) {
                    AudioClip clip=Clip(Locations[j]);if(!clip)continue;
                    v.source.volume=0;v.source.clip=clip;v.source.Play();
                }
                v.gain=Mathf.MoveTowards(v.gain,target[j]*duck,(j==5?.46f:.183f)*dt);
                v.source.volume=fx*v.gain;
                if(v.gain==0){v.source.Stop();v.source.clip=null;}
            }
        }
        public void Tick(Game game,float dt)
        {
            Ambience(game,dt);
            foreach(var v in loops) {
                if(v.goal==v.gain)continue;
                v.gain=Mathf.MoveTowards(v.gain,v.goal,v.rate*dt);
                v.source.volume=music*v.gain;
                if(v.gain==0&&v.goal==0){v.source.Stop();v.source.clip=null;}
            }
        }
    }
}
