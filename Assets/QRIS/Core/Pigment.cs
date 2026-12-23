using System;
using static Qris.Q;
using static System.MathF;

namespace Qris
{
    // A deterministic, wrapping, four-channel brush: big pigment pools, dry
    // edges, fine grain and cotton fibres. Generated once on both platforms.
    public static class Pigment
    {
        static float Value(float x,float y, int n, int s)
        {
            x*=n; y*=n;
            int x0=(int)x,y0=(int)y, x1=(x0+1)%n, y1=(y0+1)%n;
            float u=Ease(x-x0),v=Ease(y-y0);
            x0%=n; y0%=n;
            return Lerp(Lerp(Hash(s+x0+y0*n),Hash(s+x1+y0*n),u),
                        Lerp(Hash(s+x0+y1*n),Hash(s+x1+y1*n),u),v);
        }
        static byte Byte(float v) => (byte)(255*Sat(v));
        public static byte[] Bake()
        {
            byte[] data=new byte[512*512*4];
            for(int y=0;y<512;y++) for(int x=0;x<512;x++) {
                float u=x/512f,v=y/512f; int i=(x+y*512)*4;
                float fine=Hash(i+17);
                float mid=Value(u,v,57,640)*.42f+Value(u,v,117,804)*.26f+
                    Value(u,v,219,1113)*.2f+fine*.12f;
                float warp=Value(u,v,9,540)*.016f+mid*.02f;
                float low=Value(u+warp,v+warp,6,113)*.40f+Value(u+warp,v,13,712)*.22f+
                    Value(u,v+warp,21,92)*.18f+Value(u,v,43,61)*.11f+mid*.09f;
                data[i]=Byte(.5f+(low-.5f)*1.92f);
                data[i+1]=Byte(.5f+(mid-.5f)*1.77f);
                data[i+2]=Byte(fine);
                data[i+3]=Byte(Value(u,v,190,53)*.6f+mid*.4f);
            }
            return data;
        }
    }
}
