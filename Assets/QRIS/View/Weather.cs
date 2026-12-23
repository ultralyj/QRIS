using static System.MathF;
using static Qris.Q;
namespace Qris
{
    public sealed partial class Painter
    {
        void AirStream(Zone z)
        {
            float x=(z.x+z.right)/2,w=(z.right-z.x)/2,h=z.baseY-z.ceiling;
            d.Glow(x,z.ceiling+h*.52f,w*1.1f,h*.93f,Cream.Alpha(.45f));
            for(int j=0;j<16;j++) {
                int n=j*11+907;
                float px=x+Range(n,-w*.77f,w*.77f);
                float v=Fract(t*Range(n+1,.28f,.61f)+Hash(n+2));
                float y=z.baseY-h*v;
                float k=Sin(t*2+j)*23;
                d.Brush((px,y+122),(px-38,y+41),(px+17+k,y+32),(px+k,y-88),
                    .15f,3.4f,.1f,Cream.Alpha(.52f*Bell(v)),Cream.Alpha(.92f*Bell(v)),15);
                if(j%3==0)Bird(px,y+.5f,.71f,Sin(t*6+j)*.55f-.54f,night.Alpha(.75f*Bell(v)));
            }
            for(int j=0;j<48;j++) {
                int n=78+j*113;
                float v=Fract(t*Range(n,.31f,.72f)+Hash(n+1));
                float px=x+Range(n+2,-w,w)+21*Cos(v*Turn+j);
                float y=z.baseY-h*v;
                d.Brush((px,y),(px-12,y-4),(px+7,y-14),(px+4*Sin(t+j),y-19),
                    .26f,4,.2f,shine.Alpha(Bell(v)),Porcelain.Alpha(Bell(v)),7);
            }
            for(int j=-1;j<2;j+=2) {
                float y=z.baseY-159;
                d.Brush((x+w*j*.6f,y+12),(x+w*j,y-191),(x+w*.38f*j,z.ceiling+190),(x+w*.92f*j,z.ceiling),0,2.6f,0,Cream,Cream,28);
            }
        }
        void Gusts(Zone z)
        {
            float w=z.right-z.x;
            for(int i=0;i<37;i++) {
                int k=130*i+6;
                float u=Fract(t*Range(k,1.11f,1.95f)+Hash(k+1));
                float x=z.right-w*u,y=Range(k+2,124,680)+aSin(k);
                d.Brush((x+108,y-39),(x+42,y-19),(x+36,y+9),(x-130,y+32),0,2.4f,.2f,
                    Cream.Alpha(.02f),Cream.Alpha(Bell(u)*.61f),7);
            }
            float aSin(int k) => 61*Sin(t*1.3f+k);
        }
        void Rain()
        {
            float m=Smooth(12100,10510,p.x);
            Ledge cabin=null;
            foreach(var g in s.ledges)if(g.Solid&&g.kind==Land.Train){cabin=g;break;}
            int n=(int)((p.book.quiet?247:842)*(.18f+.82f*m));
            float a=RainSlope(p),norm=Sqrt(1+a*a);
            float pair=ShelterJoin(p);
            var (open,width,drop)=ParasolSize(p.umbrella,pair);
            V crown=default;
            if(p.umbrella>.02f) {
                var pose=RainDrawing(p,out float side);
                crown=new V(p.x,p.y)+Reflected(RainGrip(p,pose,side,pair),side)+RainStaff(p,pair);
            }
            // Project a falling stroke onto the shaft and its perpendicular.
            // The two outermost ribs are the silhouette facing the rain.
            float UntilCanopy(float x,float y,float length)
            {
                if(p.umbrella<=.02f||y>p.y+1)return length;
                float dx=x-crown.x,dy=y-crown.y;
                float across=Abs(dx+dy*a)/norm;
                if(across>=width)return length;
                float along=(dy-a*dx)/norm;
                float edge=Rib(PI*.5f,across/width,width,drop,open).y;
                return Min(length,(edge-along)/norm);
            }
            for(int j=0;j<n;j++) {
                int k=j*19;
                float z=Range(k,.36f,1.1f);
                float u=Wrap(Hash(k+1)*1440+t*(1160+1040*z)+p.camY*.38f,1440);
                float x=left+Wrap(Hash(k+2)*2350-u*a-p.camX*z,2350)-165;
                float y=top+u-134;
                float l=UntilCanopy(x,y,(p.storm?71:48)*z);
                if(l<.8f)continue;
                if(cabin!=null&&x>=cabin.X&&x-a*l<=cabin.Right&&y+l>=cabin.Top(x)-188&&y<cabin.Top(x-a*l))continue;
                d.Line(x,y,x-a*l,y+l,1.42f*z,Cream.Alpha((.14f+.14f*z)*(.34f+.66f*m)));
            }
            for(int j=0;j<62;j++) {
                float u=Fract(t*Range(j*29,1.3f,2.41f)+j*.13f);
                float x=left+Wrap(j*67-p.camX,2110);
                float y=Min(774,s.water-5);
                foreach(var q in s.ledges)if(q.Solid&&q.Contains(x)){y=q.Top(x);break;}
                if(cabin!=null&&cabin.Contains(x)||UntilCanopy(x,y,1)<=0)continue;
                d.Ring(x,y+1,17*u,4*u,1.1f,Cream.Alpha(Bell(u)*.5f*m),14);
                d.Line(x,y,x-u*6,y-13*Bell(u),1.4f,Cream.Alpha(.44f*m));
            }
        }
        void UnderSea()
        {
            float y=s.water;
            float seaWidth=2440;
            float wet=d.wet;
            d.wet=wet*.28f;
            d.Gradient(left,y,right-left,1500,0x164258,0x071e37);
            // Keep the distant rock arches from the plate, with room in front
            // of them for the moving shoals and plants rooted in the seabed.
            float bankX=left-(seaWidth-(right-left))*Smooth(640,9000,p.camX);
            d.WashImage(Art.Soundings,bankX,y,seaWidth,1140,.09f,0,.934f,1,
                Ink.White.Alpha(.94f),((Ink)0xb4c5cc).Alpha(.84f));
            d.Gradient(left,y+1118,right-left,22,((Ink)0x162f40).Alpha(0),0x162f40);
            d.Gradient(left,y+1140,right-left,490,0x162f40,0x091d32);
            for(int j=0;j<9;j++) {
                float x=left+Wrap(j*271-p.camX*.12f+Sin(t*.3f+j)*25,2500);
                float dx=Range(892+3*j,-407,-242);
                Ink blue=0x9bebd5;
                d.Brush((x,y),(x+dx*.3f,y+263),(x+dx*.72f,y+561),(x+dx,y+864),
                    37+16*Sin(t*.4f+j),113,80,blue.Alpha(.036f+.015f*Sin(t*.61f+j)),blue.Alpha(0),12);
            }
            if(bottom>y+42) {
                ArcticSeabed();
                OpenWaterLife();
                for(int j=0;j<31;j++) {
                    int k=j*17+91;
                    float x=left+Wrap(j*139-p.camX*.45f,2120)-26;
                    float a=Fract(t*Range(k,.063f,.114f)+Hash(k+1)),v=1575-852*a;
                    d.Ring(x+11*Sin(t*.83f+j),v,Range(k+2,1.4f,5.1f),.77f,
                        Porcelain.Alpha(.31f*Bell(a)),12);
                }
                // The same line that traces the map at the end is already here underwater.
                V start=(1334,699);
                foreach(var m in s.marks)if(m.y>800) {
                    V end=(m.x,m.y-56);
                    Ink c=m.On(p.flags)?Butter:((Ink)0x9af0d0);
                    V a=Mix(start,end,.29f),b=Mix(start,end,.71f);
                    a+=(V)(0,95);b+=(V)(0,-64);
                    for(int j=0;j<78;j++) {
                        float u=Fract(j/78f+t*.037f);
                        V z=Bezier(start,a,b,end,u);
                        if(Seen(z.x))d.Dot(z.x,z.y,1.9f,c.Alpha(.17f+.45f*Sq(Sin(u*15+t))));
                    }
                    if(!m.On(p.flags)) {
                        d.Glow(end.x,998,270,639,c.Alpha(.35f));
                        d.Brush((end.x-30,686),(end.x+194,791),(end.x-139,end.y-126),end,2,1.7f,.4f,c,c.Alpha(.12f),29);
                        Star(end.x,657,16,Cream);
                    }
                    start=end;
                }
            }

            // Lay the surface behind the ice. The transparent bays in the
            // painted keels admit the ripples without a stripe through solid ice.
            d.Fill(left,y,right-left,.9f,Porcelain.Alpha(.53f));
            for(int j=0;j<58;j++) {
                int k=j*39;
                float x=left+Wrap(Range(k,0,2220)+Cos(.71f*t+j)*14-p.camX,2220)-60;
                float py=y+Range(k+2,.7f,39),w=Range(k+1,7,56);
                d.Brush((x-w,py),(x-.3f*w,py+1.7f),(x+.5f*w,py-1.5f),(x+w,py),
                    .05f,Range(k+3,1.1f,3.1f),.05f,Porcelain.Alpha(.12f),Cream.Alpha(.34f+.19f*Sin(t+j)),8);
            }
            d.wet=wet;
        }
        void WaterSkin()
        {
            if(p.swimming) {
                d.Glow(p.x,p.y-60,172,164,((Ink)0xd8fcfb).Alpha(.28f));
                for(int j=0;j<10;j++) {
                    float q=Fract(t*.91f+j*.117f);
                    d.Ring(p.x-33*p.face-121*Sin(q*1.33f)*p.vx/345+14*Sin(j+t*2),p.y-51-q*115,1+q*6,.93f,Cream.Alpha(Bell(q)*.68f),10);
                }
            }
        }
        void Fireworks()
        {
            for(int j=0;j<5;j++) {
                float z=p.ending-.43f-.57f*j;if(z<0||z>2.6f)continue;
                float x=p.x+Range(j*127,-582,619),y=p.y-Range(2+j*81,283,511);
                float u=Sat(z/2.6f),r=Range(j*9,74,218)*(1-Pow(1-u,4));
                Ink i=(j%2==0?Butter:((Ink)0xff9079)).To(Cream,.35f);
                d.Glow(x,y,257,i.Alpha(.61f*(1-u)));
                for(int k=0;k<46;k++) {
                    float a=k*Turn/46;
                    V pt=Polar(a,r*Range(k*5+j,.69f,1.2f))+(V)(x,y+Sq(u)*78);
                    d.Line(pt,pt-Polar(a,14*(1-u)),1.8f,i.Alpha(1-u));
                    Star(pt.x,pt.y,3*(1-u),Cream.Alpha(1-u));
                }
            }
        }
    }
}
