using System;
using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        Passage p;
        Stage s;
        float left,right,bottom,top;
        Ink night,mid,leaf,shine;
        bool Seen(float x,float padding=150)=>x+padding>left&&x-padding<right;
        public void Scene(Passage state)
        {
            p=state;s=p.level;t=p.time;
            left=p.cameraLeft;right=left+1600/p.zoom; top=p.cameraTop;bottom=top+900/p.zoom;
            night=s.deep;mid=s.mid;leaf=s.leaf;shine=s.glint;
            d.colour=p.colour;d.vignette=s.Dark?.2f:.09f;d.waterInk=s.surface;
            d.water=s.id==8?2:(s.water-top)*p.zoom/900;
            if(d.water<.75f)d.water=.75f;
            if(s.water>1200)d.water=2;
            float drift=Sat((p.camX-530)/(s.limit-570));
            float m=p.book.quiet?0:1;
            // Keep the projected scales of the painting and the path related.
            // A small depth offset brings the near layers forward on the push-in.
            float lens=1+(p.zoom-1)*.83f;
            float w=2600*lens;
            float by=-67+Clamp((445-p.camY)*.105f,-61,62);
            float h=1040*lens;
            float bx=-(2600-1600)*drift;
            bx=Clamp(800+(bx-800)*lens,1600-w,0);
            by=Clamp(450+(by-450)*lens,900-h,0);
            d.Picture(Art.Estuary+s.id,bx,by,w,h);
            d.wet=.71f;
            if(s.id==2)WesternSky(bx,by,w,h);
            // The world opens up around the first note in each chapter.
            if(p.vibe>0) {
                var z=p.ToView(p.wx,p.wy);float a=1-p.vibe/2.8f;
                d.Glow(z.x,z.y,1850*Ease(a),shine.Alpha(.27f*Bell(a)));
            }
            if(s.id!=2||Sea>.01f) {
                if(s.id==2)d.Fade(Sea);
                Horizon(drift);
                if(s.id==2)d.Pop();
            }
            d.At(800,450,p.zoom);d.Push(-p.camX,-p.camY);
            FarLayers();
            if(s.id==8) UnderSea();
            foreach(var z in s.winds) if((z.need&p.flags)==z.need&&z.right>left&&z.x<right) AirStream(z);
            foreach(var z in s.rain) if(z.right>left&&z.x<right)Gusts(z);
            foreach(var piece in s.props)
                if((s.id!=4||piece.kind==Feature.Viaduct)&&Seen(piece.x,(piece.kind==Feature.Viaduct?2100:940)*piece.s))PropAt(piece);
            if(s.id==0){Marquee();TwoSeats();}
            foreach(var land in s.ledges) {
                int padding=land.kind==Land.Train?250:140;
                if(land.Right+padding>left&&land.X-padding<right)Ground(land);
            }
            if(s.id==4)foreach(var piece in s.props)
                if(piece.kind!=Feature.Viaduct&&Seen(piece.x,940*piece.s))PropAt(piece);
            if(s.id==0)HallBack();
            if(s.id>=1&&s.id!=2)foreach(var gate in s.gates)if(Seen(gate.x,256))Threads(gate);
            foreach(var a in s.marks)if(a.kind!=Sign.Theatre&&Seen(a.x,412))Marker(a);
            for(int i=0;i<2;i++)if(!p.book.HasPage(s.id*2+i)&&Seen(s.letters[i].x))
                Letter(s.letters[i],i);
            Companions();
            if(s.id==7&&p.flags>=3)PaperFlight();
            if(p.echo>0&&(s.id!=0||p.ending==0))Ripples();
            if(p.flight>0&&p.bearing!=null)Compass();
            if(s.id!=0||!Seated())Lead(p);
            if(s.id!=0||p.ending==0)Effects();
            Moments();
            if(s.id==1)RiverFront();
            if(s.id==3)LuoshanBreeze();
            if(s.id==5)FlowerFront();
            if(s.id==0)HallFront();
            if(s.id==4)Rain();
            if(s.id==8)WaterSkin();
            if((s.id==3||s.id==6)&&p.ending>0)Fireworks();
            d.Pop();d.Pop();
            if(s.id==2)SeaBreeze();
            else if(s.id!=0||p.x<=8090) {if(m>0&&s.id!=1&&s.id!=3&&s.id!=5)Nearby();Drifting();}
            d.wet=0;
        }
        void Horizon(float progress)
        {
            if(s.id==8) {
                for(int j=0;j<46;j++) {
                    float a=.4f+j*.017f;
                    float x=1090+Sin(.45f*t+a)*170;
                    float y=140+Cos(a*5+t*.34f)*130;
                    d.Brush((-20,100+j*2),(280,80+90*Sin(a*6+t*.53f)),(x,y),(1650,128+j*1.3f+41*Sin(a*8+t*.43f)),
                        1,43,0,((Ink)0x55fcd6).Alpha(.012f),((Ink)0x5de6e5).Alpha(.006f),46);
                }
            }
            if(s.Dark)for(int j=0;j<124;j++) {
                int n=j*193;float x=Wrap(Hash(n)*1880-160*progress,1700)-50,y=Hash(n+3)*460;
                float blink=.5f+.5f*Sin(t*1.35f+n);
                d.Dot(x,y,.4f+blink*1.1f,Porcelain.Alpha((s.id==4?.18f:.82f)*blink));
                if(j%11==0&&s.id!=4)Star(x,y,2+blink*3,Porcelain.Alpha(.79f));
            }
            if(s.id==0||s.id==2||s.id==3||s.id==7) {
                for(int j=0;j<7;j++) {
                    int a=j*9+178;
                    float x=Wrap(1580-progress*760-t*18+Range(a,-172,98),2250)-130;
                    float y=Range(a+1,140,234)+23*Sin(.25f*t+j*.47f);
                    Bird(x,y,.25f+Hash(a+2)*.25f,Sin(t*.78f+j)*2.5f+t*3,night.Alpha(.6f));
                }
            }
            if(s.id!=8&&s.id!=4) {
                float x=246+1060*progress;
                d.Glow(x,205,872,640,Porcelain.Alpha(.14f));
            }
        }
        void FarLayers()
        {
            if(s.id==7){MeadowGrove();return;}
            float cx=p.camX,cy=p.camY;
            if(s.id==1){RiverTerraces();return;}
            if(s.id==3){LuoshanStreet();return;}
            if(s.id==5){FlowerPort();return;}
            if(s.id==6){KyotoLane();return;}
            if(s.id==2){Shoreline();return;}
            if(s.id==0||s.id==4) {
                d.Push(cx*.68f,cy*.43f,.72f,.72f,0,s.id==4?.65f:.4f);
                float y=s.id==4?613:703;
                LongBridge(-2000,y,11000,mid,31);
                float tx=Wrap(t*235+1860,9800)-1860;
                d.At(tx,y,.45f);InkExpress(0,0,1140,false);d.Pop();
                d.Pop();
            }
            if(s.id==8) {
                for(int i=-3;i<30;i++) {
                    float x=i*269+cx*.45f,baseY=558+cy*.42f;
                    if(!Seen(x,420))continue;
                    int k=i*49+12;
                    d.Fade(.48f);
                    SnowPine(x,baseY+156,Range(k,.43f,1.11f),mid.To(Cream,.19f),k);
                    d.Pop();
                }
            }
            if(s.id!=8) {
                d.Gradient(left,540+p.camY*.36f,right-left,485,Porcelain.Alpha(0),
                    (s.Dark?night:Cream).Alpha(.54f));
            }
        }
        void Nearby()
        {
            if(s.id==7){MeadowNear();return;}
            // Separate close foliage passes low in the composition. Never mask jump targets.
            float scroll=p.camX*1.32f;
            if(s.id==8&&p.wet>.22f)return;
            for(int j=-1;j<36;j++) {
                float x=j*683+Range(j*13,-106,98)-scroll+800;
                if(x<-540||x>2150)continue;
                int n=j*64+57;
                Ink fg=night.To(Deep,.7f);
                float y=1040+Range(n,-35,225);
                if(s.id==1||s.id==3||s.id==5||s.id==7||s.id==8||j%3==0) {
                    float size=Range(n+1,.7f,1.66f);
                    d.At(x,y,size,0,.81f);
                    for(int z=0;z<6;z++) {
                        float k=z*1.3f;
                        float a=Cos(k)*160,b=-80-Sin(k)*50;
                        d.Wash(a,b,162,101,fg.Alpha(.91f),z+2);
                        if(z%2==0)Spray(a,b,0,-112,1.2f,fg,fg.To(leaf,.19f),n+z);
                    }
                    d.Pop();
                } else {
                    d.At(x,y-164,1,0,.9f);
                    d.Fill(-16,0,32,298,fg);d.Fill(-27,0,54,13,fg);
                    d.Curve((0,22),(120,112),(422,249),(830,-15),5.6f,fg);
                    d.Pop();
                }
            }
        }
        void Drifting()
        {
            if(p.book.quiet)return;
            int count=s.id==5||s.id==1||s.id==8?121:54;
            for(int j=0;j<count;j++) {
                int k=j*41+12;
                float z=Range(k,.42f,1.4f);
                float x=Wrap(Range(k+1,0,2020)-t*(s.id==4?118:20)*z-p.camX*z+Sin(t*.72f+k)*32,1860)-130;
                float y=Wrap(Range(k+2,0,1255)+t*z*(s.id==8?24:s.id==6?-24:29)-p.camY*z+Cos(t*.42f+k)*22,1090)-96;
                float size=Range(k+3,1,4)*z,phase=t*1.75f+k;
                Ink ink=j%4==0?shine:s.id==1||s.id==5?leaf:Porcelain;
                float a=.33f+Sin(t*1.23f+k)*.18f;
                if(s.id==4) a*=.32f;
                if((s.id==1||s.id==5||s.id==3||s.id==7)&&j%3!=0) {
                    d.At(x,y,size,phase*.63f,a+.19f);
                    d.Brush((-1,0),(-.72f,.55f),(0,-.07f),(1.62f,-.36f),
                        .12f,1.64f*Abs(Sin(phase))+.16f,.02f,ink.To(Cream,.24f),ink,6);
                    d.Pop();
                } else {
                    d.Dot(x,y,size*.58f,ink.Alpha(a+.14f),7);
                    if(j%7==0)d.Glow(x,y,size*5,ink.Alpha(a*.47f));
                }
            }
        }
        void Star(float x,float y,float r,Ink i)
        {
            d.Gem(x,y,r*.16f,r,i);d.Gem(x,y,r*.67f,r*.11f,i);d.Dot(x,y,r*.17f,i);
        }
        void Tree(float x,float y,float size,int seed,Ink color,bool rich)
        {
            d.At(x,y,size);
            int n=seed*13;
            Ink twig=color.To(night,rich?.77f:.32f);
            float bend=Range(n,-70,65),wind=3*Sin(t*.92f+seed);
            float span=rich?251:226;
            float h=Range(n+19,275,380);
            // Irregular, branching canopies made out of pigment pools and short nib marks.
            for(int pass=0;pass<2;pass++) {
                int count=rich?22:13;
                for(int j=0;j<count;j++) {
                    float u=Range(n+j*8,-1,1);
                    float cx=bend+span*u+wind;
                    float v=Range(n+j*8+1,-53,39);
                    float cy=-h+v+u*u*72;
                    float r=Range(n+j*8+2,51,145);
                    if(pass==0) {
                        d.Wash(cx,cy,r,r*Range(n+j*8+3,.48f,.9f),
                            color.To(mid,Hash(n+j*8+4)*.46f).Alpha(.81f),j+3);
                    }else {
                        float light=Sat((-v-12)/67+.24f);
                        d.Wash(cx,cy-7,r*.95f,r*.56f,color.To(Porcelain,light*.51f).Alpha(.64f),j);
                        if(rich)for(int i=0;i<13;i++) {
                            int k=(n+j*13+i)*7;
                            float a=Hash(k)*Turn,z=Range(k+1,.7f,1.19f);
                            float px=cx+r*z*Cos(a),py=cy+r*z*Sin(a)*.65f;
                            Ink l=color.To(Porcelain,Hash(k+3)*.46f);
                            d.Oval(px,py,Range(k+2,1,7),Range(k+5,.7f,4.1f),l.Alpha(.76f),7);
                        }
                    }
                }
                if(pass==1)break;
                d.Brush((0,4),(-39,-96),(bend+46,-195),(bend+wind,-h-15),rich?37:26,12,1,twig,twig,21);
                d.Brush((-7,3),(-28,-94),(bend+24,-183),(bend,-h+25),7,1.3f,.3f,mid,twig.Alpha(.6f),22);
                d.Brush((-2,-19),(-2,-1),(-19,-2),(-46,1),17,8,.4f,twig,twig);
                for(int j=0;j<15;j++) {
                    int k=n+19*j;
                    float m=Range(k+9,.36f,.82f);
                    V g=Bezier((0,2),(-39,-96),(bend+46,-195),(bend+wind,-h-15),m);
                    V tip=(Range(k+2,-span,span)+bend,-h+Range(k+3,-64,31));
                    V a=Mix(g,tip,.23f)+(V)(12,13),b=Mix(g,tip,.73f)+(V)(6,33);
                    d.Brush(g,a,b,tip,Range(k+1,4,11),3,.21f,twig,twig,13);
                    if(rich)for(int q=0;q<5;q++) {
                        int z=k+q*31;
                        V f=Bezier(g,a,b,tip,Range(z+3,.27f,.92f));
                        V e=f+(V)(Range(z+1,-68,65),Range(z,-77,-21));
                        d.Brush(f,Mix(f,e,.35f)+(V)(10,0),Mix(f,e,.62f),e,2.22f,1,.13f,twig,twig,7);
                    }
                }
            }
            d.Pop();
        }
        void Spray(float x,float y,float dx,float dy,float size,Ink stalk,Ink a,int seed)
        {
            V start=(x,y),end=(x+dx+Sin(t*1.25f+seed)*size*8,y+dy);
            V v=(end-start),w=v.Perp.Unit;
            d.Brush(start,start+v*.42f-w*7,end-v*.25f-w*8,end,1.85f*size,size,.16f,stalk,a,10);
            for(int j=0;j<10;j++){
                float u=.16f+.084f*j;
                V g=start+v*u-w*(6*Sin(PI*u));
                V f=g+v*.19f+w*((j%2==0?1:-1)*Range(j*43+seed,8,31)*size);
                d.Brush(g,g+(f-g)*.24f-w*3,f-v*.12f,f,1,size*Range(seed+j*3,6,17),.12f,stalk,a,6);
            }
        }
        void Pine(float x,float y,float size,Ink color,int seed)
        {
            d.At(x,y,size);
            float sway=Range(seed+71,-14,14)+Sin(t*.89f+seed)*2.5f;
            d.Taper((0,0),(sway,-397),16,1,color,mid);
            for(int j=0;j<36;j++) {
                int n=seed+117*j;
                float v=j/36f,dy=-395+321*v+Range(n+9,-6,6);
                float dx=(j%2==0?1:-1)*Range(n,.52f,1.14f)*(16+115*v);
                Ink ink=color.To(night,Hash(n+3)*.44f);
                V a=(sway*(-dy/397),dy),b=a+(V)(dx,Range(n+5,6,44)+v*11);
                d.Brush(a,Mix(a,b,.33f)+(V)(0,16),Mix(a,b,.76f)+(V)(0,8),b,13,27,.15f,ink,ink,9);
                d.Wash((a.x+b.x)*.5f,dy+22,Abs(dx)*.76f,19+v*13,ink,j);
                for(int i=0;i<5;i++) {
                    int k=n+13*i;
                    V tip=Mix(a,b,Range(k+7,.14f,1))+(V)(0,Range(k+8,4,14));
                    V end=tip+(V)(dx*Range(k,.09f,.24f),Range(k+6,-9,27));
                    d.Taper(tip,end,Range(k+3,4,16),.2f,ink,ink);
                    if(Hash(k+4)>.4f) {
                        float r=Range(k+2,3,11);
                        d.Wash(tip.x,tip.y-12,r*1.39f,r*.64f,Cream.Alpha(.47f),j+i);
                        d.Dot(tip.x-3,tip.y-12,r*.26f,Cream.Alpha(.74f));
                    }
                }
            }
            d.Wash(0,2,68,12,Cream.Alpha(.81f),3);
            d.Pop();
        }
    }
}
