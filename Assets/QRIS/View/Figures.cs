using System;
using static System.MathF;
using static Qris.Q;

namespace Qris
{
    // All joints are positioned from the point of ground contact. The face,
    // fingers, folds, locks of hair and the flexible hems are separate strokes.
    public sealed partial class Painter
    {
        readonly Canvas2D d;
        public Painter(Canvas2D canvas){ d=canvas; }
        static readonly Ink Hair=0x172033, Shadow=0x292336, Amber=0xe98729,
            Sun=0xffbf38, Butter=0xffde74, Porcelain=0xfff0cf, Skin=0xffd3a1, Vermilion=0xd6422e;
        static readonly Ink Cream=0xfff6df, Deep=0x182637, Gold=0xdeb773;
        float t;
        void Flower(float x,float y,float size,Ink petals,Ink heart,float angle=0,int count=5)
        {
            d.At(x,y,size,angle);
            for(int j=0;j<count;j++) {
                float a=Turn*j/count;
                V p=Polar(a,1);
                d.Brush(p*.05f,p*.61f,p*.85f,p,.17f,1.06f,.08f,petals.To(heart,.31f),petals,5);
            }
            d.Dot(0,0,.22f,heart,8);d.Pop();
        }
        void Parasol(float amount,bool duo,float movement)
        {
            V grip=(27,-81),crown=(duo?31:16-5*movement,duo?-171:-153);
            ParasolAt(grip,crown,amount,duo?1:0,.58f,t);
        }
        public void Partner(float x,float y,int facing,float run,float phase,float opacity,float ending,int chapter=-1)
            => PaintYang(x,y,facing,run,phase,opacity,ending,chapter);
        void Dog(float x,float y,int dir,float speed,float sit)
            => PaintPup(x,y,dir,speed,sit);
        public void Bird(float x,float y,float s,float frame,Ink ink,bool perch=false)
        {
            d.At(x,y,s);
            if(!perch) {
                float flap=Sin(frame);
                for(int j=-1;j<=1;j+=2) {
                    float lift=-flap*12;
                    d.Brush((0,0),(6*j,lift*.84f-2),(11*j,lift-6),(17*j,lift+2),1.6f,4.3f,.08f,ink,ink,8);
                }
                d.Taper((0,3),(0,-5),3.2f,1,ink,ink);
            } else {
                d.Oval(-1,-7,11,7.4f,ink); d.Dot(7,-13,6,ink);
                d.Triangle((11,-14),(17,-12),(11,-11),Amber); d.Dot(9,-14,1,Cream);
                d.Taper((-5,-7),(-22,-5),6,1.5f,ink,ink);
                d.Brush((5,-7),(5,-2),(-8,-1),(-9,-6),1,5,1,warm,Porcelain,7);
                d.Taper((-1,-11),(-14,-8),5,.5f,warm,warm);
            }
            d.Pop();
        }
        static readonly Ink warm=0xe89045;
        public void Kite(float x,float y,float scale,float r,float tail,bool flip=false)
        {
            d.Push(x,y,scale*(flip?-1:1),scale,r);
            if(tail>0)for(int j=0;j<2;j++) {
                float a=t*3+j*1.22f, b=j==0?1:.77f, s=tail*b;
                V mid=(-20-s*.53f,Sin(a)*8+8*s/100);
                V end=(-20-s,(19+Cos(a*1.06f)*10)*s/100);
                Ink tint=j==0?Vermilion:0xee7e45;
                d.Brush((-11,4),(-28,-4),mid+(V)(s*.2f,10*Sin(a-2)),mid,1.6f,4.3f,2,tint,tint.Alpha(.82f));
                d.Brush(mid,mid+(V)(-s*.2f,-10*Sin(a-2)),end+(V)(s*.37f,12*Sin(a)),end,
                    2,4,.08f,tint.Alpha(.82f),tint.Alpha(.28f));
            }
            d.Triangle((21,-2),(-3,-5),(-14,6),0xd0342c);
            d.Triangle((13,-2),(-17,-16),(-4,1),0xf16837);
            d.Triangle((17,-1),(-4,1),(-13,18),0xe24729);
            d.Triangle((3,-.7f),(-18,-5),(-7,3),0xa52c2a);
            d.Triangle((2,1),(-10,3),(-18,11),0xbb2c25);
            d.Line(-3,1,13,-2,.64f,0xffcc8e);
            d.Line(-17,-16,-4,1,.45f,0xe94a27);
            d.Pop();
        }
    }
}
