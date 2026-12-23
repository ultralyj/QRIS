using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int ComicSheet=Art.Id("InkShowComic"), ExitSheet=Art.Id("InkShowExit");
        static readonly int Seating=Art.Id("InkShowSeats"), Laughter=Art.Id("InkShowLaughter");
        static readonly int HouseRows=Art.Id("InkShowRows"), Glance=Art.Id("InkShowTurn");

        static readonly Cel[] ComicPoses={
            new Cel(ComicSheet,0,236,452,.244f),new Cel(ComicSheet,1,205,453,.241f),
            new Cel(ComicSheet,2,197,452,.245f),new Cel(ComicSheet,3,188,452,.243f),
            new Cel(ComicSheet,4,235,448,.244f),new Cel(ComicSheet,5,221,448,.243f),
            new Cel(ComicSheet,6,193,447,.242f),new Cel(ComicSheet,7,171,448,.242f)
        };
        static readonly Cel[] ExitPoses={
            new Cel(ExitSheet,0,221,456,.238f),new Cel(ExitSheet,1,216,455,.238f),
            new Cel(ExitSheet,2,209,455,.238f),new Cel(ExitSheet,3,199,454,.238f),
            new Cel(ExitSheet,4,221,454,.238f),new Cel(ExitSheet,5,213,456,.238f),
            new Cel(ExitSheet,6,206,455,.238f),new Cel(ExitSheet,7,204,455,.238f)
        };

        void Comic()
        {
            float e=p.ending;
            if(e>=3.78f)return;
            float exit=Max(0,e-1.98f);
            float dist=120*exit*Smooth(0,.24f,exit);
            float x=401-dist;
            d.Fade(Smooth(3.78f,3.48f,e));
            d.Glow(x+12,488,67,9,Velvet.Alpha(.48f));
            d.Oval(x,487,16.5f,1.62f,TheatreDark.Alpha(.53f));
            float tilt=p.book.quiet?0:.019f*Sin(3.4f*t)+.012f*Cos(6*t);
            d.At(x,487,1,tilt*Smooth(1.18f,.55f,e));
            if(exit>0) {
                var pose=exit<.16f?ComicPoses[6]:ExitPoses[Frame(Fract(dist/111f))];
                PaintCel(pose,Ink.White.To(0x745562,Smooth(56,206,dist)));
            } else {
                // Hold the pause, the punch line and the bow against the same
                // floor mark. The applause cue belongs to the house at 0.72 s.
                float speech=Wrap(t-e,4.64f);
                int n=speech<1.15f?0:speech<2.08f?1:speech<3.31f?2:3;
                int z=e<.18f?n:e<.65f?3:e<1.28f?4:e<1.83f?5:3;
                PaintCel(ComicPoses[z],Ink.White);
            }
            d.Pop();d.Pop();
        }

        void DrawSeats()
        {
            float e=p.ending,reach=PushIn;
            var pair=Mix(p.ToView(Divider,Carpet),(1211,1015),reach);
            float z=Lerp(.178f*p.zoom,1.39f,reach);
            d.At(left,top,1/p.zoom);
            d.At(pair.x,pair.y,z);
            AisleChairs();
            d.Glow(0,0,523,67,TheatreDark.Alpha(.9f));
            d.Oval(0,-12,259,15,TheatreDark.Alpha(.55f));
            d.Glow(-151,-254,379,429,Footlight.Alpha(.24f));
            SeatAnimation(e);
            d.Pop();d.Pop();
            if(e<=0)Ticket();
            else if(e<.425f)FindSeat(e);
        }

        // The two reserved places are the aisle end of a longer bank. Keep the
        // neighbouring row on the same camera move, clear of the actors' faces.
        void AisleChairs()
        {
            Ink tint=0xb09ca5;
            d.Glow(951,0,1596,88,TheatreDark.Alpha(.93f));
            d.Gradient(252,-147,2022,99,Velvet,TheatreDark);
            for(int i=0;i<8;i++) {
                float x=359+251*i;
                d.Taper((x,-83),(x,-6),42,30,TheatreDark,Velvet);
                d.Oval(x,-6,49,7,TheatreDark);
            }
            d.Image(HouseRows,204,-664,2090,656,0,0,1,525f/941,tint);
        }

        void Ticket()
        {
            float a=p.book.quiet?0:t;
            d.At(LeftSeat,Carpet-84+3.4f*Sin(a*2.81f),1,-.17f+.06f*Sin(a*1.75f));
            d.Glow(0,0,85,Footlight.Alpha(.38f+.1f*Sin(a*1.81f)));
            d.Glow(0,0,31,Lamplight.Alpha(.68f));
            d.Fill(-11,-6,22,12,Paper);
            for(int side=-1;side<=1;side+=2) {
                d.Dot(11*side,0,1.52f,Velvet);
                d.Line(-9,side*4,9,side*4,.72f,Seal);
            }
            for(int j=-2;j<=2;j++)d.Line(5,j*2,5,j*2+.9f,.71f,Seal);
            d.Gem(-3,0,2.42f,3.25f,Seal);
            d.Pop();
        }

        void FindSeat(float e)
        {
            // The E range includes both ends of the row. Ease from the actual
            // approach side into the left-hand place, even at maximum reach.
            float dx=p.x-LeftSeat,side=dx>0?-1:1;
            float offset=dx*Smooth(.394f,.185f,e);
            float step=Abs(dx)*(Exp(3.8f*Max(0,e-.001f))-1);
            int key=(int)Floor(Fract(p.stride/Turn+step/169)*16+.5f)%16;
            d.Push(LeftSeat+offset,Carpet,side,1,0,Smooth(.425f,.352f,e));
            d.Glow(0,1,55,9,Shadow.Alpha(.44f));
            PaintCel(Abs(offset)>8?Strides[key]:Still,Ink.White);
            d.Pop();
        }

        // These are entire two-chair drawings on a shared peg at their divider.
        // The sheets have different margins. Keep both chair backs aligned.
        void SeatCel(int n,float alpha)
        {
            if(alpha<=0)return;
            int frame=n%4;
            float u=frame%2*.5f,v=frame/2*.5f;
            float scale=n>=4?.868f:1;
            float x=scale*(n>=4?315:310),y=scale*(n<4?602:n<8?597:n<10?606:580);
            d.Image(n<4?Seating:n<8?Laughter:Glance,-x,-y,627*scale,627*scale,u,v,u+.5f,v+.5f,
                Ink.White.Alpha(alpha));
        }
        static readonly int[] SeatKeys={0,1,2,3,4,5,6,8,9,7,10,11,10};
        static readonly float[] SeatTimes={.397f,.52f,.65f,.78f,1.03f,1.42f,1.77f,1.98f,2.28f,2.84f,3.11f,3.52f};
        void SeatAnimation(float e)
        {
            int i=0;
            while(i<SeatTimes.Length&&e>SeatTimes[i]+.05f)i++;
            float u=i>=SeatTimes.Length?0:Smooth(SeatTimes[i]-.05f,SeatTimes[i]+.05f,e);
            SeatCel(SeatKeys[i],2*(1-u));
            if(u>0)SeatCel(SeatKeys[i+1],u);
        }

        void FrontRows()
        {
            // Broad silhouettes pass below the walking line. On the push-in
            // the camera sees past their heads to the pair and the next row.
            float reach=PushIn;
            float move=p.book.quiet?0:(8880-p.camX);
            float aisle=p.ToView(LeftSeat,Carpet).y;
            float y=Lerp(Max(673,aisle+18),1078,reach);
            if(y<900) {
                float z=.62f+.28f*reach;
                Row(y,move*1.34f-421,z,true,0xafa2b4);
            }
            float lip=Lerp(803+(aisle-652)*.19f,735,reach);
            d.Gradient(0,lip+43,1600,101,TheatreDark.Alpha(0),TheatreDark);
            Row(lip,Lerp(move*1.6f-277,-121,reach),Lerp(.88f,1.31f,reach),false,0xab9ab2);
        }

        void Row(float y,float x,float z,bool audience,Ink tint)
        {
            float width=1613*z;
            float v0=audience?0:525,v1=audience?525:941;
            float top=y-(audience?172:101)*z;
            for(float start=Wrap(x,width)-width;start<1600;start+=width) {
                d.Image(HouseRows,start-28*z,top,1672*z,(v1-v0)*z,
                    0,v0/941,1,v1/941,tint);
            }
        }
    }
}
