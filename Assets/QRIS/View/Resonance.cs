using static System.MathF;
using static Qris.Q;
namespace Qris
{
    public sealed partial class Painter
    {
        void Threads(Wall gate)
        {
            if((p.flags&gate.need)==gate.need)return;
            float y=gate.y,x=gate.x;
            float alpha=.43f+.45f*Smooth(364,23,Abs(x-p.x));
            d.Fade(alpha);
            for(int j=0;j<11;j++) {
                int n=j*217;
                float dx=x+Range(n,-20,26),wave=Sin(t*2+j)*12;
                float h=Range(n+7,210,506);
                d.Brush((dx,y),(dx,y-h*.35f),(dx+wave*4,y-h*.71f),(dx+wave*6,y-h),2.1f,1,.21f,
                    shine,Cream.Alpha(.12f),15);
                float v=Wrap(t*.26f+j*.113f,1);
                d.Gem(dx+wave*v*5.5f,y-v*h,2.5f,6.5f,shine.Alpha(Bell(v)));
            }
            d.Glow(x,y-89,39,232,shine.Alpha(.7f));d.Pop();
        }
        void Marker(Mark a)
        {
            float q=Sin(t*2.71f+a.x),power=a.lit;
            bool order=a.order!=0;
            bool on=a.On(p.flags);
            if(a.end&&(!a.Ready(p.flags)||power>.985f))return;
            bool next=!order||a==s.NextNote(p.flags);
            bool ready=next&&a.Ready(p.flags);
            d.At(a.x,a.y);
            if(s.id==0&&a.kind==Sign.Chime) {
                Invitation(a);d.Pop();return;
            }
            if(s.id==7)MeadowMarker(a);
            if(a.kind==Sign.Umbrella&&!on)FoldedParasol();
            if(a.kind==Sign.Bird) {
                float u=power;
                float x=155*u+Sin(t*4)*21*u,y=-584*u+u*16*Sin(t*2);
                Bird(x,y,1.38f,t*17,night,!on);
            }
            if(a.kind==Sign.Flower&&!on) {
                d.Brush((0,0),(27,-25),(-23,-60),(0,-103),2.5f,2,.7f,mid,leaf);
                Flower(0,-99,32,leaf,shine,t*.35f,7);
            }
            if(order) {
                d.Line(0,-258,0,-157,1.73f,mid);
                if(a.kind==Sign.Lantern) Lamp(0,-128,1.1f,on?1:ready?.87f:.19f,q*.06f,(int)a.x);
                else {
                    d.At(0,-154,1,.094f*q);
                    d.Silk((-7,-3),(-29,0),(-9,26),(-27,36),(7,-3),(29,0),(9,26),(27,36),on?Amber:mid,on?Butter:Gold,14);
                    d.Oval(0,36,28,5,mid);d.Fill(-4,34,8,12,Gold);d.Dot(0,50,6,shine);
                    d.Pop();
                }
                for(int j=0;j<a.order;j++)d.Gem((j-(a.order-1)*.5f)*13,-77,3.8f,7,on||ready?shine:mid);
            }
            if(!on&&ready&&a.kind!=Sign.Star) {
                d.Glow(0,-2,134,25,shine.Alpha(.67f));
                d.Ring(0,-2,72+4*q,7+2*q,1.7f,shine);
                d.Ring(0,-2,56,4,1,Cream);
            }
            float size=18+(ready?5:1)+a.charge*4;
            float rise=a.kind==Sign.Star?65:order?209:a.kind==Sign.Flower?163:a.kind==Sign.Theatre?195:s.id==2?161:a.kind==Sign.Chime&&s.id==0&&a.x<1000?162:a.end?168:121;
            float start=1-power;
            if(start>.014f) {
                d.At(0,-rise+q*6-power*62,1,0,start*(ready?1:.39f));
                Ink pulse=ready?shine:mid;
                d.Glow(0,0,113+a.charge*38,pulse.Alpha(.91f));
                d.Glow(0,0,74,Cream);
                d.Ring(0,0,size+2,1.14f,night.Alpha(.55f),42);
                d.Arc(0,0,size+8,size+8,t, t+PI*1.44f,1.17f,pulse,32);
                d.Gem(0,0,11.5f,18.5f,night.Alpha(.88f));
                d.Gem(0,0,10.4f,16.7f,Amber);
                d.Gem(0,0,7.2f,13,Butter);d.Gem(0,0,3.5f,9,Cream);
                V dot=Polar(t,size+8);d.Dot(dot.x,dot.y,2.9f,Porcelain);
                if(ready)for(int j=0;j<8;j++) {
                    float u=Fract(t*.31f+j*.133f);
                    d.Dot(29*Sin(t+j*3.41f),53-111*u,1.6f*Bell(u),LanternInk(j).Alpha(Bell(u)));
                }
                d.Pop();
            }
            if(on&&!a.end&&a.kind!=Sign.Bell){
                d.Glow(0,-rise,164,shine.Alpha(.41f));
                Star(0,-rise,9,Cream);
            }
            d.Pop();
        }
        static Ink LanternInk(int j)=>j%2==0?Butter:Cream;
        void Letter(V pos,int j)
        {
            float y=pos.y+Sin(t*2.81f+j)*9;
            d.At(pos.x,y,1,.15f*Sin(t+j));
            d.Glow(0,0,89,shine.Alpha(.78f));d.Glow(0,0,56,Cream);
            d.Arc(0,0,32,32,t*.64f,t*.64f+4.2f,.89f,Gold);
            d.Fill(-17,-11,34,22,0x984535);
            d.Fill(-16,-10,32,20,Porcelain);
            d.Triangle((-16,-10),(16,-10),(0,3),0xf18c54);
            d.Triangle((-15,-10),(15,-10),(0,1),Cream);
            d.Line(-16,10,-4,-.5f,.85f,Amber);d.Line(16,10,4,-.5f,.85f,Amber);
            d.Dot(0,1,4.4f,Vermilion);
            d.Pop();
            for(int k=0;k<3;k++) {
                float u=Fract(k*.33f+t*.46f);
                V pt=Polar(Turn*u,42);
                Star(pos.x+pt.x,y+pt.y,5,LanternInk(k));
            }
        }
        void Companions()
        {
            if(s.id==2&&p.x<1700)WishCompanion();
            Mark last=s.Exit;
            if(s.id==7&&p.ending>0) {
                MeadowCompanion();
            }else if(s.id!=0&&s.id!=4&&Seen(last.x,445)) {
                float at=s.id==3?162:s.id==6?62:90;
                float to=s.id==3?162:s.id==6?44:s.id==5?18:s.id==2?6:s.id==8?16:17;
                int turn=s.id==2&&p.ending>1.03f?1:-1;
                Partner(last.x+Lerp(at,to,YangApproach(s.id,p.ending)),last.y,turn,0,0,1,p.ending,s.id);
            }
            if(s.id==4&&!p.together&&Seen(10245,190))
                Partner(10272,s.startY,-1,0,0,1,0);
            if(s.id==7)MeadowPup();
        }
        void PaperFlight()=>FlySwallow();
        void Ripples()
        {
            for(int j=0;j<3;j++) {
                float u=Sat((1-p.echo/1.28f)*1.31f-.16f*j);
                float r=22+318*(1-Sq(1-u));
                if(u<=0||u>=1)continue;
                Ink col=(j==0?shine:Cream).Alpha(.97f*(1-u));
                d.Ring(p.echoX,p.echoY,r,2.1f,col,97);
                for(int k=0;k<9;k++) {
                    V pt=Polar(k*Turn/9+t*.6f,r);
                    d.Gem(p.echoX+pt.x,p.echoY+pt.y,2.4f,6,col);
                }
            }
            d.Glow(p.x,p.y-70,121,Porcelain.Alpha(.26f*Bell(p.echo/1.28f)));
        }
        // When called away from a marker, the paper swallow answers with
        // a short flight. The arc leads to a sound, never to a hidden letter.
        void Compass()
        {
            Mark m=p.bearing;
            V a=p.departure;
            V delta=new V(m.x,m.y-(m.kind==Sign.Star?65:m.order>0?209:128))-a;
            float sec=2.18f-p.flight;
            float u=Sat(sec/1.9f),fade=Bump(0,.23f,1.48f,2.18f,sec);
            float span=Min(delta.Length,Min(803,580/Max(.25f,Abs(delta.Unit.y))));
            V b=a+delta.Unit*span;
            float lift=Clamp(span*.35f,53,211)*(m.y>800?.31f:1);
            V c1=Mix(a,b,.32f)+(V)(0,-lift);
            V c2=Mix(a,b,.67f)+(V)(0,-.65f*lift);
            V At(float v)=>Bezier(a,c1,c2,b,1-Sq(1-Sat(v)));
            V tip=At(u),direction=tip-At(u-.025f);
            d.Fade(fade);
            V prev=tip;
            for(int i=1;i<=48;i++) {
                float q=i/48f;
                V pt=At(u-q*.57f);
                float z=1-q;
                d.Taper(prev,pt,2.7f*z,2.3f*z,Gold.Alpha(z),Cream.Alpha(z));
                if(i%3==0) {
                    V crumb=pt+(V)(6*Sin(t*3+i),q*44*Sin(t*4+i));
                    d.Glow(crumb.x,crumb.y,18*z,Butter.Alpha(.66f*z));
                    Star(crumb.x,crumb.y,(3+Sin(t*8+i))*z,Cream);
                }
                prev=pt;
            }
            d.At(tip.x,tip.y,.84f,Atan2(direction.y,direction.x));
            d.Glow(0,0,88,Butter.Alpha(.89f));
            d.Glow(0,0,52,Cream.Alpha(.9f));
            d.Push(0,0,1,.65f+.43f*Cos(sec*14));
            Kite(0,0,1.19f,0,27);
            d.Pop();d.Pop();d.Pop();
        }
        void Effects()
        {
            if(p.glitter>0) {
                float u=1-p.glitter/.63f;
                d.Glow(p.bloomX,p.bloomY,148,Cream.Alpha(.83f*(1-u)));
                d.At(p.bloomX,p.bloomY,1,u*.7f,1-u);
                for(int j=0;j<7;j++) {
                    float a=j*Turn/7;
                    V v=Polar(a,120*u);d.At(v.x,v.y,.96f,a);
                    d.Brush((0,0),(28,5),(43,2),(49,0),.2f,32,2,0xff7360,Porcelain,8);d.Pop();
                }
                d.Pop();
            }
            if(p.vibe>0&&p.ending<=0&&p.lastMark?.kind!=Sign.Bell) {
                float u=p.vibe/2.8f;
                d.Fade(s.id==7?.34f:.68f);
                d.Glow(p.wx,p.wy,334,shine.Alpha(.46f*Bell(u)));
                d.Glow(p.wx,p.wy,146,Porcelain.Alpha(.36f*Bell(u)));
                d.Pop();
            }
            for(int j=0;j<p.used;j++){
                ref Mote m=ref p.motes[j];float f=m.age/m.life;
                float a=Smooth(1,.5f,f),r=m.r*a;
                Ink i=m.ink.Alpha(a);
                if(m.kind==Fleck.Drop)d.Line(m.x,m.y,m.x-.028f*m.dx,m.y-.028f*m.dy,r*.54f,i);
                else if(m.kind==Fleck.Spark){d.Glow(m.x,m.y,r*6,i.Alpha(.51f));Star(m.x,m.y,r*2.6f,i);}
                else if(m.kind==Fleck.Dust)d.Oval(m.x,m.y,r,r*.47f,i.Alpha(.68f),7);
                else {
                    d.At(m.x,m.y,r,m.spin*m.age);
                    d.Brush((-1,0),(-.62f,-.67f),(0,.17f),(2,0),.21f,2.1f,.21f,i,i.To(Cream.Alpha(a),.4f),6);
                    d.Pop();
                }
            }
        }
    }
}
