using static System.MathF;
using static Qris.Q;

namespace Qris
{
    // Everything here is drawn at the same scale as the landscape. Only the
    // portrait is painted independently. The silhouette, ankles, hair and
    // pleats are redrawn from their moving centre lines on each new pose.
    public sealed partial class Painter
    {
        const float BodyScale=.906f;
        static readonly Ink Sienna=0xa06642, Honey=0xeaa337, Lemon=0xffd775,
            Peach=0xf9cda9, Milk=0xfff1d7, Rust=0xad402a, Ochre=0xc78333;
        static V Rotate(V a,float angle) => (a.x*Cos(angle)-a.y*Sin(angle),a.y*Cos(angle)+a.x*Sin(angle));
        readonly V[] knees=new V[2],ankles=new V[2];
        public void Lead(Passage p)
        {
            t=p.time;
            if(!poseGuide&&p.ending>0&&YangMoment(p))return;
            float save=d.wet;d.wet=.34f;
            var cloth=p.drape;
            float e=Bell(p.echo/1.28f);
            var beat=new Gesture(p.index,p.ending);
            float opacity=p.respawn<=0?1:p.respawn>.49f?Smooth(.71f,.95f,p.respawn):Smooth(.49f,.17f,p.respawn);
            LeadContact(p,opacity);
            if(!poseGuide&&p.together) {
                RainPair(p,opacity);d.wet=save;return;
            }
            if(p.together) {
                float px=p.x+p.beside,py=p.y;
                foreach(var ledge in p.level.ledges)
                    if(ledge.Contains(px)&&ledge.Stable&&ledge.Top(px)>=p.y-9){py=ledge.Top(px);break;}
                int look=p.ending>1.25f?-1:(int)p.face;
                Partner(px,py,look,p.run,p.stride-.45f,opacity,p.ending,4);
            }
            if(!poseGuide&&KeyDrawing(p,opacity)) {
                d.wet=save;return;
            }
            float width=.84f+.16f*Abs(cloth.direction);
            d.Push(p.x,p.y,p.face*width*BodyScale,BodyScale,0,opacity);
            float swim=p.wet,air=cloth.rise,speed=cloth.shoulders,phase=p.stride,fly=p.glide;
            if(p.level.Dark)d.Glow(0,-62,89,148,((Ink)0xfad583).Alpha(.20f+.051f*Sin(t*2)));
            float breath=Sin(t*2.13f)*.84f;
            float hip=-59.7f+breath*.3f+(-.31f+3.36f*Cos(2*phase-1.37f))*speed*(1-air)+cloth.cushion;
            hip+=10.5f*beat.seat-2.1f*beat.kiss;
            float lean=.016f+.289f*speed*(1-.53f*air)+.142f*p.umbrella+
                cloth.tilt+.022f*Sin(t*2.13f)-.09f*e-.061f*fly-.036f*cloth.gaze+.015f*cloth.cushion;
            lean+=.16f*beat.kiss+.18f*beat.touch+.12f*beat.seat-.06f*beat.look;
            float stroke=swim*(1.28f+Clamp(p.vy/635,-.68f,.73f)+.087f*Sin(t*2.41f));
            d.At(0,-59,1,stroke);d.Push(0,59);
            LegsOnPaper(p,hip,beat);
            V nape=(.71f,-39.2f+breath);
            float gaze=.107f-.61f*lean-.139f*e-.162f*fly-.283f*cloth.gaze+
                .059f*Sin(t*1.68f)-swim*.32f-.15f*beat.kiss+.36f*beat.kneel+.21f*beat.seat-.35f*beat.look;
            d.At(0,hip,1,lean);
            d.At(nape.x,nape.y,1,gaze);
            LooseHair(p,lean+gaze);
            d.Pop();
            Sleeve(p,beat,true,hip,lean,e);
            d.Pop();
            d.At(0,hip);
            Skirt(p,beat,lean);
            d.At(0,0,1,lean);
            V neck=nape+Rotate((.5f,-5.1f),gaze);
            d.Taper(neck,(.14f,-33),5.6f,9.5f,0xf5c5a0,0xfed7b2);
            d.At(nape.x,nape.y,1,gaze);
            SideProfile(p,beat);
            d.Pop();
            Blouse(p,beat,breath);
            Sash(p);
            d.At(nape.x,nape.y,1,gaze);ShoulderLocks(p);d.Pop();
            Sleeve(p,beat,false,hip,lean,e);
            d.Pop();d.Pop();d.Pop();d.Pop();
            if(p.umbrella>.012f&&!poseGuide)Parasol(p.umbrella,p.together,cloth.drag);
            d.Pop();d.wet=save;
        }

        // Centres of the painted soles relative to the ankle peg. In the last
        // three exposures of each running half-cycle both feet are in the air.
        static readonly float[] RunSoles={29,17,3,-11,-21},ReelSoles={26,16,-2,-13,-28},
            StartSoles={4,3,1,-3,-16},TurnSoles={24,8,2,0,0,-4,-8,8},
            RainSoles={21,6,-14,-24,21,6,-11,-23};
        void LeadContact(Passage a,float opacity)
        {
            if(a.floor==null||a.swimming||a.wet>=.6f||opacity<=0)return;
            var cloth=a.drape;
            float side=a.face,at=4,span=14,load=1;
            bool rain=a.index==4&&(a.umbrella>.02f||a.together);
            bool reel=a.index==7&&(a.flags&1)!=0;
            if(rain) {
                var pose=RainDrawing(a,out side).picture;
                if(pose.image==RainSheet)at=RainSoles[pose.slot];
                if(pose.image==RainPivot)at=TurnSoles[pose.slot];
            } else if(cloth.turning&&a.ending<=0) {
                side=cloth.turnFrom;
                int pivot=Frame(cloth.crossing);
                if(cloth.turnSpeed>7.25f)pivot=System.Math.Max(2,pivot);
                if(Abs(a.vx)<43&&a.run<.28f)pivot=System.Math.Min(5,pivot);
                at=TurnSoles[pivot];
            } else if(cloth.afterLanding<.076f) {
                at=-23;span+=2*a.knee;
            } else if(a.run>.12f||Abs(a.vx)>22) {
                if(!reel&&cloth.sprint<.173f)at=StartSoles[Frame(cloth.sprint/.173f,5)];
                else {
                    int step=ReelStep(a)%8;
                    if(step>=RunSoles.Length)return;
                    at=(reel?ReelSoles:RunSoles)[step];
                    load=step==0||step==4?.72f:1;
                }
            } else if(!reel&&cloth.sprint>.012f)at=StartSoles[Frame(cloth.sprint/.38f,4)];
            d.Push(a.x,a.y,side,1,0,opacity);
            Sole(a,a.x,a.y,side,at,span,load);
            d.Pop();
        }

        static bool TakesInk(Ledge g)=>g!=null&&g.Solid&&
            g.kind!=Land.Beam&&g.kind!=Land.Mist&&g.kind!=Land.Lantern&&
            g.kind!=Land.Lift&&g.kind!=Land.Leaf&&g.kind!=Land.Petal;

        // Draw in the actor's local frame, sampling the same world-space top
        // as the platform. Two feathered strokes meet along the loaded sole.
        void Sole(Passage a,float x,float y,float facing,float at,float span,float load=1)
        {
            if(a==null||load<=0)return;
            var g=a.floor;
            if(g==null||!g.Contains(x)||Abs(g.Top(x)-y)>2.5f)g=a.level.Floor(x,y,2.5f);
            if(!TakesInk(g))return;
            float centre=x+facing*at;
            // Contiguous paving may consist of several collision pieces.
            // Feather only at a free edge, never along a joint or a ramp foot.
            Ledge west=g,east=g;
            if(!g.Contains(centre,-span))foreach(var other in a.level.ledges) {
                if(other==g||!TakesInk(other))continue;
                if(other.X<g.X&&other.Contains(g.X)&&Abs(other.Top(g.X)-g.Y)<.1f)west=other;
                if(other.Right>g.Right&&other.Contains(g.Right)&&Abs(other.Top(g.Right)-g.Top(g.Right))<.1f)east=other;
            }
            float lo=Max(centre-span,west.X),hi=Min(centre+span,east.Right);
            if(hi<=lo)return;
            float depth=2.6f;
            Ink tone;
            switch(g.kind) {
                case Land.Causeway:
                    float sea=Smooth(BridgeStart-52,BridgeStart+42,centre);
                    tone=((Ink)0x694637).To(0x454151,sea);
                    load*=Lerp(.32f,.15f,sea);depth=3.4f;break;
                case Land.Rail:
                    tone=a.index==4?0x202e4a:0x524441;
                    load*=.27f;depth=2.6f;break;
                case Land.Train:
                    tone=0x815131;load*=.26f;depth=2.4f;break;
                case Land.Lawn:case Land.Isle:
                    tone=0x244936;load*=.35f;depth=3.8f;break;
                case Land.Ice:
                    tone=0x5985a4;load*=.26f;depth=3.2f;break;
                case Land.Pier:case Land.Room:
                    tone=0x674335;load*=.26f;break;
                default:
                    tone=a.level.deep.To(0x854d39,.39f);load*=a.level.Dark?.18f:.26f;break;
            }
            load*=g.alpha*Smooth(2.5f,.6f,Abs(g.Top(x)-y));
            depth*=Min(1,span/12);
            for(int edge=-1;edge<=1;edge+=2) {
                for(int i=0;i<=12;i++) {
                    float wx=Lerp(lo,hi,i/12f),dx=(wx-x)*facing;
                    float u=(dx-at)/span,taper=Sat(1-u*u);
                    float line=(wx<g.X?west:wx>g.Right?east:g).Top(wx)-y;
                    float end=Smooth(0,3,Min(wx-west.X,east.Right-wx));
                    float pressure=load*end*taper*(.78f+.22f*Sq(Sin(PI*u)))*Smooth(6,1,line);
                    float seam=line+.52f+.13f*u;
                    d.Band((dx,seam),(dx,seam+depth*taper*(edge>0?1:-.57f)),
                        tone.Alpha(pressure),tone.Alpha(0),i==0);
                }
            }
        }
        void SideProfile(Passage p,Gesture beat)
        {
            // Whole dedicated loose-haired expression painting. No selection
            // rectangle, mask or sampling from the full-length concept art.
            d.Picture(Art.Breeze,-13.57f,-21.1f,24.8f,24.8f);
            float shut=Max(beat.kiss,Bump(.08f,.121f,.194f,.245f,Wrap(t+.98f,4.13f)));
            if(shut>.01f) {
                d.Fade(shut);
                d.Oval(5.06f,-12.96f,.86f,.47f,0xffd3b8,12);
                d.Brush((4.02f,-12.96f),(4.34f,-12.62f),(5.5f,-12.45f),(5.99f,-12.92f),
                    .06f,.34f,.14f,Shadow,Shadow,9);
                d.Pop();
            }
            if(p.index==5&&(p.flags&7)!=0)HairFlowers(p,(-7,-14));
            else if(p.index>5) Flower(-5.8f,-14.35f,2.77f,Cream,Honey,.73f);
        }
        // The 12 physical links determine the shape. A continuous interpolant
        // gives each tuft a rounded contour, down to the finest stray hairs.
        const int Sub=5;
        readonly V[] hairCentre=new V[Drape.Count*Sub+1],hairNormal=new V[Drape.Count*Sub+1];
        void LooseHair(Passage p,float tilt)
        {
            var cloth=p.drape;
            float swift=cloth.drag;
            const int n=Drape.Count;
            V cursor=(-4.51f,-11.47f);
            for(int j=0;j<=n*Sub;j++) {
                float u=j/(float)(n*Sub);
                int i=System.Math.Min(n-1,j/Sub);
                float a=Lerp(cloth.angle[i],cloth.angle[System.Math.Min(i+1,n-1)],j/(float)Sub-i)-tilt;
                a=Lerp(.18f+swift*.34f,a,Smooth(.01f,.32f,u));
                a=Clamp(a,.03f-.24f*swift,2.41f);
                V dir=(-Sin(a),Cos(a));
                hairCentre[j]=cursor;
                hairNormal[j]=dir.Perp;
                cursor+=dir*((4.81f+.57f*swift)/Sub);
            }
            float wet=d.wet;d.wet=.54f;
            // Dark umber underglaze with warm stippling where light reaches
            // the outer edges. No hair tie, fringe falling across the shoulder.
            for(int k=0;k<27;k++) {
                int length=(k==0?11:k==1?12:k==2?12:8+k%5)*Sub;
                bool fine=k>=8;
                float random=Hash(k+363);
                float root=k==0?0:k==1?2:k==2?-2:Range(k+765,-4.2f,4.2f);
                float bias=k==0?0:k==1?3:k==2?-3:Range(k+14,-1,1)*(fine?10.4f:7.2f);
                float scale=k==0?7.51f:k==1?4.7f:k==2?4.84f:fine?Range(k+435,.07f,.35f):2.68f;
                Ink tone=(k%3==0?(Ink)0x32272b:k%3==1?0x252532:0x302b2e);
                Ink bottom=k%4==0?(Ink)0x47343b:k%4==1?0x363341:0x282936;
                if(fine) {
                    tone=k%3==0?(Ink)0xb58b63:k%3==1?0x7c665f:0x2c2330;
                    bottom=tone;
                }
                for(int j=0;j<=length;j++) {
                    float u=j/(float)length;
                    float theta=9.34f*u-2.45f*t+5.2f*random;
                    float wave=(Sin(theta)*u*(2.78f+swift*1.31f)+
                                Sin(15.39f*u-3.07f*t+k*.69f)*1.43f*Smooth(.17f,.68f,u));
                    float dis=Lerp(root,bias,Smooth(.18f,.84f,u))+wave;
                    V tangent=hairNormal[j];
                    float tip=Smooth(1,k==0?.36f:fine?.72f:.45f,u);
                    V c=hairCentre[j]+tangent*dis;
                    V breadth=tangent*(scale*(.83f+.14f*Sin(theta+1.63f))*(.95f+.05f*Cos(t*3-5*u))*tip+.01f);
                    float alpha=(fine?(.42f+.19f*random):1)*Smooth(1.01f,.75f,u);
                    d.Band(c+breadth,c-breadth,tone.To(0x594750,u*.35f).Alpha(alpha),
                        bottom.To(0x444258,u*.4f).Alpha(alpha),j==0);
                }
            }
            d.wet=wet;
        }
        void ShoulderLocks(Passage p)
        {
            float wind=p.drape.drag;
            float drift=Sin(t*2.29f)*1.34f;
            Ink a=0x27242b,b=0x44363b;
            for(int j=0;j<8;j++) {
                float v=j/8f;
                V root=(-7.1f+3.1f*v,-10.6f);
                V c0=(-13+9*v,-2);
                V c1=(-17-17*wind+14*v,10+5*v-8*wind+drift*.41f);
                V end=(-9-19*wind+3.2f*v+drift,19+13*v-20*wind+Cos(t*3+j)*1.79f);
                Ink ink=j%3==2?b:a;
                d.Brush(root,c0,c1,end,3.39f,3.75f,.025f,ink.Alpha(.61f),b.Alpha(.27f),25);
                d.Brush(root,c0,c1+(V)(1,-1),end+(V)(.3f,1),.07f,.59f,.02f,
                    (j%3==1?(Ink)0xa16e3c:0x4b3e43).Alpha(.56f),b.Alpha(.42f),25);
            }
            V curl=(.4f+drift-wind*26,19+4.6f*Cos(t*2.53f)-15*wind);
            d.Brush((-2.71f,-7.21f),(-5,.43f),(6-wind*23,6.71f),curl,1.56f,2.76f,.016f,a,b.Alpha(.62f),24);
            d.Brush((-2.31f,-7.47f),(-4,1),(8-wind*23,6.41f),curl+(V)(1,4),.63f,.69f,.02f,a,b.Alpha(.66f),24);
        }
    }
}
