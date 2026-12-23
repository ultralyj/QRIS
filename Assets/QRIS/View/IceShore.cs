using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int LongIce=Art.Id("InkYangFloe"), PackIce=Art.Id("InkYangIce");

        void IceShelf(float w,int n,float height)
        {
            // Each crop starts just inside the painted snow. Grade() puts its
            // top on the walkable line, including the tips of the shelf.
            bool shore=w>1600;
            int image=shore?LongIce:PackIce;
            int l,r,lip,foot;
            float depth;
            if(shore) {
                bool camp=n>0;
                l=43;r=1629;lip=camp?553:132;foot=camp?862:445;
                depth=height+(camp?252:212);
            } else {
                bool deep=height>110;
                l=deep?859:31;r=deep?1641:815;lip=153;foot=deep?796:468;
                depth=height+(deep?186:w*.19f);
                if(!deep&&w<720)(l,r)=(r,l);
            }
            // The submerged face picks up the water colour through its own
            // alpha. The transition follows the tide through each hollow.
            float u0=l/1672f,u1=r/1672f;
            float VAt(float y) => Lerp(lip,foot,y/depth)/941f;
            float below=Min(depth,height+21);
            Ink air=0xe9eced,surface=0xd9e2e4,water=((Ink)0xb5d3d9).Alpha(.94f);
            d.WashImage(image,0,0,w,height,u0,VAt(0),u1,VAt(height),air,surface);
            d.WashImage(image,0,height,w,below-height,u0,VAt(height),u1,VAt(below),surface,water);
            d.WashImage(image,0,below,w,depth-below,u0,VAt(below),u1,VAt(depth),water,((Ink)0x80adc1).Alpha(.83f));

            // A narrow reserve of snow fills the brush scallops on the cut edge.
            int steps=(int)Ceiling(w/28);
            Ink frost=0xf7f2e9, shadow=0xb7cdd5;
            for(int j=0;j<=steps;j++) {
                float x=w*j/steps;
                float rim=1.2f+Range(n+31*j,0,2.2f);
                d.Band((x,0),(x,rim),frost,shadow.Alpha(.86f),j==0);
            }
            for(int j=0;j<w/76;j++) {
                int k=n+17*j;
                float x=Range(k,3,w-42),length=Range(k+2,7,37);
                d.Taper((x,1),(x+length,1.3f),1.15f,.12f,Cream.Alpha(.83f),Cream.Alpha(.24f));
            }
        }
    }
}
