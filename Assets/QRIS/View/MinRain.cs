using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        static readonly Ink MinRainInk=0x737781;
        static readonly Ink MinRainLight=0xfff7e4;

        void MinLoosePetals(float width,bool pale,float seed)
        {
            // Bracts come free beneath the painted clusters. The upper edges of a
            // paper-thin petal catch the light on alternate half-turns as it falls.
            for(int i=0;i<7;i++) {
                int k=(int)seed+i*73;
                float u=Fract(t*Range(k,.16f,.26f)+Hash(k+1));
                float phase=Hash(k+2)*Turn, turn=phase+u*Range(k+3,7,13);
                float x=(pale?-1:1)*width*Range(k+4,.13f,.65f)
                    -41*u+14*(Sin(turn)-Sin(phase))*u;
                float y=-width*Range(k+5,.29f,.44f)*(1-u*u);
                Ink face=pale?((Ink)0xf3dbbe):((Ink)0xd95565);
                Ink back=pale?((Ink)0xfff2d9):((Ink)0xf1a49b);
                d.At(x,y,Range(k+6,.62f,.99f),turn*.62f,Bell(u)*.86f);
                d.Brush((-4,-1),(-2,-3),(2,1),(5,1),.15f,1+4*Abs(Sin(turn)),.1f,
                    face.To(back,.5f+.5f*Cos(turn)),back,6);
                d.Pop();
            }
        }

        void MinEaveDrop(float x,float y,float height,float rate,float offset)
        {
            float u=Fract(t*rate+offset);
            float fall=Sat((u-.62f)/.38f);
            float dy=height*fall*fall;
            float size=Smooth(.04f,.63f,u)*(1-Smooth(.95f,1,u));
            float dx=x-7*fall*fall;
            d.Taper((dx+.3f,y+dy-2-8*fall),(dx,y+dy),.6f,2.7f*size,
                MinRainInk.Alpha(.46f*size),MinRainLight.Alpha(.89f*size));
            d.Oval(dx,y+dy,1.6f*size,2.2f*size,MinRainLight.Alpha(size*.88f),8);
        }

        void MinDrizzle(bool near)
        {
            // Anchor the rain field in the world. A column's endpoints wrap outside
            // the visible page, including at the high letter and the final zoom.
            const int spacing=200;
            int first=(int)Floor(left/spacing)-1, last=(int)Ceiling(right/spacing)+1;
            float span=bottom-top+100;
            for(int col=first;col<=last;col++) {
                for(int j=0;j<(near?3:8);j++) {
                    int k=col*571+j*71+(near?413:17);
                    float speed=Range(k,375,650)*(near?1.28f:1);
                    // Fixed pitch keeps paths continuous while camera zoom changes.
                    const float pitch=1450;
                    float y=top-45+Wrap(Hash(k+1)*pitch+t*speed-top,pitch);
                    if(y>top+span) continue;
                    float slant=.115f+.055f*Sin(t*.41f+col*.6f);
                    float x=col*spacing+Hash(k+2)*spacing-y*slant;
                    float len=Range(k+3,12,near?37:26);
                    float opacity=Range(k+4,.15f,.35f);
                    if(near) {
                        // Keep facial expressions, the canopy and the feet readable.
                        float actor=Smooth(182,260,Abs(x-p.x))
                            +Smooth(155,235,Abs(y-(p.y-84)));
                        opacity*=Sat(actor);
                        if(p.ending>0) opacity*=.62f;
                    }
                    Ink colour=j%3==1?MinRainLight:MinRainInk;
                    d.Taper((x+slant*len,y-len),(x,y),.35f,near?1.55f:1.24f,
                        colour.Alpha(opacity*.18f),colour.Alpha(opacity));
                }
            }
        }

        partial void FlowerFront()
        {
            if(p.book.quiet) return;
            MinDrizzle(true);
            // Small flattened splashes within wet brick, away from its jump lips.
            // Paper leaves and moving platforms have their own surface treatment.
            foreach(var ledge in s.ledges) {
                if(ledge.kind!=Land.Arch || ledge.Right<left || ledge.X>right) continue;
                for(float at=ledge.X+65;at<ledge.Right-42;at+=126) {
                    int k=(int)at;
                    float x=at+Range(k,-21,26);
                    if(!Seen(x,18) || Abs(x-p.x)<112) continue;
                    float u=Fract(t*Range(k+1,.37f,.76f)+Hash(k+2))*3.8f;
                    if(u>=1) continue;
                    float y=ledge.Top(x)+2;
                    d.Arc(x,y,1+u*10,.5f+1.5f*u,.17f,PI*1.7f,.92f,
                        MinRainLight.Alpha(.62f*Bell(u)),12);
                    if(u<.55f) {
                        d.Dot(x-5*u,y-4*Bell(u/.55f),.8f,MinRainLight.Alpha(.66f),6);
                    }
                }
            }
        }
    }
}
