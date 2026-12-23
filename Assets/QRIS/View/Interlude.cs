using static System.MathF;
using static Qris.Q;
namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int[] Stops={Art.Theatre,Art.Balcony,Art.Offshore,Art.Dinner,Art.Umbrella,
            Art.Zanhua,Art.Tomorrow,Art.Meadow,Art.Aurora,Art.Table};
        // These are hand placed on the quiet area of each individual painting.
        static readonly V[] Inscription={
            (800,749),(762,178),(800,749),(800,746),(800,757),
            (800,746),(396,391),(422,471),(420,513),(800,749)
        };
        void Vignette(Game g,bool cleanFrame)
        {
            bool gallery=g.screen==Page.Gallery;
            int n=g.screen==Page.Table?9:g.chapter;
            float u=g.since;
            if(n==2)Causeway(g.book.quiet?0:u);
            else {
                float size=1+.038f*((g.book.quiet||gallery)?0:Smooth(-1,11,u));
                d.Picture(Stops[n],800*(1-size),450*(1-size),1600*size,900*size);
                if(!g.book.quiet) {
                    if(n==4||n==5)InterludeRain(n);
                    else if(n==1||n==7)Flight(n,u);
                    else if(n==8)PolarLights();
                    else PaperDust(.59f,true);
                }
                if(n==6) {
                    float gleam=Bump(1,1.85f,2.05f,3.5f,u);
                    d.Glow(800+363*size,450+106*size,54,Butter.Alpha(gleam*.75f));
                    Star(800+363*size,450+106*size,18*gleam,Paper);
                }
            }
            d.vignette=.19f;
            if(cleanFrame||gallery&&g.clean)return;
            float close=gallery?1:Smooth(n==9?10:9.21f,n==9?9.1f:8.25f,u);
            string a=n==9?"等我八十岁，我还想这么跟他坐着。":Story.EndA[n];
            string b=n==9?"碗往旁边挪一挪，给地图腾个地方。":Story.EndB[n];
            float first=Smooth(.37f,1.96f,u)*close,second=Smooth(gallery?.76f:3,gallery?2.4f:4.61f,u)*close;
            V pos=Inscription[n];
            bool dark=n!=1&&n!=6&&n!=7;
            Ink tone=dark?Paper:((Ink)0x3a2b39);
            if(pos.y>710) {
                // The causeway is reflected above the text, never the other way round.
                d.water=2;
                d.Gradient(0,596,1600,140,Deep.Alpha(0),Deep.Alpha(.68f));
                d.Gradient(0,736,1600,166,Deep.Alpha(.68f),Deep.Alpha(.88f));
            } else {
                d.Glow(pos.x,pos.y+29,723,239,(dark?Deep:Paper).Alpha(.63f));
                if(n==6)d.Glow(pos.x,pos.y+21,516,215,Paper.Alpha(.7f));
            }
            d.Text(a,pos.x,pos.y+(1-first)*9,26,tone.Alpha(first),2.5f);
            d.Text(b,pos.x,pos.y+62+(1-second)*9,26,tone.Alpha(second),2.5f);
            if(gallery) {
                if(pos.y<=710)d.Gradient(0,736,1600,166,Deep.Alpha(0),Deep.Alpha(.79f));
                d.At(0,32);BackMark(g,true);d.Pop();
                d.Text(g.pad?"左右翻页    A 隐藏字句    R3 留影":"左右翻页    空格隐藏字句    Q 留影",1538,851,17,Paper,2,1);
            }else {
                d.Fade(Smooth(4,6,u)*.7f);
                d.Line(1496,831,1527,831,1.2f,Paper);d.Line(1527,831,1519,826,1.2f,Paper);
                d.Arc(1510,831,28,28,-PI*.5f,-PI*.5f+Turn*Sat(u/(n==9?9.3f:8.6f)),1.1f,Paper);
                d.Pop();
            }
        }
        void PolarLights()
        {
            for(int j=0;j<46;j++) {
                int k=j*74;
                float x=Range(k,0,1600),y=Range(k+17,0,468);
                float f=.5f+.5f*Sin(t*1.58f+j);
                Star(x,y,1.1f+3.6f*f,Cream.Alpha(.7f*f));
            }
            for(int j=0;j<71;j++) {
                int k=371*j;
                float v=Fract(t*.071f+Hash(k));
                d.Dot(Wrap(1700*Hash(k+3)+65*t,1700)-50,v*940,Range(k+8,.87f,3.3f),Cream.Alpha(.48f*Bell(v)));
            }
            for(int j=0;j<4;j++) {
                float x=j*451+73+116*Sin(.4f*t+j);
                d.Glow(x,180+123*Sin(.41f*t+j),232,476,((Ink)0x5cecb9).Alpha(.22f));
            }
        }
        void Flight(int n,float u)
        {
            for(int j=0;j<34;j++) {
                int seed=177*j;
                float v=Fract(u*Range(seed,.055f,.116f)+Hash(seed+1));
                float x=Wrap(Hash(seed+2)*2060-v*1190+32*Sin(6*v+j),1880)-120;
                float y=n==1?v*840+23*Sin(v*17+j):880-632*v+140*Sin(v*5.11f+j);
                float r=Range(seed+3,2,8);
                d.At(x,y,1,j+v*16,.76f*Bell(v));
                d.Oval(0,0,r,Max(.4f,Abs(Sin(19*v+j)))*r*.44f,n==1?(j%2==0?Cream:((Ink)0xd55967)):Cream,9);
                d.Pop();
            }
        }
        void InterludeRain(int n)
        {
            for(int j=0;j<(n==4?365:117);j++) {
                int k=j*33;
                float length=Range(k,14,62);
                float u=Wrap(t*(791+1034*Hash(k+1))+Hash(k+2)*1090,1090);
                float x=Wrap(1810*Hash(k+3)-u*(n==4?.46f:.087f),1800)-60;
                if(n==5&&x>420)continue;
                d.Taper((x,u-52),(x-length*(n==4?.46f:.087f),u-52+length),
                    1.9f,.26f,Cream.Alpha(.33f),Cream.Alpha(.14f));
            }
        }

        static readonly int Eastbound=Art.Id("InkEastbound");

        // One continuous side view of the same sea, bearings and bridge spans
        // as the walk. The camera tracks the car, leaving it room to overtake.
        void Causeway(float seconds)
        {
            float prior=t;t=seconds;
            night=0x452739;mid=0x8b3942;shine=0xffd085;
            const float road=593,bay=820,height=395;
            float drift=seconds*206;
            float car=264+1030*Smooth(-1.3f,10.25f,seconds);
            float skyX=-526-74*Smooth(-1.3f,10.25f,seconds);
            const float skyY=-92,skyW=2650,skyH=1000;
            d.Picture(Art.Offshore,skyX,skyY,skyW,skyH);
            float sun=skyX+skyW*.634f;
            for(int row=0;row<2;row++) {
                int count=row==0?14:5;
                float pitch=row==0?171:628;
                for(int j=0;j<count;j++) {
                    int k=1049+67*j+row*31;
                    float x=Wrap((j+Range(k,.13f,.8f))*pitch-drift*(row==0?.049f:.238f),count*pitch)-pitch*.57f;
                    if(x< -252||x>1852)continue;
                    float scale=row==0?Range(k+1,.106f,.223f):Range(k+1,.49f,.733f);
                    float foot=skyY+skyH*(row==0?Range(k+2,.752f,.775f):Range(k+2,.827f,.877f));
                    d.Fade(row==0?.58f:.88f);
                    TurbineAtWater(x,foot,scale,seconds*Range(k+3,.42f,.58f)+j*2.18f,
                        mid.To(0xffb779,row==0?.46f:.22f),false);
                    d.Pop();
                }
            }
            for(int j=0;j<72;j++) {
                int k=71*j;
                float x=sun+Range(k,-372,372),y=skyY+skyH*Range(k+1,.757f,.996f);
                float glint=.19f+.14f*Sin(k+seconds*2);
                d.Line(x,y,x+Range(k+2,5,58),y,1.46f,Butter.Alpha(glint));
            }
            for(float x=-Wrap(drift+98,bay);x<1601;x+=bay)
                d.Picture(BridgeBay,x-.57f,road-height*43/313,bay+1.14f,height);
            d.Glow(sun,road-12,237,62,Butter.Alpha(.42f));
            d.Wash(car,road+2,138,7,night.Alpha(.66f),4);
            d.Wash(car,road+1,93,3,night.Alpha(.73f),7);

            // The two tyres touch row 874. Clockwise rotation is determined by
            // distance on the road, including the part travelled by the camera.
            const float scaleCar=266f/1774;
            float phase=Wrap((car+drift)/(160*scaleCar),Turn);
            d.At(car,road+1,scaleCar);
            d.Push(-887,-874);
            d.Picture(Eastbound,0,0,1774,887);
            d.Wheel(Eastbound,(287,714),111,phase,1774,887);
            d.Wheel(Eastbound,(1458,713),111,phase,1774,887);
            d.Glow(1684,479,139,72,Butter.Alpha(.73f));
            d.Glow(1686,478,36,23,Cream.Alpha(.76f));
            d.Glow(97,398,73,45,Vermilion.Alpha(.64f));
            d.Pop();d.Pop();
            t=prior;
        }
    }
}
