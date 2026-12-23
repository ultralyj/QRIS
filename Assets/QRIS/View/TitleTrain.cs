using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int ExpressSheet=Art.Id("TitleTrain");
        static readonly float[] ExpressWindows={333,578,821,1065,1309,1548};
        static readonly float[] WheelCentres={195,352,1759,1917};
        // Coordinates on TitleTrain.png. The thresholds fall inside each
        // painted door and the four wheel treads end on the same source row.
        const float WestDoor=235,EastDoor=1821,AisleRow=431,TreadRow=512,CarHeight=.812f;
        // The outer tread sits 53.3 units beyond the east door at rest.
        // Both rails continue into the station's front pair of piers.
        const float TrackRunout=74;

        void InkExpress(float x,float y,float w,bool here)
        {
            float wet=d.wet;
            if(!here){
                d.Push(x,y-TreadRow*.35f,w/2172,.35f);
                d.Picture(ExpressSheet,0,0,2172,724,.91f);
                d.Gradient(281,259,1496,145,((Ink)0x1e405a).Alpha(.67f),((Ink)0x2b5369).Alpha(.32f));
                for(int j=0;j<6;j++){
                    float u=ExpressWindows[j]+93;
                    d.Glow(u,318,114,84,Butter.Alpha(.57f));
                    d.Line(u-72,289,u+72,289,3.2f,Paper.Alpha(.76f));
                }
                d.Glow(2095,376,243,61,Butter.Alpha(.89f));
                d.Pop();
                return;
            }

            float sx=w/(EastDoor-WestDoor);
            d.Push(x-WestDoor*sx,y-AisleRow*CarHeight,sx,CarHeight);
            foreach(float wheel in WheelCentres){
                d.Oval(wheel,TreadRow+.9f,26,2.2f,night.Alpha(.65f));
            }
            d.Picture(ExpressSheet,0,0,2172,724);
            d.wet=.5f;
            // Drive the direction from the train, independently of LLQ. She
            // can face backwards, double back or stop while the windows move.
            float passage=Ease(p.train);
            bool rightward=p.train<.5f;
            var car=s.RailCar;
            if(car!=null) {
                if(p.inTransit&&p.boarded<1.05f)rightward=p.train==0;
                if(car.X!=car.lastX)rightward=car.X>car.lastX;
            }
            float moving=Bell(p.train);
            float time=p.book.quiet?0:t;
            for(int j=0;j<6;j++) {
                float start=ExpressWindows[j],center=start+94;
                d.Glow(center,241,175,74,Butter.Alpha(.37f+.04f*Sin(time*1.96f+j*.45f)));
                d.Glow(center,418,119,31,Butter.Alpha(.29f));
                // Far hills and the passing line of lights share the same
                // world offset between neighbouring windows in both directions.
                for(int k=0;k<=22;k++){
                    float px=start+5+k*8.08f;
                    float u=px+passage*1550;
                    float ridge=347+12*Sin(u*.021f)+6*Sin(u*.051f+.36f)+4*Sin(u*.093f);
                    d.Band((px,ridge),(px,372),((Ink)0x294f6b).Alpha(.24f),
                        ((Ink)0x476d7b).Alpha(.16f),k==0);
                }
                for(int k=0;k<6;k++){
                    float dx=Wrap(28*k-passage*2880-start,168);
                    float glow=Smooth(0,13,dx)*Smooth(168,153,dx);
                    float px=start+10+dx;
                    float py=365+2.4f*Sin(k*1.2f);
                    d.Glow(px,py,14,8,Butter.Alpha(glow*.43f));
                    d.Line(px-2,py,px+2,py,1.7f,Porcelain.Alpha(glow*.8f));
                }
                for(int k=0;k<16;k++) {
                    int seed=113*j+41*k;
                    float f=Fract(Hash(seed)+time*Range(seed+1,.23f,1.09f));
                    float x0=start+Range(seed+2,15,172);
                    float drift=(rightward?-1:1)*moving*Sq(f)*8;
                    float px=x0+drift,py=282+82*Sq(f);
                    float a=Bell(f)*Range(seed+3,.21f,.66f);
                    d.Taper((x0,py-Range(seed+4,3,19)),(px,py),.49f,1.43f,Paper.Alpha(0),Paper.Alpha(a));
                    d.Oval(px,py,1.82f,1.29f,Paper.Alpha(a));
                }
                float beam=Wrap(start+passage*4800,529);
                if(beam<140){
                    float px=start+9+beam;
                    d.Quad((px,286),(px+15,286),(px+31,366),(px+10,366),
                        Paper.Alpha(.18f*Bell(beam/140)));
                }
            }
            // A narrow sliding shutter in each vestibule. The overhang at
            // each end is decorative and stays outside the collision line.
            ExpressDoor(WestDoor-27,DoorOpening(true),true);
            ExpressDoor(EastDoor-27,DoorOpening(false),false);
            d.Glow(2094,376,171,65,(rightward?Butter:Vermilion).Alpha(.8f));
            d.Glow(88,354,135,53,(rightward?Vermilion:Butter).Alpha(.63f));
            d.Oval(67,353,10,2.89f,rightward?Vermilion:Paper);
            d.Brush((295,AisleRow),(603,AisleRow),(1185,AisleRow),(1763,AisleRow),1.1f,1.8f,.8f,
                Paper.Alpha(.52f),Butter.Alpha(.65f),22);
            d.Pop();
            d.wet=wet;
        }

        float DoorOpening(bool west)
        {
            if(p.inTransit&&p.boarded>8.47f)
                return (p.train<.5f)==west?Smooth(8.47f,8.85f,p.boarded):0;
            if(p.train!=(west?0:1))return 0;
            return p.inTransit?Smooth(.88f,.17f,p.boarded):1;
        }

        void ExpressDoor(float x,float amount,bool entering)
        {
            if(amount<=0)return;
            float width=54*amount;
            float left=entering?x+54-width:x;
            d.Gradient(left,284,width,AisleRow-284,((Ink)0x4c403e).Alpha(.96f),((Ink)0xc18253).Alpha(.98f));
            d.Stain(left,285,width,AisleRow-286,((Ink)0xa87651).Alpha(.32f),entering?7:9);
            d.Glow(x+27,341,42,108,Butter.Alpha(.24f*amount));
            d.Glow(x+27,AisleRow,86,18,Butter.Alpha(.68f*amount));
            d.Line(left,AisleRow,left+width,AisleRow,2,Butter.Alpha(amount));
            float edge=entering?left:left+width;
            d.Line(edge,287,edge,AisleRow,2.45f,Porcelain.Alpha(amount*.89f));
            d.Line(left,285,left+width,285,3.9f,Porcelain.Alpha(amount));
            d.Line(left,405,left+width,405,2.7f,((Ink)0x85563e).Alpha(amount));
            // Light falls back into the vestibule from the sill.
            d.Gradient(left,406,width,AisleRow-406,Gold.Alpha(.06f*amount),Butter.Alpha(.93f*amount));
            d.Brush((left,406),(left+width*.17f,422),(left+width*.46f,424),(left+width*.49f,430),
                .3f,2,.2f,Paper.Alpha(.17f*amount),Paper.Alpha(.69f*amount));
            d.Line(left,423,left+width,423,1.6f,Gold.Alpha(.64f*amount));
        }

        void InkViaduct(Prop anchor,int n)
        {
            var line=s.RailCar;
            if(line==null)return;
            float wet=d.wet;
            d.wet=.55f;
            float start=line.x-anchor.x-TrackRunout;
            float length=line.dx+line.w+2*TrackRunout;
            float rail=line.y-anchor.y+(TreadRow-AisleRow)*CarHeight;
            d.At(start,rail);
            // The same painted steel and concrete continues into both
            // abutments. The rail head sits immediately under the wheel tread.
            int spans=(int)Ceiling(length/440);
            float pitch=length/spans;
            Ink steel=0x617c87,stone=0xabbfd0;
            for(int k=0;k<spans;k++) {
                float x=k*pitch;
                if(!Seen(anchor.x+start+x+pitch*.5f,pitch*.55f))continue;
                d.At(x,10);
                bool flip=(k&1)!=0;
                Bay(StationFooting,-.3f,pitch+.6f,181,.087f,265,stone,flip?1:0,flip?0:1);
                d.Pop();
                for(int j=0;j<15;j++) {
                    float u=x+(j+.5f)*pitch/15;
                    d.Gradient(u-4,4,8,4,steel.To(leaf,.25f*Hash(n+k*15+j)),night);
                }
                d.Gradient(x,0,pitch+.15f,4,steel,night);
                d.Line(x,.4f,x+pitch,.4f,1.5f,((Ink)0xd6e4dd).Alpha(.9f));
            }
            d.Pop();
            d.wet=wet;
        }
    }
}
