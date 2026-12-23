using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int WhaleInk=Art.Id("InkYangWhale"), ShoalInk=Art.Id("InkYangShoal"),
            GardenInk=Art.Id("InkYangGarden");
        // Vertical registration of the rostrum, measured within each exposure.
        static readonly int[] WhaleNose={64,70,66,68,61,60,54,50};

        void SwimmerFrame(int image,int frame,float x,float y,float w,float h,Ink tint)
        {
            float u=(frame%2)*.5f,v=(frame/2)*.25f;
            d.Image(image,x,y,w,h,u,v,u+.5f,v+.25f,tint);
        }

        void OpenWaterLife()
        {
            // One crossing of the whole chapter. Both ends of the cycle lie
            // beyond the playable shore, even with the widest camera.
            float nose=-1600+Wrap(3920+t*48,15800);
            if(Seen(nose,590)) {
                int frame=(int)(t*3.6f)%8;
                float y=1275+86*Smooth(4400,6500,nose)+27*Sin(t*.13f);
                d.At(nose,y,.68f,.027f*Cos(t*.13f));
                SwimmerFrame(WhaleInk,frame,-793,-WhaleNose[frame],836,235.25f,
                    ((Ink)0xb8dce1).Alpha(.87f));
                d.Pop();
            }

            for(int group=0;group<10;group++) {
                int seed=group*71+112;
                int face=group%3==1?-1:1;
                float x=-1300+Wrap(1124+group*1390+face*t*Range(seed,34,63),13900);
                if(!Seen(x,290))continue;
                bool charFish=group%4==2;
                float y=Range(seed+1,883,1435)+17*Sin(t*.43f+group);
                int count=3+group%4;
                for(int j=0;j<count;j++) {
                    int k=seed+17*j;
                    float px=x-face*(j*42+Range(k,-12,12));
                    float py=y+Range(k+1,-38,38)+5*Sin(t*1.21f+j);
                    float w=Range(k+2,35,73),h=w*235.25f/836;
                    int phase=(int)(4.3f*t+j+.7f*group)%4+(charFish?4:0);
                    d.Push(px,py,face,1,face*.045f*Cos(t+j));
                    SwimmerFrame(ShoalInk,phase,-w*.5f,-h*.5f,w,h,
                        ((Ink)(charFish?0xc6d7cf:0xa9d2da)).Alpha(.75f));
                    d.Pop();
                }
            }
        }

        // The low rocks occupy particular coves, leaving open water at the stars.
        // x, quadrant of the plate, and scale in world units per source pixel.
        static readonly (int x,int cell,float size)[] ArcticGardens={
            (1480,1,.29f),(2080,0,.34f),(2770,3,.55f),(3055,2,.38f),
            (4170,1,.42f),(4660,0,.23f),(5475,3,.32f),(6350,2,.38f),
            (6590,1,.26f),(7255,0,.41f),(7930,3,.38f),(8830,2,.31f),
            (9480,1,.44f)
        };
        static readonly (int x,int y)[] GardenRoots={
            (329,558),(899,595),(322,1192),(982,1197)
        };

        static float SiltHeight(float x) => 1805+6*Sin(x*.0036f)+5*Cos(x*.0081f);

        void ArcticSeabed()
        {
            if(bottom<1410)return;
            foreach(var (x,cell,size) in ArcticGardens) {
                if(!Seen(x,215))continue;
                int l=cell%2*627,upper=cell/2*627;
                var root=GardenRoots[cell];
                float baseY=SiltHeight(x);
                float sway=(cell%2==1?.026f:.004f)*Sin(.71f*t+x*.011f);
                d.At(x,baseY,size,sway);
                YangProp(GardenInk,l,upper,l+627,upper+627,root.x,root.y,0,0,1,
                    ((Ink)0xa0c8ce).Alpha(.92f));
                d.Pop();
            }

            // A diffuse veil buries the bases of the stones. The distant rock
            // and unbroken paper texture remain visible through the sediment.
            int first=(int)Floor(left/30)-1,last=(int)Ceiling(right/30)+1;
            Ink silt=0x142e40;
            for(int j=first;j<=last;j++) {
                float x=j*30,ground=SiltHeight(x);
                d.Band((x,ground-10),(x,ground+34),silt.Alpha(0),silt.Alpha(.81f),j==first);
            }
            for(int j=first;j<=last;j++) {
                float x=j*30;
                d.Band((x,SiltHeight(x)+34),(x,2190),silt.Alpha(.81f),((Ink)0x0b2133).Alpha(.83f),j==first);
            }
        }
    }
}
