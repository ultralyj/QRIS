using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        // Use a single registered rest exposure, balanced about the planted
        // feet. The far arm, skirt train, loose wisps, lid, ribbons and the
        // small glints are each drawn afresh. No swaps during a long pause.
        static readonly Cel Still=new Cel(Art.Rest,0,205,439,.279f);
        void Stillness(Passage a)
        {
            float now=a.time;
            float air=Sin(1.83f*now-.45f)+.23f*Sin(3.11f*now+.6f);
            float f=Wrap(a.silence,13.8f);
            float signal=a.echo<=0?0:Bump(0,.39f,.71f,1.28f,1.28f-a.echo);
            float glasses=Bump(3.09f,4.26f,4.66f,5.88f,f)*(1-signal);
            float gaze=a.drape.gaze;
            float weight=.012f*air+.006f*Sin(.93f*now)+glasses*.009f-.026f*gaze+.026f*signal;
            d.At(0,0,1,weight);
            float wash=d.wet;
            d.Push(-Still.x*Still.size,-Still.y*Still.size,Still.size,Still.size);
            d.wet=.39f;
            float breeze=.47f+.22f*Sin(1.72f*now)+.17f*Sin(3.14f*now+.66f)+
                .13f*Sin(4.1f*now-.81f)+.15f*gaze+.19f*signal;
            IdleHem(now,breeze);
            IdleWaves(now,breeze,false);
            SleeveGesture(now,glasses,signal,air,gaze);
            d.Pop();
            PaintTraveler(a,Still);
            d.Push(-Still.x*Still.size,-Still.y*Still.size,Still.size,Still.size);
            IdleWaves(now,breeze,true);
            d.wet=.24f;
            float blink=Max(Bump(.02f,.092f,.137f,.224f,Wrap(now+.44f,3.56f)),
                Max(Bump(4.29f,4.36f,4.45f,4.59f,f),Bump(8.82f,9.17f,9.71f,10.1f,f)));
            if(blink>0) {
                d.Fade(blink);
                d.Oval(232.21f,82.71f,4.12f,2.03f,0xfcc9a0,14);
                d.Brush((228.1f,83),(230.1f,85.3f),(234.1f,84.28f),(236.4f,82.52f),
                    .17f,1.86f,.46f,0x976346,0x603b32,12);
                d.Pop();
            }
            float lensY=83.1f-.97f*glasses;
            Ink bronze=((Ink)0x99623b).Alpha(.72f);
            d.Line(215,86,234,lensY,.71f,bronze);
            d.Ring(237.75f,lensY,3.14f,6.14f,.68f,bronze,27);
            d.Arc(237.75f,lensY,3.22f,6.24f,3.8f,5.46f,1.01f,Lemon,13);
            float glint=Max(glasses,Bump(.24f,.47f,.51f,.91f,Wrap(now+.73f,6.65f)));
            d.Glow(239,79.54f,14,Milk.Alpha(glint*.5f));
            Star(239.11f,lensY-4.76f,glint*4.46f,Milk.Alpha(glint));
            // Soft bounced light follows the upper folds through a breath.
            d.Glow(219,140+air*1.72f,49,42,((Ink)0xffdb89).Alpha(.13f+.063f*air));
            d.Pop();
            d.Pop();d.wet=wash;
        }
        void IdleHem(float clock,float breeze)
        {
            float wind=24*breeze;
            float wave=Sin(clock*2.91f+.7f);
            V hem=(116-wind+5*wave,345-10*breeze-4*wave);
            V turn=(175,368+Sin(2.68f*clock)*3.6f);
            V hem0=hem+(V)(7,17+Sin(2.6f*clock));
            V waist=(184,209);
            d.Silk(waist,(155,280),(143,313),hem0,waist,(183,263),(201,294),turn,
                ((Ink)0xb19498).Alpha(.67f),((Ink)0xe8cab7).Alpha(.74f),26);
            for(int j=0;j<7;j++) {
                float v=j/7f,u=(j+1)/7f;
                float slip=Sin(clock*3.48f+j*.64f)*3.4f;
                V l=waist+(V)(j*2.25f,0),r=l+(V)(2.25f,0);
                V a=Mix(hem,turn,v)+(V)(0,slip),b=Mix(hem,turn,u)+(V)(0,Sin(clock*3.48f+(j+1)*.64f)*3.4f);
                V p0=(l.x-10+j,264),p1=(a.x+25+wave*7,315);
                V p2=(r.x-8+j,264),p3=(b.x+24+wave*7,315);
                Ink dark=((Ink)0xab8b87).To(0xc4a5a4,.32f+.24f*Sin(j));
                d.Silk(l,p0,p1,a,r,p2,p3,b,dark.Alpha(.91f),((Ink)0xffecd8).Alpha(.85f),24);
                d.Brush(l,p0,p1,a,.34f,1.31f,.44f,Milk,((Ink)0x8a707f).Alpha(.42f),25);
                d.Brush(a,a+(V)(3,1),b+(V)(-4,1),b,1.7f,3.03f,.31f,0xe1bca9,Milk,6);
            }
            for(int i=0;i<2;i++) {
                float travel=clock*(2.97f-.09f*i)+i*1.53f;
                V root=(203,202);
                V end=(106-42*breeze+i*9+8*Cos(travel-1),292-31*breeze+9*Sin(travel-2.1f)+i*8);
                V a=(165,238+3*Cos(travel)),b=(101-13*breeze,219+23*Sin(travel-1.5f));
                d.Brush(root,a,b,end,1.91f,3.7f,.35f,((Ink)0xba4332).Alpha(.77f),((Ink)0xdd5e34).Alpha(.74f),33);
                d.Brush(root,a,b,end,.1f,.76f,.08f,Lemon.Alpha(.75f),Peach.Alpha(.66f),31);
            }
        }
        // Swept locks: each guide is integrated by arc length so tips lag
        // the crown, with fine filament strokes whose wavelengths vary.
        void IdleWaves(float clock,float breeze,bool front)
        {
            for(int j=0;j<(front?13:24);j++) {
                int k=903+79*j+(front?81:0);
                float seed=Hash(k),m=Hash(k+1),phase=2.65f*clock+1.9f*m;
                float length=Range(k+2,125,194);
                float spread=front?8:20;
                float root=front?194:188;
                V point=(root+(seed-.5f)*spread,front?94+11*seed:88+14*seed);
                Ink colour=j%5==1?0x9f7961:j%3==0?0x493d41:0x292631;
                float strength=(front?.32f:.71f)*Range(k+4,.62f,1);
                float r=front?(j<5?3.9f:1.19f):j<11?9.4f:1.61f;
                if(j%5==1)r*=.44f;
                for(int n=0;n<=40;n++) {
                    float u=n/40f;
                    float wind=.51f+(front?.41f:.69f)*breeze;
                    float wave=Sin(phase-u*7.41f)*.23f+
                        Sin(3.51f*clock+6.1f*seed-u*12.48f)*.19f;
                    float baseTurn=Lerp(.61f+(m-.5f)*.41f,wind+(seed-.5f)*.65f,Smooth(.03f,.42f,u));
                    float angle=baseTurn+wave*(.34f+u)-Smooth(.57f,1,u)*(.91f-.67f*breeze);
                    if(front)angle-=.11f;
                    V direction=(-Sin(angle),Cos(angle));
                    V normal=direction.Perp;
                    float radius=(.7f+.24f*Sin(u*9.7f+seed*7))*Smooth(.99f,.31f,u)*r+.021f;
                    float fade=strength*Smooth(0,.22f,u)*Smooth(1,.66f,u);
                    d.Band(point+normal*radius,point-normal*radius,
                           colour.Alpha(fade),colour.To(0x795961,.43f).Alpha(fade*.61f),n==0);
                    point+=direction*(length/40);
                }
            }
        }
        // The near arm remains at her side. The hidden shoulder reaches
        // around the front in two continuous arcs. Wrist rotation arrives
        // last at the rim of the glasses, then unwinds ahead of the elbow.
        void SleeveGesture(float now,float adjust,float call,float air,float look)
        {
            float move=Max(adjust,call);
            float lift=move;
            float bend=move+.129f*Sin(PI*move);
            float hand=Smooth(.44f,1,move);
            float upper=.134f+1.224f*lift+.04f*air*(1-move);
            float fore=.01f+3.502f*bend;
            fore=Lerp(fore,2.42f*call+.04f,call);
            upper+=.14f*call;
            V shoulder=(218,135-.89f*air);
            V elbow=shoulder+Polar(PI/2-upper,53);
            V wrist=elbow+Polar(PI/2-fore,45);
            float pointing=fore+.259f*hand-.61f*call;
            d.At(wrist.x,wrist.y,1,-pointing);
            Ink light=0xfed1a4,shade=0xc87851;
            d.Silk((-4.55f,-4.61f),(-5.51f,3),(-5.77f,9.1f),(-3.94f,12.11f),
                (4.7f,-4.66f),(5.1f,5.57f),(6.61f,9.41f),(4.24f,11.5f),shade,light,14);
            for(int j=0;j<4;j++) {
                float x=-3.17f+2.04f*j;
                float curl=j==0?1:1-adjust*.72f;
                V tip=(x+1.38f+3.2f*call*(j-2),12+(9.4f-.46f*Abs(j-1))*curl);
                d.Brush((x,8),(x,12),(x+.37f,14.53f),tip,3.03f,2.75f,1.46f,0xf1a77d,light,8);
            }
            d.Brush((4,4.56f),(7,7),(9,10.7f),(8.12f,15),4.23f,3.26f,.83f,0xf1a77d,light,11);
            d.Pop();
            shoulder+=(V)(-14.27f,5.28f);
            V middle=Mix(elbow,Mix(shoulder,wrist,.53f),.19f);
            var path=new Bend(shoulder,middle,wrist,.89f);
            for(int j=0;j<7;j++){
                float a=j/7f,b=(j+1)/7f;
                for(int i=0;i<=31;i++) {
                    float u=i/31f;
                    V centre=path.Point(u);
                    V n=path.Normal(u);
                    float width=15.66f+3.96f*Bell(u)+4.1f*Sin(PI*u*.88f)-11.57f*Smooth(.78f,1,u);
                    centre+=(V)(0,4.62f*Bell(u));
                    float wk=4.62f*Sin(7.89f*u+.42f)*Bell(u);
                    V l=centre+n*((2*a-1)*width+wk*Bell(a));
                    V r=centre+n*((2*b-1)*width+wk*Bell(b));
                    Ink dye=((Ink)0xc37435).To(0xf4b568,.37f+a*.53f+.24f*Sin(5.31f*u));
                    float h=(.37f+.32f*Sin(8.64f*u+j))*Hash(j*951);
                    d.Band(l,r,dye.To(0xa14c21,h*.89f),dye.To(0xffedc4,h),i==0);
                }
            }
            for(int j=0;j<4;j++) {
                V origin=path.Point(.29f+.08f*j)+path.Normal(.29f+.08f*j)*(10-2*j);
                V loose=path.Point(.71f)+path.Normal(.71f)*(4.72f*j-10);
                d.Brush(origin,loose,loose+(V)(2,5-j*2),wrist,
                    .17f,3.55f,.18f,Milk.Alpha(.27f),Ochre.Alpha(.41f),16);
            }
            d.Line(wrist-path.Normal(1)*7.6f,wrist+path.Normal(1)*7.6f,4.17f,0xde9d4a);
        }
    }
}
