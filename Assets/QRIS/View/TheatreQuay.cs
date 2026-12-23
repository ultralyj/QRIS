using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        // The opening walk borrows its colours from Estuary. The lamp and
        // the dock line sit on fixed features of the individual paintings.
        void HarbourLamp()
        {
            const float size=.207f;
            d.Picture(Art.Id("InkShowBeacon"),-362*size,-2154*size,724*size,2172*size);
            float a=p.book.quiet?0:t*.56f;
            float intensity=.65f+.26f*Cos(a);
            d.At(0,-(2154-371)*size,1,.12f+.24f*Sin(a));
            float wet=d.wet;
            d.wet=.16f;
            d.Quad((0,-11),(1110,-97),(1110,98),(0,12),Paper.Alpha(intensity*.69f),
                Paper.Alpha(0),Cream.Alpha(0),Lamplight.Alpha(intensity*.4f));
            d.Glow(0,0,139,76,Lamplight.Alpha(intensity*.84f));
            d.Glow(6,0,42,35,Paper.Alpha(intensity));
            d.wet=wet;
            d.Pop();
        }

        void HarbourBicycle()
        {
            if(!Seen(45,152))return;
            const float size=.134f;
            d.Image(Art.Id("InkShowPier"),-466*size,-815*size,1024*size,941*size,
                0,0,1024f/1672,1,Ink.White);
            if(p.book.quiet)return;
            // An occasional daisy petal escapes the basket in the sea breeze.
            for(int i=0;i<3;i++) {
                float u=Fract(t*.197f+i*.376f);
                d.At(33-83*u-7*Sin(6*u+i*4),-68-23*Sin(u*PI)+44*u*u,
                    1,8*u+i*2,Bell(u)*.85f);
                d.Oval(0,0,2.7f,1.26f,Paper,8);
                d.Pop();
            }
        }

        void HarbourHoist(Prop crane)
        {
            if(!Seen(crane.x,268))return;
            Mark chime=s.marks[1]; // The second note is suspended under the pulley.
            const float size=.36f;
            float eye=(chime.x-crane.x)/crane.s;
            d.Picture(Art.Id("InkShowCrane"),eye-1196*size,-1213*size,1254*size,1254*size);
            float a=p.book.quiet?0:t;
            float top=-(1213-76)*size;
            float end=-179-65*chime.lit+4*Sin(a*2.71f+chime.x);
            float swing=p.book.quiet?0:3.5f*Sin(a*1.66f);
            d.Push(eye,0);
            d.Line(5,top,5+swing,end,1.5f,mid);
            d.Line(-2,top,-2+swing,end,1.22f,night);
            d.Glow(0,top,55,Footlight.Alpha(.24f+.33f*chime.lit));
            d.Push(swing+1.5f,end);
            d.Oval(0,0,5,6,night);
            d.Dot(0,0,3,Footlight);
            d.Arc(4,8,5,5,-PI,-.3f,1.68f,mid,16);
            d.Line(-1,3,-1,9,2,mid);
            d.Pop();d.Pop();
        }

        void StationClock()
        {
            if(!Seen(5640,97))return;
            const float size=.277f;
            d.Image(Art.Id("InkShowPier"),-318*size,-904*size,648*size,941*size,
                1024f/1672,0,1,1,Ink.White);
            d.Push(0,-686*size);
            float a=p.book.quiet?0:t;
            float second=Floor(a)+Smooth(.85f,1,Fract(a));
            V v=Polar(second*Turn/60-PI*.5f,22.5f);
            d.Line(v*-.29f,v,1.24f,Seal);d.Dot(0,0,1.78f,Footlight);
            d.Pop();
        }

        void EstuaryStation()
        {
            if(!Seen(6360,415))return;
            const float k=.565f;
            d.At(0,0,k);
            d.Picture(Art.Id("InkShowStation"),-768,-986,1536,1024);
            d.Text("临港",0,417-986,48,Paper,18);
            float a=p.book.quiet?0:t;
            for(int i=-1;i<=1;i+=2) {
                float q=.49f+.13f*Sin(a*1.87f+i*.68f);
                d.Glow(634*i,-541,127,162,Footlight.Alpha(q));
                d.Glow(634*i,-541,43,Lamplight.Alpha(q+.31f));
            }
            d.Pop();
        }
    }
}
