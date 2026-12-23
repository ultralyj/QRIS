using static System.MathF;
using static Qris.Q;
namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int TempleSky=Art.Id("Longhua"),TempleEntrance=Art.Id("InkShanmen"),
            BridgeBay=Art.Id("InkCauseway"),WishArt=Art.Id("InkWish");
        const float CourtLeft=-355, CourtWidth=2120, WallFoot=639, WallCoping=507, WallEnd=1560;
        const float BridgeStart=1740;
        float Sea=>Smooth(1180,2460,p.camX);

        // These rows are painted into Sundown. Their feet, reflections and
        // rotors share the translation and magnification of the actual sheet.
        void WesternSky(float bx,float by,float w,float h)
        {
            // The water post-process spans the screen. Let it enter below the
            // picture only after the paved bank has passed the near edge.
            float nearWater=(by+h*.908f+5)/900;
            d.water=Lerp(Max(1.07f,d.water),Max(nearWater,d.water),Smooth(2030,2700,left));
            if(right<1120)return;
            float seaLine=by+h*.742f;
            for(int row=0;row<2;row++) {
                int count=row==0?17:7;
                for(int j=0;j<count;j++) {
                    int seed=113*j+17*row;
                    float u=(j+Range(seed,.21f,.78f))/count;
                    float x=bx+w*u;
                    if(x< -180||x>1780)continue;
                    float shore=Smooth(1470,1970,left+x/p.zoom);
                    if(shore<=0)continue;
                    float depth=row==0?Range(seed+3,.747f,.758f):Range(seed+3,.781f,.818f);
                    float size=(row==0?Range(seed+5,.070f,.114f):Range(seed+5,.21f,.36f))*h/1040;
                    float foot=by+h*depth;
                    d.Fade(shore*(row==0?.44f:.67f));
                    TurbineAtWater(x,foot,size,t*Range(seed+7,.31f,.49f)+j*2.23f,
                        mid.To(0xf3bb87,row==0?.54f:.36f),false);
                    d.Pop();
                }
            }
            float sun=bx+.634f*w;
            for(int j=0;j<139;j++) {
                int n=j*33;
                float q=Fract(Hash(n)+t*(j%2==0?.038f:.024f));
                float x=sun+Range(n+2,-1,1)*(147+q*200)+22*Sin(t*1.3f+j);
                float strength=Smooth(1480,1960,left+x/p.zoom);
                if(strength<=0)continue;
                float y=seaLine+8+(923-seaLine)*q;
                float len=Range(n+7,8,81)*(1+q);
                d.Taper((x,y),(x+len,y),.3f,1+q*1.35f,Butter.Alpha(0),
                    Porcelain.Alpha((.44f+.43f*Sin(t*2.25f+j))*Bell(q)*strength));
            }
            if(left<2170) {
                // The two skies meet through a quiet piece of the original
                // ochre wash. The red sun clears the skyline beyond the wall.
                for(float wx=left;wx<Min(right,2170);) {
                    float end=wx<1530?1530:Min(wx+64,2170);
                    float a=1-Smooth(1530,2170,wx),b=1-Smooth(1530,2170,end);
                    float x=(wx-left)*p.zoom,width=(end-wx)*p.zoom;
                    float u=.43f+.13f*Sat((wx-980)/1200),v=.43f+.13f*Sat((end-980)/1200);
                    d.WashImage(TempleSky,x,0,width,seaLine-54,u,.20f,v,.43f,Ink.White,Ink.White,a,b);
                    d.WashImage(TempleSky,x,seaLine-54,width,91,u,.43f,v,.47f,
                        Ink.White,Ink.White.Alpha(0),a,b);
                    wx=end;
                }
            }
            // Near piles pass the traveller at their fixed crossing points.
            // In elevation each foot follows its band of foreground water.
            for(int j=0;j<2;j++) {
                var m=s.marks[j+1];
                float wx=m.x-137;
                if(!Seen(wx,490))continue;
                float x=p.ToView(wx,0).x,size=(j==0?.98f:1.12f)*p.zoom;
                float y=by+h*(j==0?.892f:.908f);
                TurbineAtWater(x,y,size,t*.48f+.26f+j*1.6f+Sq(m.lit)*.57f,0x854051,true);
                if(m.lit>.003f&&m.lit<.999f) {
                    float u=1-Pow(1-m.lit,.25f);
                    float hub=y-510*size;
                    d.Ring(x,hub,(35+319*u)*size,1.82f*p.zoom,Cream.Alpha(.88f*Bell(u)),111);
                    d.Glow(x,hub,249*p.zoom,Butter.Alpha(.74f*Bell(u)));
                }
            }
        }

        // The painting is split on the straight coping. The tower lies
        // behind that wall. The gate, steps and pavement share the road plane.
        void TempleBank()
        {
            const float roofV=.703f, footV=.845f, skyHeight=915;
            float skyX=CourtLeft+(p.camX-620)*.27f;
            // Finish the sky crop in the empty wash before the inland painted sun.
            float skyEdge=skyX+CourtWidth*.697f;
            float skyTop=WallCoping-roofV*skyHeight;
            if(left<skyEdge) {
                // A local wash opens the clear eastern sky. At the back of the
                // court it thins first at the tree line, above the last pier.
                float fadeStart=skyEdge-350;
                for(float x=left;x<Min(skyEdge,right);) {
                    float end=Min(right,x<fadeStart?fadeStart:Min(skyEdge,x+40));
                    if(x<skyX)end=Min(end,skyX);
                    float u=Abs(x-skyX)/CourtWidth,v=Abs(end-skyX)/CourtWidth;
                    float a=1-Smooth(fadeStart,skyEdge,x),b=1-Smooth(fadeStart,skyEdge,end);
                    float crown=1-Smooth(1190,WallEnd,(x+end)*.5f);
                    float skyBreak=WallCoping-156;
                    if(top<skyTop)d.WashImage(TempleSky,x,top,end-x,skyTop-top,u,Sat((skyTop-top)/skyHeight),v,0,Ink.White,Ink.White,a,b);
                    d.WashImage(TempleSky,x,skyTop,end-x,skyBreak-skyTop,u,0,v,roofV-156/skyHeight,Ink.White,Ink.White,a,b);
                    d.WashImage(TempleSky,x,skyBreak,end-x,156,u,roofV-156/skyHeight,v,roofV,Ink.White,Ink.White.Alpha(crown),a,b);
                    x=end;
                }
            }
            if(left<WallEnd+16) {
                float x=Min(left,CourtLeft);
                if(x<CourtLeft)d.Image(TempleSky,x,WallCoping,CourtLeft-x,WallFoot-WallCoping,
                    Sat((CourtLeft-x)/CourtWidth),roofV,0,footV,Ink.White);
                d.Image(TempleSky,CourtLeft,WallCoping,WallEnd-CourtLeft,WallFoot-WallCoping,
                    0,roofV,(WallEnd-CourtLeft)/CourtWidth,footV,Ink.White);
                // The plaster return and its short eave close the courtyard.
                d.Image(TempleSky,WallEnd-28,WallCoping-5,31,WallFoot-WallCoping+5,.88f,.699f,.898f,footV,Ink.White);
                d.Quad((WallEnd+3,WallCoping+8),(WallEnd+16,WallCoping+13),(WallEnd+16,WallFoot-3),
                    (WallEnd+3,WallFoot),((Ink)0xa37450).Alpha(.98f));
            }

            if(left<WallEnd)Paving(left,WallEnd,WallFoot);
        }

        void PavedBank()
        {
            // The stone shore runs diagonally into the distance. Crop the paving
            // to that edge, so water and bridge emerge around a solid abutment.
            float first=Max(WallEnd,Floor(left/12)*12);
            for(float x=first;x<right&&BankHeight(x)<bottom+12;x+=12) {
                float y=BankHeight(x+6);
                Paving(x,x+12,y);
                float y0=BankHeight(x),y1=BankHeight(x+12);
                d.Quad((x,y0-8),(x+12,y1-8),(x+12,y1+1),(x,y0+1),0x9b8066);
                d.Line(x,y0-8,x+12,y1-8,2.1f,0xf6d8a5);
            }
        }

        static float BankHeight(float x)
        {
            float dx=Max(0,x-WallEnd);
            return WallFoot+.094f*dx+.00044f*dx*dx;
        }

        void Paving(float x,float end,float y)
        {
            if(end<=x||bottom<=y)return;
            // Larger courses appear toward the viewer. Always map the same
            // stone to the same place when a lower row enters the camera.
            float u=Sat((x+470)/3100),v=Sat((end+470)/3100);
            const float depth=96;
            float VAt(float py)=>1-.155f*Exp(-(py-WallFoot)/170);
            for(float row=WallFoot+depth*Floor((y-WallFoot)/depth);row<bottom;row+=depth) {
                float start=Max(y,row),endY=Min(bottom,row+depth);
                float a=VAt(row),b=VAt(row+depth);
                d.Image(TempleSky,x,start,end-x,endY-start,u,Lerp(a,b,(start-row)/depth),
                    v,Lerp(a,b,(endY-row)/depth),Ink.White);
            }
        }

        void GateSteps(float x,float y)
        {
            d.At(x,y);
            Ink shade=0x68564e,light=0xfff0d6;
            // Continue the courtyard through all three openings. The painted
            // floor ends about 42 source pixels above the gateposts' feet.
            d.WashImage(TempleSky,-502,-27,1004,31,.105f,.856f,.82f,.877f,0xeef4ff,0xfffafa);
            d.Wash(0,-14,102,19,light.Alpha(.48f),5);
            d.Glow(2,-21,65,7,shade.Alpha(.58f));
            for(int side=-1;side<=1;side+=2) {
                d.Glow(side*195,-22,123,8,shade.Alpha(.25f));
                d.Glow(side*109,-1,86,9,shade.Alpha(.56f));
                d.Glow(side*276,-1,81,9,shade.Alpha(.49f));
                d.Glow(side*385,-1,217,10,shade.Alpha(.42f));
                d.Glow(side*387,16,270,9,shade.Alpha(.44f));
            }

            // One stone plinth supports the gate. Only the open bays step
            // forward. The slab faces come from a leaf-free part of the paving.
            d.WashImage(TempleSky,-502,4,1004,12,.274f,.959f,.688f,.974f,0xecf3fc,0xcbd4e0);
            d.Glow(0,21,557,4,shade.Alpha(.45f));
            // Carry the same stone texture to both splayed corners.
            d.WashImage(TempleSky,-276,10,552,6,.41f,.866f,.774f,.878f,0xe7ecfa,Ink.White);
            for(int side=-1;side<=1;side+=2) {
                int corner=d.nVert-(side==1?2:1);
                var v=d.vertices[corner];
                d.vertices[corner]=new Vertex(d.Project((side*279,16)),v.uv,v.tint);
            }
            for(int side=-1;side<=1;side+=2) {
                d.Wash(side*127,13,174,5,light.Alpha(.28f),9+side);
                d.Glow(side*205,21,185,4,shade.Alpha(.35f));
            }
            d.WashImage(TempleSky,-279,16,558,6,.676f,.968f,.432f,.978f,0xf3f5ff,0xbfc8d6);
            for(int i=0;i<2;i++) {
                float y0=4+12*i,edge=i==0?502:279;
                for(float a=-edge;a<edge-16;) {
                    int n=(int)a;
                    float b=Min(edge,a+Range(n,67,139));
                    d.Brush((a,y0),(a+17,y0-.65f),(b-16,y0+.58f),(b,y0),.1f,4,.2f,
                        light.Alpha(Range(n+1,.41f,.68f)),light.Alpha(.21f),6);
                    a=b+Range(n+2,-6,19);
                }
            }
            d.Pop();
        }

        void Shoreline()
        {
            if(left<2030)TempleBank();
            if(Seen(817,680)) {
                float x=817,y=645,w=1036,h=w*818/1923f;
                d.Glow(x,y+10,617,53,night.Alpha(.38f));
                GateSteps(x,y);
                d.Picture(TempleEntrance,x-w*.5f,y-h*.94f,w,h);
                // Incense uncoils through the open door, behind the travellers.
                float a=p.book.quiet?.24f:1;
                for(int j=0;j<7;j++) {
                    float v=Fract(j*.16f+t*.169f*a);
                    float y0=y-61-99*v,x0=x+6*Sin(3*v+t+j*.16f)-31*v;
                    d.Brush((x0,y0),(x0+28*Cos(t*.91f+v*1.3f),y0-24),
                        (x0-28-18*Cos(t*.87f+v),y0-70),(x0-40-30*Sin(t*.79f),y0-98),
                        .33f,14,3,Porcelain.Alpha(.42f*Bell(v)),Cream.Alpha(0));
                }
                for(int j=-1;j<=1;j+=2) {
                    float px=x+j*64;
                    d.Glow(px,y-94,43+2*Sin(t*1.74f+j),Amber.Alpha(.47f));
                    d.At(px,y-89,1,.13f*j*Sin(t*1.8f)*a);
                    d.Line(0,0,0,12,1.22f,Vermilion);d.Dot(0,4,1.82f,Gold);
                    d.Pop();
                }
            }
            if(left<WallEnd+250) {
                for(int j=0;j<90;j++) {
                    int n=j*47;
                    float px=j*22-367;
                    if(!Seen(px,36))continue;
                    float life=Fract(t*Range(n+4,.057f,.165f)+Hash(n+5));
                    float py=678-Range(n+3,5,124);
                    if(j%3==0) {
                        py+=Range(n,7,159);
                        d.Oval(px,py,6,1.34f,mid.Alpha(.26f));
                        Ginkgo(px,py-1,Range(n+1,2.4f,7),.12f,.55f,n);
                    }else if(!p.book.quiet) {
                        float u=life*Turn;
                        px+=78*Sin(u+Hash(n)*10)+life*238;
                        d.Fade(Bump(0,.13f,.91f,1,life));
                        Ginkgo(px,py-950*(1-life),Range(n+1,2,8),
                            u*1.65f+Hash(n)*9,.24f+.75f*Abs(Sin(u*3.29f+n)),n);
                        d.Pop();
                    }
                }
            }
            for(int j=0;j<2;j++) {
                // Twin fan stays, with their bases directly over the concrete piers.
                float x=4750+j*1520;
                if(!Seen(x,840))continue;
                d.At(x,670);
                for(int dir=-1;dir<=1;dir+=2) {
                    for(int i=0;i<17;i++) {
                        float dx=dir*(146+36*i),y0=-332-i*13;
                        d.Line(0,y0,dx,-9,2.5f,mid.Alpha(.71f));
                        d.Line(.41f,y0-1,dx+.5f,-10,1.11f,Cream.Alpha(.94f));
                        d.Line(dx,-3,dx-dir*6,-14,4,mid);
                    }
                }
                Ink light=0xffcd98,dark=0x643449;
                d.Taper((0,17),(0,-584),66,29,dark,mid);
                d.Taper((14,15),(7,-583),31,13,0xc87b71,light);
                d.Taper((31,15),(14,-583),4,2,0xe59970,Cream);
                d.Brush((-29,-4),(-7,-224),(-18,-259),(-14,-581),2,3,.54f,0x673347,0xe39e75);
                for(int k=0;k<76;k++) {
                    float q=Hash(k*13),dx=(Hash(k*5+1)-.5f)*(57-28*q);
                    d.Line(dx,-535*q,dx*.964f,-535*q-26,.3f+Hash(k+15)*2.7f,(k%2==0?light:dark).Alpha(.17f));
                }
                d.Line(-14,-583,14,-583,2.34f,Cream);
                d.Dot(0,-588,4,Vermilion);
                d.Glow(0,-588,37,Butter.Alpha(.45f+.36f*Cos(t*3.1f)));
                d.Pop();
            }
        }

        void Ginkgo(float x,float y,float r,float angle,float sy,int n)
        {
            d.Push(x,y,r,r*sy,angle);
            Ink a=((Ink)0xed8721).To(0xe9ab27,Hash(n+5)),b=((Ink)0xffbf2f).To(0xffe577,Hash(n));
            for(int j=-1;j<=1;j+=2) {
                d.Silk((0,.41f),(.23f*j,-.44f),(1.3f*j,-.31f),(1.14f*j,-.64f),
                    (0,.41f),(.06f*j,-.63f),(-.19f*j,-1.74f),(1.14f*j,-.64f),a,b,7);
                d.Taper((0,.32f),(.58f*j,-.78f),.05f,.016f,a,Cream);
            }
            d.Line(0,.36f,-.17f,1.13f,.095f,a);
            d.Pop();
        }

        void SeaCrossing(float y)
        {
            // Let the beginning of the span extend into the bank. The nearer
            // coping and paving cover it up to the exact landing at x=1740.
            const float startOfSpan=BridgeStart-86;
            const int bay=760,zero=4750-bay/2;
            for(int j=(int)Floor((Max(left,startOfSpan)-zero)/bay);j<=(int)Floor((right-zero)/bay);j++) {
                float x=zero+j*bay,sourceX=x-.58f,start=Max(startOfSpan,sourceX),end=x+bay+.58f;
                d.Image(BridgeBay,start,y-43,end-start,313,(start-sourceX)/(bay+1.16f),0,1,1,Ink.White);
                d.Line(start,y-.37f,x+bay,y-.37f,2.27f,Butter.Alpha(.87f));
                d.Line(start,y+2,x+bay,y+2,1.45f,night.Alpha(.59f));
                for(int k=0;k<5;k++) {
                    float px=x+k*bay/5f;
                    if(px<startOfSpan)continue;
                    float flicker=.58f+.32f*Cos(.77f*t+k+j*4);
                    d.Glow(px,y-10,49,Butter.Alpha(.49f*flicker));
                    d.Oval(px,y-10,3.55f,1.43f,Porcelain.Alpha(flicker));
                }
            }
            PavedBank();
        }

        void SeaBreeze()
        {
            if(p.book.quiet)return;
            float open=Sea;
            if(open<1) {
                d.Fade(1-open);
                for(int j=0;j<26;j++) {
                    int n=37*j;
                    float phase=t*Range(n+3,.7f,1.47f);
                    float x=Wrap(j*193-p.camX*1.32f+242*Sin(t*.42f+n)+63*t,2100)-240;
                    float y=Wrap(Hash(n)*1800+t*Range(n+4,52,138),1510)-136;
                    d.Fade((.68f+.21f*Sin(t*.94f+n))*Smooth(0,115,Abs(x-674)+.74f*Abs(y-670)));
                    Ginkgo(x,y,Range(n+1,5,17),phase,.21f+.74f*Abs(Cos(phase*1.91f)),n);
                    d.Pop();
                }
                d.Pop();
            }
            if(open>.001f) {
                d.Fade(open);
                for(int j=0;j<88;j++) {
                    int n=j*7+157;
                    float phase=t*Range(n,.19f,.72f);
                    float x=Wrap(1980*Hash(n+17)-p.camX*Range(n+3,.38f,1.24f)+phase*81,1801)-63;
                    float y=97+Hash(n+1)*806+Sin(phase*3.94f+j)*38;
                    float v=Sq(Sin(phase*5.25f+j));
                    d.Dot(x,y,1.13f+v*2.1f,Butter.Alpha(.77f*v));
                    if(j%5==0)d.Glow(x,y,39,Porcelain.Alpha(.51f*v));
                }
                d.Pop();
            }
        }

        void WishFrame(bool lian,float progress) {
            int slot=Frame(progress,4)+(lian?0:4);
            float scale=lian?.253f:.269f;
            PaintCel(new Cel(WishArt,slot,lian?205:206,lian?454:457,scale),Ink.White);
        }
        bool Wishing(Passage a,float opacity)
        {
            float seconds=a.wishTime;
            if(seconds<.156f||seconds>1.11f||a.floor==null||Abs(a.vx)>20)return false;
            d.Push(a.x,a.y,1,1,.006f*Sin(4*seconds),opacity);
            WishFrame(true,Bump(.156f,.556f,.89f,1.11f,seconds));
            d.Pop();return true;
        }
        void WishCompanion()
        {
            float sec=p.wishTime,fade=Smooth(1490,1090,p.x);
            // Keep the prayer marks until movement resumes. Leave room for
            // both long strides by the time the second runner opens his eyes.
            float room=28*Smooth(0,.68f,p.run)*(1-Bump(0,.09f,1.13f,1.46f,sec));
            float x=Max(842,p.x+64+room);
            if(fade<.01f||!Seen(x))return;
            if(sec>.09f&&sec<1.73f&&p.x<983) {
                d.Push(x,670,1,1,0,fade);
                Sole(p,x,670,1,3,17);
                d.At(0,0,1,.0065f*Sin(3*sec));
                WishFrame(false,Bump(.09f,.57f,1.47f,1.73f,sec));
                d.Pop();d.Pop();
            }else {
                float run=x>842?p.run:0;
                Partner(x,670,run<=.095f&&p.x<858?1:(int)p.face,run,p.stride-.54f,fade,0);
            }
        }
    }
}
