using static System.MathF;
using static Qris.Q;
namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int Wharf=Art.Id("InkPier"),StationFooting=Art.Id("InkStationBase"),
            Promenade=Art.Id("InkArcade"), Planter=Art.Id("InkPlanter"),
            PetalPlate=Art.Id("InkPetals"), StepPlate=Art.Id("InkSteps"),
            RedBrick=Art.Id("InkCoralCourt");

        void BrickArcade(Ledge g)
        {
            int count=(int)Max(1,Round(g.w/468));
            float pitch=g.w/count, clock=p.book.quiet?0:t;
            // Cut at the midline of each pier, not the bounding rectangle.
            // Only the outermost stones include the two ends of the coping.
            float scale=g.w/(count*815+144);
            for(int j=0;j<count;j++) {
                int seed=(int)g.x+j*97;
                float x=j==0?0:(72+j*815)*scale;
                float width=(815+(j==0?72:0)+(j==count-1?72:0))*scale;
                if(!Seen(g.X+x+width*.5f,width*.57f))continue;
                bool flip=(j&1)==1;
                float u=(j==0?0:72)/1774f,v=(j==count-1?959:887)/1774f;
                if(flip){float old=u;u=1-v;v=1-old;}
                float h=Clamp(scale,.4f,.56f);
                Ink tint=Ink.White.To(0xe5b8ac,.28f);
                d.Image(RedBrick,x,-174*h,width,825*h,u,0,v,825/887f,tint);
                // Six courses per strip preserve the bond all the way into the fog.
                for(int k=0;k<6;k++) {
                    float y=(651+186*k)*h;
                    if(g.Y+y>bottom+1)break;
                    d.WashImage(RedBrick,x,y,width,186*h+.25f,u,670/887f,v,856/887f,
                        tint.Alpha(1-Smooth(0,5,k)),tint.Alpha(1-Smooth(0,5,k+1)));
                }
                float cx=(72+(j+.5f)*815)*scale;
                float cord=169*h, a=Sin(clock*1.31f+seed)*.077f;
                d.Line(cx,cord,cx,cord+20,.9f,mid);
                d.At(cx,cord+20,1,a);
                Lamp(0,29,.67f,.86f,0,seed);
                d.Glow(0,29,75,Amber.Alpha(.29f));
                d.Pop();
            }
            d.Line(0,-.4f,g.w,-.4f,1.3f,night.Alpha(.51f));
            d.Line(0,1.2f,g.w,1.2f,1.48f,Cream.Alpha(.94f));
        }

        void GardenPillar(float x,float w,int seed)
        {
            bool reverse=Hash(seed)<.5f;
            Ink tone=s.id==1?(Ink)0xf6dfce:s.id==3?(Ink)0xd4d6bc:(Ink)0xffdbbe;
            // The flowerpot flares out near the top. Let its straight stem
            // continue into the mist without stretching the plants on the rim.
            float h=Clamp(w*1.25f,404,779);
            Bay(Planter,x-.3f,w+.6f,h,110/1402f,944,tone,reverse?1:0,reverse?0:1,.47f);
            d.Line(x,.2f,x+w,.2f,1.46f,night.Alpha(.6f));
            d.Line(x,1.8f,x+w,1.8f,1.1f,Cream.Alpha(.66f));
            // Hang a sparse live sprig beside each of the two painted vines.
            for(int j=0;j<2;j++) {
                float u=j==0?.26f:.78f;
                int k=seed+j*71;
                float length=Range(k+3,.085f,.17f)*h;
                Ivy(x+w*(reverse?1-u:u),4,length,leaf.To(mid,.5f).Alpha(.76f),k);
            }
        }

        // Both sheets are 1774 x 887. Register the upper edge of each
        // individual painting to y=0 rather than the centre of the row.
        void StepStone(float w,int seed)
        {
            bool blue=s.id==0||s.id==4;
            float lip=blue?115:381;
            float start=blue?75:336,end=blue?298:604;
            float sy=Clamp(w/1310,.139f,.20f);
            Ink tone=s.id==4?(Ink)0xacd5fc:Ink.White;
            bool flip=Hash(seed)>.5f;
            d.Image(StepPlate,0,(start-lip)*sy,w,(end-start)*sy,
                (flip?1712:60)/1774f,start/887,(flip?60:1712)/1774f,end/887,tone);
            d.Line(2,-.2f,w-2,-.2f,1.36f,night.Alpha(.64f));
            d.Line(2,1.4f,w-2,1.4f,1.52f,shine.To(Cream,.62f));
        }

        void LandingLeaf(Ledge g,int seed)
        {
            bool leafPad=g.kind==Land.Leaf, pale=!leafPad&&Hash(seed)>.63f;
            float lip=leafPad?393:pale?657:101;
            float a=leafPad?331:pale?594:18, b=leafPad?580:pale?883:318;
            bool flip=Hash(seed+12)<.5f;
            float time=p.book.quiet?0:t;
            float shake=g.drop>0?Sin(44*time)*Smooth(0,.32f,g.drop)*3:0;
            float sy=Clamp(g.w/1430,.14f,.228f);
            float lo=leafPad?188:92,hi=1687;
            float scale=g.w/(hi-lo);
            d.Image(PetalPlate,shake-(flip?1740-hi:lo-31)*scale,(a-lip)*sy,
                (1740-31)*scale,(b-a)*sy,(flip?1740:31)/1774f,a/887,
                (flip?31:1740)/1774f,b/887,Ink.White);
            Ink underside=leafPad?(Ink)0x26493e:(Ink)0x992d55;
            d.Line(0,.9f,g.w,.9f,1.7f,underside.Alpha(.78f));
            d.Line(0,-.9f,g.w,-.9f,1.4f,Butter.Alpha(.94f));
            float phase=Fract(time*.24f+Hash(seed));
            d.Glow(phase*g.w,0,41,9,Cream.Alpha(Bell(phase)*.65f));
            if(g.drop>=0) {
                for(int i=0;i<7;i++) {
                    float u=Sat((g.drop-.036f*i)*1.25f);
                    float x=g.w*Hash(seed+7*i)-12*u;
                    d.Oval(x,15+u*u*(51+i*8),4,1.66f,underside.Alpha(.64f*Bell(u)),7);
                }
            }
        }

        // Separate the repeatable lower part of a pier from its carved capital.
        // The lip stays at local Y=0, exactly the segment used by Ledge.Top.
        // Colour disappears gradually into spray or fog below the walkable edge.
        void Bay(int id,float a,float width,float height,float walk,float extension,
            Ink tone,float u=0,float v=1,float end=.84f)
        {
            float y=height*walk,drop=height*end;
            d.Image(id,a,-y,width,drop,u,0,v,end,tone);
            d.WashImage(id,a,drop-y,width,extension,u,end,v,1,tone,tone.Alpha(0));
        }

        void TimberDeck(Ledge g)
        {
            bool small=g.w<570;
            int count=(int)Max(1,Round(g.w/870));
            float span=g.w/count;
            for(int i=0;i<count;i++) {
                float x=span*i;
                if(!Seen(g.X+x+span*.5f,span*.52f))continue;
                bool other=(i+(int)g.x/10)%2!=0;
                float u=small?(other?.443f:0):0,v=small?(other?1:.563f):1;
                if(!small&&other){u=1;v=0;}
                float h=Clamp(span/(Abs(v-u)*3),261,351);
                Ink color=Ink.White.To(0x9fc8dc,Hash(i+11)*.41f);
                Bay(Wharf,x-.3f,span+.6f,h,.091f,330,color,u,v);
                int seed=(int)g.x+61*i;
                for(int cord=0;cord<4;cord++) {
                    float px=x+span*(.13f+.234f*cord);
                    int n=seed+cord*17;
                    float f=Fract(t*Range(n+3,.17f,.61f)+Hash(n+2));
                    float y=18+94*Sq(f);
                    d.Line(px,y,px,y-3-6*f,1.5f,Cream.Alpha(.73f*Bell(f)));
                    d.Dot(px,y,1.6f,Cream.Alpha(.78f*Bell(f)));
                    if(cord%2==0) {
                        float px2=px+35,dir=(cord==0?.23f:-.21f);
                        d.Brush((px,15),(px+dir*38,29),(px2-dir*23,23),(px2,15),
                            .68f,1.76f,.45f,mid.Alpha(.8f),night.Alpha(.62f),12);
                    }
                }
            }
            // Leave the bicycle, door, bench and foot of the crane clear.
            if(g.X<0) {
                PostRope(g.X,119,615,3,31);
                PostRope(g.X,832,1012,1,34);
            }else if(g.X<3000)PostRope(g.X,g.X+12,g.Right-13,2,(int)g.X);
            else if(g.X<3800) {
                PostRope(g.X,g.X+12,3506,3,31);PostRope(g.X,3814,g.Right-11,2,33);
            }else if(g.X<6600)PostRope(g.X,6547,6778,1,45);
        }
        void PostRope(float origin,float x0,float x1,int count,int seed)
        {
            float start=x0;
            for(int j=0;j<=count;j++) {
                float pos=Lerp(x0,x1,j/(float)count);
                // This is a traditional dock, a rope passes through short bollards.
                float prev=start;start=pos;
                float x=pos-origin;
                float h=Range(seed+j,38,55);
                if(!Seen(pos,212))continue;
                DrawBollard(x,h,prev-origin,Range(seed+j-1,38,55),j!=0);
            }
        }
        void DrawBollard(float x,float h,float prev,float previousH,bool join)
        {
            Ink shade=night.To(mid,.39f).Alpha(.86f),brass=mid.To(Gold,.53f);
            d.Taper((x,1),(x,-h),5,3.6f,shade,mid);
            d.Taper((x+1,0),(x+.96f,-h),1.31f,.61f,brass,Cream.Alpha(.82f));
            d.Oval(x,-h,4.42f,2.58f,shade);
            d.Line(x-.1f,-h-1,x+3,-h-1.4f,1.23f,brass);
            d.Line(x-4,-h+6,x+4,-h+6,2.52f,shade);
            if(!join)return;
            float length=x-prev;
            d.Brush((prev,-previousH+7),(prev+length*.31f,-previousH+28),
                (x-length*.31f,-h+28),(x,-h+7),1.34f,2.16f,1.23f,shade,mid.Alpha(.78f),23);
        }
        void StoneBays(Ledge g)
        {
            int number=(int)Max(1,Round(g.w/328));
            float pitch=g.w/number;
            Ink tone=s.id==0?(Ink)0xc4d9ee:s.id==6?(Ink)0x78628c:s.id==5?(Ink)0xffcfb4:s.id==1?(Ink)0xffdbcb:(Ink)0xaa93a3;
            for(int j=0;j<number;j+=2) {
                bool single=j==number-1;
                float x=pitch*j,w=pitch*(single?1:2);
                if(!Seen(g.X+x+w*.5f,w*.52f))continue;
                float u=0,v=single?.5f:1;
                if((j/2)%2==1){u=1;v=1-v;}
                Bay(Promenade,x-.5f,w+1,Clamp(pitch,237,366),.085f,635,tone,u,v,.717f);
                if(s.id==5||s.id==6) {
                    for(int i=0;i<(single?1:2);i++) {
                        int n=(int)g.X+13*(i+j);
                        float swing=Sin(t*.92f+n);
                        float a=x+pitch*(.5f+i);
                        Lamp(a,86,.52f,1,swing*.17f,n);
                        d.Line(a,26,a,58,.81f,mid);
                        d.Glow(a,86,102,Amber.Alpha(.42f+.064f*swing));
                    }
                }
            }
            // A line of reflected skylight sits on the actual lip of stone.
            d.Line(0,-.55f,g.w,-.55f,1.54f,Cream.Alpha(s.Dark?.63f:.86f));
            d.Line(0,1.7f,g.w,1.7f,.69f,night.Alpha(.48f));
        }

        void StationDeck(Ledge g)
        {
            int count=(int)Max(1,Round(g.w/638));
            float w=g.w/count;
            for(int j=0;j<count;j++) {
                float x=w*j;
                if(!Seen(g.X+x+w*.5f,w*.53f))continue;
                bool reverse=((int)g.x/10+j)%2!=0;
                Ink tint=s.id==4?(Ink)0xb7c8ec:(Ink)0xffedca;
                Bay(StationFooting,x-.55f,w+1.1f,293,.087f,511,tint,reverse?1:0,reverse?0:1);
                if(s.id!=4)continue;
                int seed=j*240+(int)g.x;
                for(int k=0;k<14;k++) {
                    int n=seed+93*k;
                    float pos=x+w*Hash(n+9),v=Fract(t*Range(n,.41f,1.71f)+Hash(n+1));
                    float y=61+v*v*232;
                    d.Line(pos,y,pos-.21f*v,y+14*v,1.32f,Cream.Alpha(Bell(v)*.53f));
                    if(k%3!=0)continue;
                    d.Oval(pos,1.4f,36*Hash(n+5),.87f,Butter.Alpha(.28f+.23f*Sin(t*1.48f+n)));
                }
            }
        }
    }
}
