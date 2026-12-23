using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int ApartmentInk=Art.Id("InkYangFlat"),DiningInk=Art.Id("InkYangDining");
        static readonly Cel[] Sill=YangSheet("Sparrow",
            (242,373,.049f),(227,373,.049f),(201,371,.049f),(215,374,.049f),
            (222,249,.049f),(207,226,.049f),(211,221,.049f),(206,209,.049f));

        // Place settings, chair, table and shade are four independent paintings.
        // Each one's own foot or hanging point remains fixed in the scene.
        void DiningPiece(int slot,float x,float y,float sx,float sy,float pinX,float pinY)
        {
            float u=slot%2*.5f,v=slot/2*.5f;
            d.Image(DiningInk,x-sx*pinX,y-sy*pinY,627*sx,627*sy,u,v,u+.5f,v+.5f,Ink.White);
        }

        void Luoshan(int seed)
        {
            // The chapter marker is 150 left of this prop. LLQ and LYJ come
            // to rest at -28 and +162 relative to that marker, 95 from centre.
            const float width=.437f,height=.388f;
            d.At(-83,0);
            d.Push(-820*width,-754*height,width,height);
            d.Picture(ApartmentInk,0,0,1672,941);
            NightTrain();
            // The copper kettle at the far right of the paper is still on.
            d.Glow(1217,565,42,16,((Ink)0xf9a247).Alpha(.53f+.14f*Sin(8*t)));
            d.Glow(1191,470,106,28,Butter.Alpha(.32f));
            YangSteam((1187,532),3.7f,.88f);
            d.Pop();

            BalconySparrow();
            float arrive=Smooth(9320,9870,p.x);
            float warmth=.36f+.37f*arrive+.17f*Smooth(.34f,2.47f,p.ending);
            float drift=Sin(1.6f*t)+.16f*Sin(3.05f*t+.46f);
            d.At(0,-187,1,.029f*drift);
            d.Line(0,-2,0,28,.84f,0x4c392c);
            d.Glow(0,58,103,125,Butter.Alpha(warmth*.57f));
            DiningPiece(3,0,26,.091f,.091f,312,142);
            d.Glow(0,49,37,28,Cream.Alpha(warmth+.038f*Sin(3.34f*t)));
            d.Glow(0,97,130,112,((Ink)0xffe3a5).Alpha(.47f*warmth));
            d.Pop();
            for(int j=0;j<19;j++) {
                int k=seed+23*j;
                float u=Fract(t*Range(k,.064f,.15f)+Hash(k+1));
                float x=Range(k+2,-93,93)+9*Sin(t*.97f+j+u);
                float r=Range(k+3,.22f,.83f);
                d.Dot(x,-38-111*u,r,Cream.Alpha(warmth*Bell(u)*.85f),7);
            }
            d.Glow(0,1,133,11,Shadow.Alpha(.41f));
            for(int side=-1;side<=1;side+=2) {
                d.Push(side*95,0,-side,1);
                d.Wash(0,0,24,2.4f,Shadow.Alpha(.43f),52);
                DiningPiece(0,0,0,.132f,.103f,313,598);
                d.Pop();
            }
            DiningPiece(2,0,0,.222f,.16f,314,490);
            DiningPiece(1,0,-41,.135f,.117f,314,473);
            for(int j=-1;j<=1;j+=2) {
                float light=.68f+.14f*Sin(11.4f*t+j)+.09f*Sin(17.5f*t+j*6);
                d.Glow(4.97f*j,-45.9f,6.8f,4.8f,Butter.Alpha(light));
            }
            PotSteam(warmth);
            d.Pop();
        }

        void PotSteam(float warmth)
        {
            // Three translucent trails drift outwards. A travelling ripple
            // gives each plume a memory of the draft at its point of origin.
            for(int j=0;j<3;j++) {
                float phase=t*(1.9f+.17f*j)+2.87f*j;
                for(int i=0;i<=26;i++) {
                    float u=i/26f,q=phase-u*9.1f;
                    float x=(j-1)*5+Sin(q)*(1.2f+u*4)+2.8f*Sin(1.35f*q+j)*u;
                    float y=-61-u*(49+5*j)+1.35f*Sin(1.6f*q);
                    float w=.78f+(1.35f+.64f*Cos(q))*Bell(u);
                    float alpha=warmth*Smooth(0,.15f,u)*Smooth(1,.37f,u)*(.51f+.16f*Sin(q-.8f));
                    d.Band((x-w,y),(x+w,y),Cream.Alpha(alpha*.36f),Ink.White.Alpha(alpha),i==0);
                }
            }
            for(int j=0;j<8;j++) {
                float u=Fract(t*1.29f+j*.72f);
                d.Ring(-12+23*Hash(j*357),-60.8f-2*Hash(j*728),.55f+1.41f*u,.51f+.3f*u,
                    .32f,Cream.Alpha(.89f*Bell(u)),12);
            }
        }

        void NightTrain()
        {
            d.Glow(307,332,56,Cream.Alpha(.39f+.073f*Sin(.91f*t)));
            // The lights follow the painted bend, briefly hidden by the mullion.
            for(int j=0;j<13;j++) {
                float u=Fract(t*.15f-.022f*j);
                V pt=Bezier((265,477),(297,483),(354,491),(476,501),u);
                float light=Smooth(.01f,.12f,u)*Smooth(.99f,.9f,u)*Smooth(3,8,Abs(pt.x-420));
                d.Glow(pt.x,pt.y,j==0?22:8,8,Butter.Alpha(light*.86f));
                d.Dot(pt.x,pt.y,1.86f,Cream.Alpha(light),7);
            }
        }

        void BalconySparrow()
        {
            const float perch=-65.1f;
            float beat=Wrap(t,12.4f);
            bool away=beat>6.5f;
            float u=away?Smooth(6.6f,7.55f,beat):Smooth(.23f,1.16f,beat);
            float hop=Bell(u),x=Lerp(-228,-192,away?1-u:u);
            float y=perch-21*hop;
            int key;
            if(hop>.08f) key=4+Frame(Fract(t*5.3f),4);
            else if(hop>0||beat>.05f&&beat<.23f||beat>6.47f&&beat<6.61f)key=3;
            else {
                float peck=Wrap(beat+1.25f,3.92f);
                key=peck<.36f?1:peck<.5f?2:peck<.94f?1:0;
            }
            d.Push(x,y,away?-1:1,1);
            if(hop>.08f)d.Push(0,-4.5f);
            PaintCel(Sill[key],Ink.White);
            if(hop>.08f)d.Pop();
            d.Pop();
        }
    }
}
