using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        void TitleSwallow(float clock,CoastPose pose)
        {
            float wind=TitleGust(clock+1.08f);
            V pin=pose.Pigment(1034.25f,554.2f);
            V knot=(846+22*Sin(clock*.51f-.7f)+5*Sin(clock*1.12f),
                    158-20*wind+8*Sin(clock*1.3f+.77f));
            float pitch=.082f*Sin(clock*1.43f)+.052f*wind;
            Ink thread=0xad4329;
            float slack=1-.34f*wind;
            // Both ends stay pinned. Let the belly of the line tighten before
            // the paper banks, and leave a short loose end behind her palm.
            d.Brush(knot,knot+new V(-54*slack,226),pin+new V(-34*slack,-170),
                pin,.98f,.78f,1.06f,thread.Alpha(.73f),thread.Alpha(.86f),48);
            V palm=pose.Pigment(1034,618.5f),sleeve=pose.Pigment(1041.4f,667);
            d.Brush(palm,palm+new V(-2+3*wind,20.5f),sleeve+new V(-6.4f+4*wind,-10),sleeve,
                .86f,1,.85f,thread.Alpha(.71f),thread.Alpha(.52f));

            float wet=d.wet;
            d.wet=.63f;
            V tail=knot+Polar(pitch,22)-Polar(pitch+PI*.5f,9);
            TitleRibbon(clock,tail,0);
            TitleRibbon(clock,tail,1);

            d.At(knot.x,knot.y,1,pitch);
            d.wet=.44f;
            float bank=.78f*Sin(clock*1.64f+.41f)+.22f*Sin(clock*2.69f);
            V beak=(-21,-19),head=(-13,-23),neck=(-6,-21),chin=(-7,-6);
            V back=(0,-28),crease=(4,-17),wing=(42+6*bank,-45+10*bank);
            V tip=(16,-18),breast=(0,0),joint=(12,-6),wing2=(17-5*bank,18+7*bank);
            V fork=(72,-6+2*bank),fork2=(71,7+3*bank);
            Ink red=0xe04a28,dark=0x8a2414,lit=0xffb381,shadow=0xc4391d,edge=0x862619;
            d.Triangle(neck,back,tip,shadow,red,lit);
            d.Triangle(back,wing,tip,red,lit,shadow);
            d.Triangle(crease,tip,fork,dark,red,lit);
            d.Triangle(crease,joint,fork,dark,shadow,lit);
            d.Triangle(crease,joint,fork2,red,red,lit);
            d.Triangle(beak,head,neck,dark,shadow,shadow);
            d.Triangle(beak,neck,chin,shadow,red,shadow);
            d.Triangle(back,neck,crease,red,shadow,dark);
            d.Triangle(back,crease,tip,red,dark,red);
            d.Triangle(neck,crease,chin,red,red,shadow);
            d.Triangle(chin,crease,breast,shadow,red,lit);
            d.Triangle(breast,crease,joint,red,shadow,red);
            d.Triangle(breast,joint,wing2,red,lit,red);
            d.wet=wet;
            Ink seam=edge.Alpha(.82f),fold=edge.Alpha(.58f);
            d.Line(chin,beak,.92f,seam);
            d.Line(beak,head,.88f,seam);
            d.Line(head,neck,.89f,seam);
            d.Line(neck,back,.97f,seam);
            d.Taper(back,wing,1.11f,.55f,seam,fold);
            d.Taper(wing,tip,.83f,1,seam,seam);
            d.Line(tip,fork,.73f,fold);
            d.Taper(joint,fork2,1,.52f,fold,seam);
            d.Taper(wing2,joint,.69f,.92f,fold,seam);
            d.Line(wing2,breast,.87f,seam);
            d.Line(breast,chin,.83f,seam);
            d.Line(beak,crease,.78f,seam);
            d.Line(back,crease,.88f,fold);
            d.Line(crease,tip,.86f,fold);
            d.Line(crease,breast,.73f,fold);
            d.Line(crease,joint,1,lit.Alpha(.88f));
            d.Line(chin,joint,.82f,fold);
            d.Taper(back,wing,.73f,.2f,Ink.Paper.Alpha(.56f),lit);
            d.Taper(tip,fork,1.05f,.2f,lit.Alpha(.82f),lit);
            d.Taper(joint,wing2,.71f,.3f,Ink.Paper.Alpha(.84f),lit);
            d.Pop();
        }

        // Two thin sheets of silk. Compress each cross section when it turns
        // edge-on and let light pass through where the two lengths overlap.
        void TitleRibbon(float clock,V root,int side)
        {
            const int steps=89;
            float length=side==0?680:527;
            Ink cinnabar=0xdc3c1d,dark=0xb3321b,pale=0xff9563;
            for(int pass=0;pass<2;pass++) for(int i=0;i<=steps;i++) {
                float u=i/(float)steps;
                float travel=clock-3.81f*u;
                float gust=TitleGust(travel+1);
                float turn=Sin(12.87f*u-1.16f*clock+side*2.46f);
                float sag=(side==0?39:33)*Sin(2.72f*PI*u)*Smooth(.44f,.09f,u);
                float undulate=(18+6*side)*Sin(1.29f*clock-(12.7f+side)*u+1.63f*side)
                    +6*Cos(1.78f*clock-18.6f*u+.8f*side);
                float y=sag-(side==0?59:43)*Smooth(.07f,1,u)
                    +Smooth(0,.36f,u)*(undulate-10*gust+6*side)
                    +Smooth(.33f,.96f,u)*(152-root.y)*.58f;
                V point=root+new V(length*u+u*(13*gust+6*turn),y);
                float size=(.49f+(side==0?5.95f:4.53f)*Abs(turn))*Smooth(0,.17f,u)*Smooth(1,.83f,u);
                float opacity=(.93f-.46f*u)*(.82f+.18f*turn)*Smooth(1,.89f,u);
                Ink face=cinnabar.To(pale,.45f-.44f*turn);
                V across=new V(turn*.2f,1)*size;
                if(pass==0)
                    d.Band(point-across,point+across,cinnabar.Alpha(opacity),face.Alpha(.87f*opacity),i==0);
                else {
                    V lip=point+across*(side==0?-1:1);
                    d.Band(lip,lip+new V(0,.93f),dark.Alpha(opacity),dark.Alpha(.79f*opacity),i==0);
                }
            }
        }
    }
}
