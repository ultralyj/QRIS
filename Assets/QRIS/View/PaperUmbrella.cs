using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        void FoldedParasol()
        {
            float wet=d.wet;
            d.wet=.52f;
            d.At(-43,-1,1,.14f);
            Ink wood=0x65362a,fold=0x8f2d1a;
            d.Line(0,0,0,-104,3.07f,wood);
            d.Line(-.41f,0,-.41f,-104,1,Gold);
            d.Taper((0,-94),(0,-109),4.37f,4,wood,wood);
            d.Line(-.43f,-97,-.43f,-108,1.11f,Gold);
            d.Arc(6,-109,6,6,PI,Turn+.67f,3.52f,wood,19);
            d.Arc(6,-109,7,7,PI,Turn+.67f,.97f,Gold,19);
            for(int j=0;j<9;j++) {
                float a=j/4.5f-1,b=a+1/4.5f;
                V l=(a*12,-82+2*Hash(4+j));
                V r=(b*12,-82+2*Hash(5+j));
                Ink color=Vermilion.To(0xef7141,Hash(j+6)*.6f);
                d.Silk((0,-5),(3*a,-22),(4.6f*a,-56),l,(0,-5),(3*b,-22),(4.6f*b,-56),r,
                    fold,color,13);
                d.Line(l,r,.87f,fold);
                d.Dot(l.x,l.y,.79f,Gold);
            }
            d.Taper((-8.54f,-65),(8.54f,-65),4.52f,4.8f,fold,0x73261e);
            d.Dot(1,-65,1.41f,Gold);
            d.Line(-1.89f,-6,1.89f,-6,2.05f,wood);
            d.Pop();
            d.wet=wet;
        }

        // A shallow dome seen from the side. Each gore has a pair of curved
        // ribs, a darker wet hem and a thin unpainted edge that catches rain.
        static V Rib(float meridian,float u,float width,float drop,float open)
        {
            float bow=Smooth(.1f,.8f,open);
            float foreshorten=Cos(meridian);
            float x=width*Sin(meridian)*u;
            float y=u*(drop*(1-.59f*(1-u)*bow)+5.7f*foreshorten*bow);
            return (x,y);
        }

        // Use the same ribs for painting the canopy and intercepting rain.
        static (float open,float width,float drop) ParasolSize(float amount,float pair)
        {
            float open=Smooth(.018f,.98f,amount);
            float length=Lerp(55,83,pair),spread=Lerp(.092f,1.21f,open);
            return (open,length*Sin(spread),length*Cos(spread));
        }

        void ParasolAt(V grip,V crown,float amount,float pair,float rain,float clock)
        {
            float wet=d.wet;
            V staff=crown-grip;
            float angle=Atan2(staff.x,-staff.y);
            float height=staff.Length;
            // Project a constant-length rib as the runner slides up the shaft.
            var (opening,width,drop)=ParasolSize(amount,pair);
            Ink wood=0x5f3224,bamboo=0xdaa260,deepRed=0x79261e,rim=0x8d3023;
            d.At(grip.x,grip.y,1,angle,Smooth(.018f,.22f,amount));
            d.wet=.39f;
            d.Line(0,13,0,-height,2.28f,wood);
            d.Line(-.28f,13,-.28f,-height,.75f,bamboo);
            d.Line(0,6,0,14,3.04f,wood);
            d.Line(-.26f,7,-.26f,14,.82f,bamboo);
            d.Dot(0,14,1.6f,wood);
            d.Line(-1.5f,12.6f,1.5f,12.6f,.79f,bamboo);

            d.At(0,-height);
            float slider=drop+2;
            d.Line(0,slider-6,0,slider+2,3.7f,wood);
            d.Line(-.63f,slider-6,-.63f,slider+2,1.2f,bamboo);
            d.Line(-2.1f,slider+1,2.1f,slider+1,.81f,deepRed);
            const int panels=14,sections=12;
            d.wet=.53f;
            for(int i=0;i<panels;i++){
                float a=PI*(i/(float)panels-.5f);
                float b=PI*((i+1)/(float)panels-.5f);
                Ink baseInk=((Ink)0xb33020).To(0xe45230,.24f+.51f*Hash(i*79));
                Ink fade=baseInk.To(0xf9a068,.36f);
                for(int j=0;j<=sections;j++) {
                    float u=j/(float)sections;
                    float light=Smooth(.24f,.98f,u);
                    Ink colour=deepRed.To(baseInk,.19f+light*.78f);
                    if(j>=sections-1)colour=colour.To(fade,.57f);
                    V l=Rib(a,u,width,drop,opening);
                    V r=Rib(b,u,width,drop,opening);
                    d.Band(l,r,colour.To(deepRed,.19f),colour.To(fade,.1f),j==0);
                }
                V left=Rib(a,1,width,drop,opening);
                V right=Rib(b,1,width,drop,opening);
                V sag=(0,-.83f*opening);
                d.Brush(left,Mix(left,right,.27f)+sag,Mix(left,right,.73f)+sag,right,
                    .91f,.69f,.92f,deepRed,rim,6);
                d.Line(Rib(a,.907f,width,drop,opening),Rib(b,.907f,width,drop,opening),
                    .65f,((Ink)0xfda46a).Alpha(.55f));
            }
            d.wet=.45f;
            for(int i=0;i<=panels;i++) {
                float a=PI*(i/(float)panels-.5f);
                V tip=Rib(a,1,width,drop,opening);
                V next=Rib(a,.91f,width,drop,opening);
                float stroke=i==0||i==panels?1.18f:.71f;
                for(int j=0;j<=sections;j++){
                    float u=j/(float)sections;
                    V p=Rib(a,u,width,drop,opening);
                    V slope=Rib(a,u+.016f,width,drop,opening)-p;
                    V n=slope.Perp.Unit*(stroke*.5f);
                    d.Band(p+n,p-n,deepRed.Alpha(.77f),wood.Alpha(.89f),j==0);
                }
                d.Taper(tip,tip+(tip-next).Unit*1.55f,1.3f,.72f,wood,bamboo);
                if(i==0||i==panels) {
                    d.Taper(Rib(a,.44f,width,drop,opening),Rib(a,.65f,width,drop,opening),
                        .9f,.4f,Cream.Alpha(.46f),Cream.Alpha(.75f));
                }
                if(rain<=0||opening<.39f||i%3==1||i==panels/2)continue;
                // Water beads on the lower rim, stretches, falls free.
                float f=Fract(Hash(83*i)+clock*Range(i*19,.54f,1.3f));
                float stage=Smooth(.68f,1,f);
                float alpha=rain*Smooth(.39f,.86f,opening)*Bump(.37f,.59f,.76f,1,f);
                float y=1.42f+13*Sq(stage);
                V point=tip+Polar(PI*.5f-angle,y);
                d.Dot(point.x,point.y,.81f,Paper.Alpha(alpha*.76f));
                d.Taper(point,point-Polar(PI*.5f-angle,1.8f+stage*4),.96f,.43f,
                    Paper.Alpha(alpha*.83f),Cream.Alpha(alpha*.66f));
            }
            d.Wash(0,2,9*opening,2.52f,deepRed.Alpha(.56f),64);
            d.Line(-4,.35f,4,.35f,1.56f,wood);
            d.Taper((0,1),(0,-3.24f),3.24f,2.12f,deepRed,wood);
            d.Line(-.56f,-.54f,-.56f,-2.72f,.66f,bamboo);
            d.Pop();d.Pop();
            d.wet=wet;
        }
    }
}
