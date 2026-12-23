using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        // Curves in seconds from the last voluntary response of each chapter.
        // The feet, the props and the hand holding each prop share the same pose.
        readonly struct Gesture
        {
            public readonly float kiss,photo,seat,sip,flower,kneel,touch,look,bottle,rest,offer;
            public Gesture(int chapter,float time)
            {
                kiss=chapter==1?Smooth(1.05f,2.19f,time):0;
                photo=chapter==2?Smooth(.57f,1.73f,time):0;
                seat=chapter==3?Smooth(.44f,1.54f,time):0;
                sip=chapter==3?Bump(2.2f,3.01f,3.31f,4.53f,time):0;
                flower=chapter==5?Smooth(.89f,1.47f,time):0;
                kneel=chapter==6?Smooth(.41f,1.54f,time):0;
                offer=chapter==6?Smooth(1.23f,2.08f,time):0;
                touch=chapter==8?Bump(.97f,1.84f,2.04f,2.74f,time):0;
                look=chapter==8?Smooth(1.95f,3.28f,time):0;
                bottle=chapter==8?Smooth(.19f,.79f,time):0;
                rest=chapter==0||chapter==7?0:Smooth(.42f,1.38f,time);
            }
            public float reach=>Max(Max(kiss,seat),Max(Max(kneel,photo),flower));
        }

        void SupperBowl(V hand,float seen,bool spicy,float lift)
        {
            d.At(hand.x+1,hand.y-3,1,-.14f-.27f*lift,seen);
            d.Silk((-10,-4),(-9,0),(-6,5),(0,5),
                    (10,-4),(9,0),(6,5),(0,5),0xfff2c4,0xc6e1de,12);
            d.Oval(0,-4,10,2.2f,Cream);
            d.Oval(0,-3.7f,8.4f,1.5f,spicy?Vermilion:Gold);
            d.Curve((-8,-1),(-5,2),(5,2),(8,-1),1,0x4f6771,8);
            d.Line(-6,-5,9,-21+lift*7,1.24f,Shadow);
            d.Line(-4,-5,13,-19+lift*7,1.2f,Shadow);
            for(int j=0;j<2;j++){
                float u=Fract(j*.5f+t*.58f);
                V a=(-6+5*j,-6-12*u);
                d.Brush(a,a+(V)(6,-4),a+(V)(-3,-7),a+(V)(-1,-11),
                    1.6f,1.4f,.1f,Cream.Alpha(Bell(u)*.76f),Cream.Alpha(0),8);
            }
            d.Pop();
        }

        void Moments()
        {
            float sec=p.ending;
            if(sec<=0)return;
            V centre=(s.Exit.x,s.Exit.y);
            d.At(centre.x,centre.y);
            if(s.id==2) {
                float flash=Bump(2.4f,2.48f,2.54f,3.02f,sec);
                if(flash>0) {
                    d.Fade(flash);
                    d.Glow(-90,-80,461,Porcelain.Alpha(.72f));
                    d.Glow(-90,-80,132,Ink.White);
                    Star(-90,-80,51,Cream);
                    d.Line(-580,-80,410,-80,.76f,Butter);
                    d.Pop();
                }
            }
            if(s.id==1||s.id==5) {
                // Small blossoms rise from the feet, leaving the faces clear.
                bool rose=s.id==5;
                float amount=Bump(.48f,1.63f,3.45f,4.73f,sec);
                int count=rose?99:52;
                d.Fade(amount);
                for(int i=0;i<count;i++) {
                    int n=i*889;
                    float u=Fract(Hash(n)+sec*Range(n+1,.13f,.27f));
                    float phase=Hash(n+3)*Turn+u*(rose?6:-5);
                    float r=Range(n+2,132,380)*(.65f+.49f*u);
                    float x=r*Cos(phase),y=-369*u+36*Sin(phase);
                    float weight=Bell(u)*(1-Smooth(125,22,Abs(x))*Smooth(120,26,Abs(y+97)));
                    d.At(x,y,Range(n+4,.36f,1.19f),phase*2,weight);
                    if(i%7==0)Flower(0,0,7,i%2==0?Cream:Vermilion,Sun);
                    else d.Brush((-5,0),(-2,-7),(5,-6),(6,1),.2f,12,.5f,i%2==0?Cream:((Ink)0xf66c56),Butter,7);
                    d.Pop();
                }
                d.Pop();
            }
            if(s.id==8) {
                float a=Bump(1.8f,2.22f,3.75f,4.7f,sec);
                d.Fade(a);
                for(int i=0;i<7;i++) {
                    float u=Sat((sec-1.88f-i*.092f)/1.92f);
                    V q=Bezier((-4,-121),(-12,-160),(35*i-84,-155),(63*i-184,-290-52*Sin(i)),u);
                    Star(q.x,q.y,6*Bell(u),Porcelain);
                    d.Glow(q.x,q.y,42,((Ink)0x79f3bf).Alpha(.7f*Bell(u)));
                }
                d.Pop();
            }
            d.Pop();
        }

    }
}
