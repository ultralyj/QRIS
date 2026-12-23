using System;
using static System.MathF;
using static Qris.Q;
namespace Qris
{
    partial class Player
    {
        // Full-body pose layouts for the animation drawings. These are not
        // sampled as game sprites. Frame zero is the far heel landing.
        void Blocking(string name)
        {
            var pen=new Painter(c){poseGuide=true};
            c.Begin(0);
            c.Cover(0xfffdf9);c.vignette=0;
            for(int j=0;j<8;j++) {
                var p=new Passage(0,new Album(),this,true);
                float u=j/7f;
                p.floor=null;
                p.time=3.65f+.57f*j/8f;
                float size=3.12f,origin=215,baseY=396;
                if(name=="run"||name=="pass") {
                    p.stride=Turn*(j+(name=="run"?0:.5f))/8f;p.run=1;
                }
                if(name=="leap"||name=="air") {
                    p.run=1;p.stride=2.95f+u*4.91f;
                    p.air=Bump(-.06f,.27f,.84f,1.02f,u);
                    p.fall=2*u-1;p.vy=p.fall*730;
                    if(name=="air") { p.air=1;p.glide=Smooth(0,.47f,u);p.vy=140;p.time=u*2.24f; origin=226;size=3; }
                }
                if(name=="rest"||name=="glasses") {
                    origin=203;size=3.12f; p.time=1.18f+u*2.56f;
                }
                if(name=="start") {
                    p.run=Smooth(.04f,.91f,u);
                    p.time=.7f+u*.45f;p.stride=Smooth(0,1.5f,u)*5.5f;
                }
                if(name=="glide") {
                    p.run=.93f;p.glide=1;p.air=1;p.fall=.17f;p.vy=140;p.time=u*2.11f;
                    origin=234;size=2.88f;baseY=390;
                }
                if(name=="echo") {origin=184;p.echo=1.276f-1.16f*u;p.time=.51f+u*1.34f;}
                if(name=="breath") {p.time=3.69f+u*3.81f;origin=208;}
                if(name=="turn") {
                    p.run=j==0||j==7?.74f:j==1||j==6?.41f:0;p.stride=2.67f+.66f*j;
                    p.face=j<4?1:-1;origin=200;
                }
                if(name=="rain"||name=="rainRest") {
                    p.run=name=="rain"?.83f:j<4?0:1;
                    p.umbrella=1;p.stride=Turn*j/8f;
                    if(name=="rainRest"&&j>=4) {
                        p.air=1;p.fall=(j-5.5f)*.61f;p.vy=p.fall*730;
                    }
                    origin=208;
                }
                if(name=="dive"){
                    origin=200;baseY=375;p.time=.1f+2.089f*j/8f;
                    p.wet=1;p.run=.4f;p.air=1;p.vy=0;p.stride=Turn*j/8f;
                    size=2.49f;
                }
                p.drape.Settle(p);
                if(name=="breath")p.drape.drag=.07f+.14f*(1+Sin(Turn*u));
                if(name=="turn")p.drape.direction=p.face*(1-.59f*Bell(u));
                if(name=="leap") {
                    if(j==0)p.drape.cushion=6;
                    if(j==7)p.drape.cushion=7.1f;
                }
                if(name=="glasses")p.drape.glasses=Bump(.05f,.63f,.71f,1.04f,u);
                if(name=="rest")p.drape.gaze=Bump(0,.54f,.74f,1.07f,u);
                p.x=0;p.y=0;
                c.At(origin+400*(j%4),baseY+450*(j/4),size);
                if(name=="dive"){c.At(0,-56,1,.24f);c.Push(0,56);}
                pen.Lead(p);
                if(name=="dive"){c.Pop();c.Pop();}
                c.Pop();
            }
            Draw(".work/v2/boards/"+name+".png");
        }
    }
}
