using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        const float LeftSeat=8852, Carpet=670, Divider=8874;
        static readonly Ink TheatreDark=0x201829, Velvet=0x492535,
            Footlight=0xffc273, Lamplight=0xffeab0;
        float InTheatre=>Smooth(8179,8330,p.x);
        float PushIn=>p.book.quiet?0:Smooth(.48f,3.92f,p.ending);

        // The doorway, aisle and pair of chairs share the player's world.
        // Only the distant proscenium and nearer rows have independent parallax.
        void HallBack()
        {
            if(p.x<=8090)return;
            float enter=InTheatre,wet=d.wet;
            d.At(left,top,1/p.zoom);
            if(enter<1) {
                float shade=Smooth(8090,8204,p.x);
                d.wet=.12f;
                d.Cover(TheatreDark.Alpha(.973f*shade));
                var foot=p.ToView(p.x,Carpet);
                d.Glow(foot.x,foot.y,734,153,Footlight.Alpha(.47f*shade));
            }
            if(enter>0) {
                d.water=2;
                d.vignette=Lerp(d.vignette,.25f,enter);
                d.wet=.42f;
                d.Fade(enter);
                Auditorium();
                d.Pop();
            }
            d.Pop();
            d.wet=wet;
            if(enter>0&&p.ending<=0) {
                d.Fade(enter);
                DrawSeats();
                d.Pop();
            }
        }

        void Marquee()
        {
            if(right<7820||p.x>=8330)return;
            // The lobby sits behind the sloping last span of the promenade.
            d.At(8268,Carpet,.56f);
            d.Push(-768,-965);
            d.Picture(Art.Id("InkShowHouse"),0,0,1536,1024);
            float a=p.book.quiet?0:t;
            for(int i=0;i<2;i++) {
                float x=i==0?483:1054;
                d.Glow(x,664,131,207,Lamplight.Alpha(.42f+.09f*Sin(a*2+i)));
                d.Glow(x,666,47,Lamplight.Alpha(.67f));
                for(int j=0;j<12;j++) {
                    float u=j/11f;
                    float x0=Lerp(110,342,u);
                    float bright=.4f+.47f*Cos(6*u-3*a);
                    d.Glow(768+(2*i-1)*x0,397+71*u*u+10*u,35,Footlight.Alpha(.3f+bright*.45f));
                }
            }
            d.Glow(768,650,113,Lamplight.Alpha(.4f+.06f*Sin(a*2.4f)));
            d.Glow(768,924,266,59,Footlight.Alpha(.38f));
            d.Pop();d.Pop();
            d.Glow(8268,Carpet,210,30,Footlight.Alpha(.56f));
        }

        void Auditorium()
        {
            // Register the stage on the microphone foot. In the closing shot it
            // arrives at the same point as its painted counterpart on page one.
            float reach=PushIn;
            float z=Lerp(1.027f,2.05f,reach);
            V foot=Mix((286+Clamp((8880-p.camX)*.131f,-10,101),
                        454+Clamp((468-p.camY)*.27f,-19,42)),(336,515),reach);
            d.At(foot.x,foot.y,z);
            d.Push(-382,-490);
            d.Picture(Art.Id("ShowHall"),0,0,1672,941);
            float a=p.book.quiet?0:t;
            float warm=.54f+.13f*Sin(a*1.39f);
            d.Glow(477,51,305,231,Footlight.Alpha(warm));
            for(int i=0;i<6;i++) {
                V at=i==0?(95,300):i==1?(794,332):i==2?(881,211):
                     i==3?(1105,101):i==4?(880,361):(1105,322);
                d.Glow(at.x,at.y,56,104,Lamplight.Alpha(.44f+.11f*Sin(a*2+i*1.4f)));
            }
            d.Glow(383,467,382,160,Lamplight.Alpha(.24f+.07f*Sin(a*1.88f)));
            d.Glow(375,490,231,16,Paper.Alpha(.54f));
            Comic();
            Microphone();
            if(!p.book.quiet) {
                // Motes rise and drift inside the narrow cone, away from the
                // aisle. They also mark the depth between performer and stage.
                for(int i=0;i<59;i++) {
                    int k=63*i+1;
                    float h=Fract(Hash(k)+t*Range(k+1,.032f,.086f));
                    float tx=382-73*h+Range(k+2,-95,102)*(1-.92f*h)+6*Sin(t+k);
                    float ty=481-296*h;
                    float glint=(.53f+.42f*Sin(t*1.8f+k))*Bell(h);
                    d.Dot(tx,ty,Range(k+3,.46f,1.81f),Paper.Alpha(glint*.91f));
                    if(i%6==0)d.Glow(tx,ty,11,Paper.Alpha(glint*.58f));
                }
            }
            d.Pop();d.Pop();
            d.Gradient(0,599,1600,305,TheatreDark.Alpha(0),TheatreDark.Alpha(.87f));
        }

        // An old brass microphone on the raised stage. Its stand is permanent
        // scenery and stays put when the player jumps or walks either way.
        void Microphone()
        {
            d.Push(382,490);
            Ink stem=0x562c2d, shade=0x2f2331;
            d.Oval(6,1,22,1.55f,stem.Alpha(.34f));
            d.Oval(0,-1,12,1.73f,shade);
            d.Taper((0,-3),(0,-83),2.3f,1.6f,shade,stem);
            d.Line(-.44f,-6,-.44f,-82,.6f,Footlight);
            d.Taper((0,-1),(0,-7),7,2,stem,shade);
            d.Arc(0,-89,5.3f,6.1f,0,PI,1.1f,stem);
            d.Line(0,-86,0,-98,7.6f,stem);
            d.Oval(0,-98,3.8f,2.6f,stem);
            d.Oval(0,-86,3.8f,2,stem);
            for(int i=0;i<5;i++)d.Line(-3.7f,-97+i*2,2.23f,-97+i*2,.64f,Footlight);
            d.Line(-1.21f,-99,-1.21f,-86,.83f,Lamplight);
            d.Glow(-3,-98,7,Lamplight.Alpha(.49f));
            d.Pop();
        }

        bool Seated()
        {
            if(p.ending<=0)return false;
            DrawSeats();
            return true;
        }

        void HallFront()
        {
            if(InTheatre<=0)return;
            d.At(left,top,1/p.zoom,0,InTheatre);
            FrontRows();
            d.Pop();
        }
    }
}
