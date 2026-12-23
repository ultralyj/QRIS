using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int CampInk=Art.Id("InkYangCamp"),PineInk=Art.Id("InkYangPines");
        static readonly int[] PineFeet={194,540,1024,1450};

        // Rectangles are registration data in the two transparent prop sheets.
        // The complete outline, including guylines and tripod feet, is retained.
        void YangProp(int image,int l,int top,int r,int bottom,float pegX,float pegY,
            float x,float y,float scale,Ink tint)
        {
            d.Image(image,x+(l-pegX)*scale,y+(top-pegY)*scale,
                (r-l)*scale,(bottom-top)*scale,l/1254f,top/1254f,r/1254f,bottom/1254f,tint);
        }

        void AuroraCamp()
        {
            float touch=Smooth(1.87f,2.73f,p.ending);
            float fire=.68f+.094f*Sin(4.19f*t)+.055f*Sin(9.93f*t+.5f);
            Ink flame=0xffb55b,iceGlow=0x89edce;
            d.Glow(243,1,214,11,Deep.Alpha(.78f));
            d.Glow(220,-67,175,135,flame.Alpha(.37f*fire));
            YangProp(CampInk,0,0,825,606,397,527,279,0,.319f,Ink.White);
            d.Glow(228,-64,65,89,flame.Alpha(.48f*fire));
            d.Glow(206,-6,89,15,flame.Alpha(.48f*fire));
            d.Glow(311,-83,90,65,iceGlow.Alpha(.14f+.1f*touch));
            YangProp(CampInk,660,627,1254,1254,946,1178,208,0,.088f,Ink.White);
            d.Glow(138,-10,97,66,flame.Alpha(fire*.44f));
            YangProp(CampInk,0,627,660,1254,339,1198,146,0,.131f,Ink.White);
            d.Glow(128,-47,45,62,flame.Alpha(fire));
            d.Glow(128,-47,11,18,Cream.Alpha(fire));
            // A pencil star on their map catches the same colour as the lights.
            d.Glow(156,-37,17,iceGlow.Alpha(.25f+.45f*touch));
            Star(156,-37,2.1f*touch,Porcelain);
            YangSteam((168,-44),1.01f,.83f);

            d.Glow(-163,0,49,6,Deep.Alpha(.67f));
            YangProp(CampInk,825,0,1254,606,982,592,-163,0,.169f,Ink.White);
            float reflection=.31f+.19f*Sin(t*1.54f)+.26f*touch;
            d.Glow(-172,-86,15,iceGlow.Alpha(reflection));
            d.Glow(-10,-63,142,133,Porcelain.Alpha(.13f+.1f*touch));
        }

        void SnowPine(float x,float y,float size,Ink color,int seed)
        {
            bool far=x!=0||y!=0;
            int k=Frame(Hash(seed),4);
            float lean=(.005f+.003f*Sin(t*.85f+seed))*Sin(t*.73f+seed*.1f);
            float scale=(far?.384f:.453f)*size;
            Ink tint=far?Ink.White.To(color,.33f).Alpha(.64f):Ink.White;
            d.At(x,y,scale,lean);
            if(!far) {
                d.Glow(0,0,197,24,Deep.Alpha(.56f));
                d.Wash(0,0,139,10,((Ink)0xa8d6d8).Alpha(.63f),6+k);
            }
            // A bent bough and the next tree interlock across the central
            // gutter. Both rows share one transform and contiguous texture UVs.
            for(int j=0;j<2;j++) {
                float part=j==0?844:779;
                float l=k==0?0:k==1?404:k==2?part:1242;
                float r=k==0?404:k==1?part:k==2?1242:1672;
                float a=j==0?0:502,b=j==0?502:908;
                d.Image(PineInk,l-PineFeet[k],a-857,r-l,b-a,l/1672,a/941,r/1672,b/941,tint);
            }
            if(!far&&p!=null&&!p.book.quiet) {
                for(int i=0;i<9;i++) {
                    int n=seed+i*183;
                    float u=Fract(.24f*t+Hash(n+1));
                    float px=Range(n,-156,136)+u*33+Sin(t*1.9f+i)*8;
                    float py=Range(n+2,-628,-142)+u*91;
                    d.Dot(px,py,Range(n+3,.9f,3.45f),Porcelain.Alpha(.62f*Bell(u)),7);
                }
            }
            d.Pop();
        }
    }
}
