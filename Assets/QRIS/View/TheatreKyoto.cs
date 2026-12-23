using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int Machiya=Art.Id("InkShowMachiya"), Willow=Art.Id("InkShowWillow"),
            Tearoom=Art.Id("InkShowTea"), Noren=Art.Id("InkShowNoren"), Lamps=Art.Id("InkShowLamps");
        static readonly Ink KojiInk=0x201b35, Cedar=0x523344, KojiGlow=0xffb65c;
        float Evening=>p.book.quiet?0:t;

        // The eaves share a level sill with the street. The narrow house
        // surrounds the last bell. The open gap past the tea shop frames LLQ.
        void KyotoHouse(Prop prop)
        {
            if(prop.x<1000) {
                d.At(0,0,.511f);
                d.Picture(Machiya,-853,-849,1706,922);
                d.Glow(-192,-261,268,274,KojiGlow.Alpha(.34f+.055f*Sin(Evening*2.94f)));
                d.Glow(590,-269,171,201,Lamplight.Alpha(.29f+.1f*Sin(Evening*1.98f)));
                d.Glow(-435,-212,423,200,Footlight.Alpha(.15f));
                d.Pop();
            } else {
                d.At(0,0,prop.x>10000?.43f:.417f);
                d.Picture(Willow,-627,-1184,1254,1254);
                d.Glow(256,-439,258,225,KojiGlow.Alpha(.41f+.09f*Cos(2.47f*Evening)));
                d.Glow(-226,-833,362,177,Footlight.Alpha(.13f+.048f*Sin(Evening*1.86f)));
                // The upper edge stays attached to the bamboo rod in each pose.
                float cycle=p.book.quiet?0:Wrap(Evening+prop.x*.001f,3.9f);
                int pose=(int)(8*Smooth(.41f,2.69f,cycle))%8;
                float u=pose%4*.25f,v=pose/4*.5f;
                float selvage=pose<4?116:117;
                d.Image(Noren,-103,-477-selvage*300/443.5f,300,300,
                        u,v,u+.25f,v+.5f,Ink.White);
                d.Pop();
            }
        }

        void KyotoTea()
        {
            // Leave space to the right of the screen for the final handoff.
            d.At(0,0,.366f);
            d.Push(-1350,-778);
            d.Picture(Tearoom,0,0,1774,887);
            d.Glow(217,445,297,325,KojiGlow.Alpha(.26f+.07f*Sin(2.47f*Evening)));
            d.Glow(765,594,399,81,Footlight.Alpha(.24f));
            if(!p.book.quiet) {
                for(int i=0;i<3;i++) {
                    float x=i==0?727:i==1?769:809,y=i==0?562:576;
                    float a=t*1.63f+i*3.78f;
                    float w=13*Sin(a);
                    d.Brush((x,y),(x+w,y-33),(x-9+w,y-65),(x+16*Cos(a),y-99),
                        1,11,16,Paper.Alpha(.47f),Paper.Alpha(0));
                }
            }
            d.Pop();d.Pop();
        }

        static readonly V[] Rings={(319,74),(286,52),(251,66),(227,82)};
        void PaperChochin(V anchor,int style,float size,float power,float angle)
        {
            float u=style*.25f;
            V peg=Rings[style];
            d.At(anchor.x,anchor.y,size,angle);
            float hot=Sat(power);
            Ink amber=style%2==0?0xff7940:0xffc45d;
            d.Glow(0,29,99,104,amber.Alpha(hot*.55f));
            d.Image(Lamps,-peg.x*.099f,-peg.y*.099f,543*.099f,724*.099f,
                    u,0,u+.25f,1,((Ink)0x644663).To(Ink.White,hot));
            d.Glow(0,33,35,44,Lamplight.Alpha(hot*.38f));
            d.Pop();
        }

        // The three playable lamps use the same paper as the ones in the street.
        void KyotoLamp(float x,float y,float size,float power,float roll,int seed)
        {
            float sway=p.book.quiet?0:roll+Sin(Evening*2.05f+seed)*.065f;
            float top=y-32*size;
            int style=(int)Range(seed+7,0,4);
            // Marker passes its world X as the seed. Give each note its own
            // silhouette and leave headroom beneath the playable string.
            if(y<0)foreach(var note in s.marks) {
                if(note.kind!=Sign.Lantern||note.x!=seed)continue;
                style=note.order-1;
                top-=12;size*=.89f;
                break;
            }
            d.Line(x,y-54*size,x,top,1.3f,KojiInk);
            PaperChochin((x,top),style,size,power,sway);
        }

        static (V start,V left,V right,V end,int count) StreetCord(Prop prop)
        {
            float lo=prop.x<2000?-381:prop.x>8000?-307:-203;
            float hi=prop.x<2000?354:prop.x>8000?139:397;
            int count=prop.x<2000?7:prop.x>8000?5:6;
            float h=prop.x>8000?283:337;
            V a=(lo,-h),b=(Lerp(lo,hi,.31f),-h+82);
            V end=(hi,-h+14),c=(Lerp(lo,hi,.72f),-h+84);
            return (a,b,c,end,count);
        }

        void KyotoLanterns(Prop prop)
        {
            var line=StreetCord(prop);
            Post(line.start);Post(line.end);
            KyotoCord(line.start,line.left,line.right,line.end,line.count,prop.x>8000?2:0,prop.x*.01f);
            void Post(V cap) {
                float x=cap.x,y=cap.y;
                d.Taper((x,5),(x,y-9),10,6.4f,KojiInk,Cedar);
                d.Taper((x+2,3),(x+2,y-9),1.63f,.9f,mid,Footlight.Alpha(.66f));
                d.Taper((x,2),(x,-30),16,13,KojiInk,Cedar);
                d.Oval(x,y-9,5.5f,2.8f,KojiInk);
                d.Dot(x,y-13,3.63f,Footlight.Alpha(.73f));
                for(int k=0;k<3;k++)d.Oval(x,y+2.6f*k,4.8f,1.4f,Cedar.To(KojiGlow,.33f));
            }
        }

        void KyotoStreetReflections(Ledge street)
        {
            foreach(var prop in s.props) {
                if(prop.kind!=Feature.LanternString||!street.Contains(prop.x))continue;
                var line=StreetCord(prop);
                float origin=prop.x-street.X;
                for(int i=0;i<line.count;i++) {
                    V hook=Bezier(line.start,line.left,line.right,line.end,(i+1f)/(line.count+1));
                    float phase=Evening*1.86f-i*.44f+prop.x*.01f;
                    float x=origin+prop.s*(hook.x-3*Sin(phase));
                    Ink light=i%2==0?KojiGlow:Lamplight;
                    d.Glow(x,2,43,5,light.Alpha(.29f+.045f*Cos(phase)));
                    d.Oval(x-3,1,9,1,light.Alpha(.33f),12);
                }
                d.Oval(origin+prop.s*line.start.x,1,11,2,KojiInk.Alpha(.61f));
                d.Oval(origin+prop.s*line.end.x,1,11,2,KojiInk.Alpha(.61f));
            }
        }

        void KyotoEaveLights()
        {
            // The cord is tied behind the tea shop's ridge cap and the
            // lower eave of the willow house. It clears the hands in the close-up.
            KyotoCord((9623,343),(9807,385),(10007,365),(10218,296),4,3,9.2f);
        }

        void KyotoNoteTies(Prop gate)
        {
            // Orchestra draws this sagging main cord. Marker starts its three
            // vertical drops at -258; join each one to its place on the curve.
            d.At(gate.x,gate.y,gate.s);
            foreach(var note in s.marks) {
                if(note.kind!=Sign.Lantern)continue;
                float x=(note.x-gate.x)/gate.s;
                float u=.5f+x/1042;
                V tie=Bezier((-521,-390),(-185,-192),(185,-192),(521,-390),u);
                if(tie.y<-258)d.Line(tie,(x,-258),1.65f,KojiInk);
                else d.Curve((x,-258),(x-7,-265),(x-8,tie.y-2),tie,1.2f,KojiInk,10);
                d.Oval(tie.x,tie.y,3.1f,2.2f,Cedar,10);
                d.Line(tie.x-.8f,tie.y-2,tie.x+.6f,tie.y+1.1f,1.1f,Footlight);
            }
            d.Pop();
        }

        void KyotoCord(V a,V b,V c,V end,int count,int first,float phase)
        {
            d.Curve(a,b,c,end,2.4f,KojiInk,32);
            d.Curve(a,b,c,end,.75f,Cedar,32);
            for(int i=0;i<count;i++) {
                float u=(i+1f)/(count+1);
                V hook=Bezier(a,b,c,end,u);
                float size=i%2==0?.87f:.73f;
                float theta=Evening*1.86f-i*.44f+phase;
                float angle=p.book.quiet?0:.085f*Sin(theta)+.025f*Sin(theta*1.89f);
                float cord=i%2==0?11:22;
                V neck=hook+Polar(PI*.5f+angle,cord);
                d.Line(hook,neck,1.39f,KojiInk);
                d.Dot(hook.x,hook.y,2.43f,Cedar);
                PaperChochin(neck,(first+i)%4,size,.91f+.09f*Cos(theta),angle);
            }
        }
    }
}
