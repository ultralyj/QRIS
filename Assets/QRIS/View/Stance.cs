using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        // A single skin passes the joint. A Hermite tangent shared by the
        // incoming and outgoing curves keeps both edges and shading continuous.
        readonly struct Bend
        {
            public readonly V root,mid,end,before,after,tangent;
            public Bend(V a,V b,V c,float blend)
            {
                root=a;mid=b;end=c;
                before=(b-a)*1.12f;after=(c-b)*1.16f;
                tangent=((b-a).Unit+(c-b).Unit).Unit*(Min((b-a).Length,(c-b).Length)*blend);
            }
            public V Point(float s)
            {
                if(s<=0)return root+before*(s*2);
                if(s>=1)return end+after*((s-1)*2);
                return s<.5f?Bezier(root,root+before/3,mid-tangent/3,mid,s*2):
                    Bezier(mid,mid+tangent/3,end-after/3,end,s*2-1);
            }
            public V Normal(float s)=>(Point(s+.03125f)-Point(s-.03125f)).Unit.Perp;
        }
        // A projected foot path. The horizontal tangent at either end of
        // recovery is the negative of the actor's speed at ground contact.
        static V FlightPath(float u,float pitch,float folded)
        {
            V back=(-pitch*.5f,0),front=(pitch*.5f,0);
            V climb=(-pitch*.5f-6,23-folded*6);
            V pass=(4,19.1f-folded*7);
            V ahead=(pitch*.5f+4,5.3f);
            if(u<.28f)
                return Bezier(back,back+(V)(-11.6f,0),climb+(V)(-5.3f,-4.1f),climb,u/.28f);
            if(u<.63f)
                return Bezier(climb,climb+(V)(6.62f,5.13f),pass+(V)(-13.7f,6.63f),pass,(u-.28f)/.35f);
            if(u<.9f)
                return Bezier(pass,pass+(V)(10.57f,-5.11f),ahead+(V)(-.5f,3.1f),ahead,(u-.63f)/.27f);
            return Bezier(ahead,ahead+(V)(.16f,-1.15f),front+(V)(4.7f,0),front,(u-.9f)*10);
        }
        void LegsOnPaper(Passage p,float hip,Gesture beat)
        {
            float running=p.run,air=p.drape.heel;
            for(int i=0;i<2;i++) {
                bool front=i==1;
                float phase=Fract(p.stride/Turn+i*.5f);
                float contact=Lerp(.224f,.318f,p.umbrella);
                float pitch=Lerp(202,145,p.umbrella)/BodyScale*contact;
                float x=pitch*(.5f-Min(phase/contact,1)),toe=0,h=0;
                if(phase>contact) {
                    float u=(phase-contact)/(1-contact);
                    V line=FlightPath(u,pitch,p.umbrella);
                    x=line.x;h=line.y;
                    toe=1.21f*Bump(0,.29f,.4f,.784f,u)-.14f*Bell(Sat((u-.78f)/.22f));
                }
                x=Lerp(front?1.42f:-1.97f,x,running);
                h*=running;toe*=running;
                float ascent=Smooth(.7f,-.81f,p.fall);
                float floatStep=Cos(t*3.91f);
                float ax=front?6.24f+14*ascent-p.glide*(12+6*floatStep):-21-6*ascent-16*p.glide;
                x=Lerp(x,ax,air);
                h=Lerp(h,(front?7+12*ascent:15+15*ascent)+p.glide*(6-3.6f*floatStep),air);
                toe=Lerp(toe,front?1.09f-.71f*ascent:1.37f-.21f*p.glide,air);
                x=Lerp(x,15*Sin(p.stride+i*PI),p.wet);
                h=Lerp(h,7+4.2f*Cos(p.stride+i*PI),p.wet);
                h=Max(h,Sin(toe)*8.5f+(Cos(toe)-1)*4.3f);
                V axis=(front?1.27f:-1.27f,hip);
                V ankle=Mix((x,-4.4f-h),front?(V)(28,-4.36f):(37,-5.58f),beat.seat);
                V delta=ankle-axis;
                float bend=Sqrt(Max(.44f,Sq(27.93f)-Sq(delta.Length*.5f)));
                V knee=(axis+ankle)*.5f-delta.Perp.Unit*bend;
                knee=Mix(knee,front?(V)(28,-41):(34,-42),beat.seat);
                knees[i]=knee-(V)(0,hip);ankles[i]=ankle-(V)(0,hip);
                Ink light=front?(Ink)0xffe3c8:0xd6b099;
                Ink shade=front?(Ink)0xcf8d69:0x9a736d;
                var path=new Bend(axis,knee,ankle,.58f);
                for(int j=0;j<=36;j++) {
                    float q=j/36f;
                    float radius=5.04f-1.9f*Smooth(.08f,.51f,q)-1.59f*Smooth(.66f,.96f,q);
                    float calf=Bell((q-.51f)/.38f);
                    V point=path.Point(q),side=path.Normal(q);
                    float shine=Smooth(.46f,.68f,q);
                    Ink a=shade.To(light,.16f+.37f*shine);
                    Ink b=shade.To(light,.44f+.56f*shine);
                    d.Band(point+side*(radius+calf*1.11f),point-side*(radius-calf*.43f),a,b,j==0);
                }
                V shin=ankle-knee,edge=shin.Unit.Perp;
                d.Brush(knee+edge*2.74f,knee+shin*.26f+edge*5.4f,ankle-shin*.43f+edge*2.57f,ankle+edge*1.56f,
                    .25f,1.5f,.12f,shade.Alpha(.78f),shade.Alpha(.47f),16);
                d.At(ankle.x,ankle.y,1,toe);
                Shoe(light,shade,front);
                d.Pop();
            }
        }
        void Shoe(Ink light,Ink shade,bool front)
        {
            Ink leather=front?(Ink)0xbf5a38:0x814433;
            Ink dark=front?(Ink)0x873727:0x593434;
            d.Silk((-1.61f,-1.83f),(-2.46f,3),(6.69f,4.09f),(8.85f,2.91f),
                (1.58f,-1.83f),(2.06f,.29f),(6.4f,2.52f),(8.85f,2.91f),shade,light,14);
            d.Silk((-2.42f,-.48f),(.42f,-.4f),(3.1f,2.92f),(7.71f,2.14f),
                  (-2.68f,3.28f),(.14f,3.76f),(5.4f,4.2f),(7.98f,4.31f),dark,leather,14);
            d.Silk((4.47f,1.76f),(5.1f,1.29f),(10.42f,1.9f),(10.25f,3.65f),
                   (4.18f,4.16f),(6.47f,4.45f),(9.1f,4.74f),(10.25f,3.65f),leather,leather,14);
            d.Brush((-2.59f,3.54f),(1,3.14f),(7.32f,5.23f),(10.29f,3.52f),.51f,1.04f,.23f,dark,dark,16);
            d.Quad((-2.39f,3.2f),(.59f,3.26f),(.36f,4.52f),(-2.29f,4.52f),dark);
            d.Line(.54f,1.06f,3.35f,-.25f,.74f,leather);
            d.Dot(1.36f,.84f,.46f,Gold,9);d.Dot(1.36f,.81f,.17f,Milk,6);
            d.Curve((6.51f,2.09f),(7.83f,2.17f),(8.46f,2.33f),(9.21f,2.93f),.37f,Peach,9);
        }
    }
}
