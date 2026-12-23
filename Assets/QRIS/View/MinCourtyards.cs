using System.Collections.Generic;
using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public static partial class Art
    {
        static partial void AddMin(List<string> names)
        {
            names.AddRange(new[] {
                "InkMinBougainvillea", "InkMinCrapeMyrtle", "InkMinFlowerGate",
                "InkMinLaneGate", "InkMinMoonGate", "InkMinRoofLane", "InkMinShellHouse",
                "InkMinFlowerStall"
            });
        }
    }

    public sealed partial class Painter
    {
        static readonly int MinBracts = Art.Id("InkMinBougainvillea");
        static readonly int MinMyrtle = Art.Id("InkMinCrapeMyrtle");
        static readonly int MinGate = Art.Id("InkMinFlowerGate");
        static readonly int MinLaneGate = Art.Id("InkMinLaneGate");
        static readonly int MinMoon = Art.Id("InkMinMoonGate");
        static readonly int MinRoofs = Art.Id("InkMinRoofLane");
        static readonly int MinShells = Art.Id("InkMinShellHouse");
        static readonly int MinStall = Art.Id("InkMinFlowerStall");

        partial void FlowerPort()
        {
            // The narrow street beyond the walk has alternating enclosed and open courts.
            // The last courtyard opens onto the original painted rooftops and twin pagodas.
            MinCourt(1470,770,840,false,true);
            MinCourt(3080,766,635,true,false);
            MinCourt(4600,719,744,false,false);
            MinCourt(6375,753,880,true,true);
            MinCourt(8150,815,930,false,true);
            MinCourt(9350,780,585,true,false);

            // The market is on the walking plane. Bury the feet a few units in the ledge.
            if(Seen(3625,220)) {
                d.Picture(MinShells,3486,391-145,358,179,.89f);
                d.Picture(MinStall,3507,391-175,186,186);
            }
            if(Seen(1190,112)) d.Picture(MinStall,1093,670-177,191,191,.97f);
            if(!p.book.quiet) MinDrizzle(false);
        }

        void MinCourt(float at,float baseY,float width,bool shell,bool grove)
        {
            float x=Lerp(at,p.camX,.36f);
            if(!Seen(x,width*.81f)) return;
            float height=width*(shell?.5f:.44f);
            // The far lane sits below the walking courts. Its fixed elevation
            // plus parallax keeps whole rooflines visible on the high route.
            float y=baseY+(p.camY-115)*.83f;
            if(grove) {
                float w=width*.56f;
                d.At(x-width*.33f,y-height*.13f,1,0,.43f);
                MinTree(MinMyrtle,w,.72f,at);
                d.Pop();
            }
            d.Picture(shell?MinShells:MinRoofs,x-width*.5f,y-height,width,height,.49f);
        }

        partial void FlowerProp(Prop a)
        {
            d.At(a.x,a.y,a.s);
            switch(a.kind) {
                case Feature.Blossoms:
                    bool pale=a.x==2350 || a.x==5300 || a.x>10000;
                    float width=a.x>10000?593:650;
                    MinTree(pale?MinMyrtle:MinBracts,width,pale?.72f:.18f,a.x);
                    if(!p.book.quiet) MinLoosePetals(width,pale,a.x);
                    break;
                case Feature.Arch:
                    MinPassage(a);
                    break;
                case Feature.MoonDoor:
                    // Align the sill with the foot line. Keep the actual aperture open
                    // through the couple's approach, the unfolding parasol and the push-in.
                    d.Picture(MinMoon,-481,-576,962,641);
                    if(!p.book.quiet) {
                        MinEaveDrop(-446,-334,120,.72f,1.3f);
                        MinEaveDrop(434,-308,97,.8f,3.6f);
                    }
                    break;
            }
            d.Pop();
        }

        void MinPassage(Prop a)
        {
            if(a.bit==1) {
                // The first flower stands forty world units east of its prop.
                d.Push(40/a.s,0);
                d.Picture(MinGate,-212,-412,424,424);
                MinFlowerThread(-107,-246,(int)a.x,(p.flags&a.bit)!=0);
                if(!p.book.quiet) {
                    MinEaveDrop(-185,-308,308,.92f,.21f);
                    MinEaveDrop(188,-297,297,.74f,.63f);
                }
                d.Pop();
            } else {
                // The segmental arch is off-centre in the broken wall.
                d.Picture(MinLaneGate,-273,-369,610,407);
                if(!p.book.quiet) {
                    MinEaveDrop(-84,-215,215,.86f,.48f);
                    MinEaveDrop(69,-222,222,.71f,.14f);
                }
            }
        }

        // Flex increases outwards from the trunk. A shared ordinate at each cut
        // keeps the painted leaf and twig contours continuous through the breeze.
        void MinTree(int image,float width,float root,float seed)
        {
            float h=width*(2f/3);
            float ground=-h*.988f;
            if(p.book.quiet) {
                d.Picture(image,-width*root,ground,width,h);
                return;
            }
            float phase=t*.86f+seed*.009f;
            d.At(0,0,1,.0029f*Sin(phase));
            const int strips=12;
            float w=width/strips;
            float bend=Flex(0);
            for(int i=0;i<strips;i++) {
                float u=(float)i/strips, v=(i+1f)/strips;
                float next=Flex(v);
                d.Grade((u-root)*width,bend,(next-bend)/w,1);
                d.Image(image,0,ground,w,h,u,0,v,1,Ink.White);
                d.Pop();
                bend=next;
            }
            d.Pop();

            float Flex(float u)
            {
                float distance=u-root;
                return width*distance*distance*(.013f*Sin(phase-2.7f*distance)
                    +.006f*Sin(phase*1.73f+4.2f*distance));
            }
        }

        void MinFlowerThread(float x,float y,int seed,bool gathered)
        {
            float clock=p.book.quiet?0:t;
            float sway=Sin(clock*1.27f+seed)*4+Sin(clock*2.08f+seed)*1.6f;
            V a=(x,y), b=(x-.5f,y+12), c=(x+sway*.48f,y+28), tip=(x+2+sway,y+47);
            Ink fibre=0x9e795e, bud=0xffedcc;
            d.Curve(a,b,c,tip,1.22f,fibre,10);
            for(int j=1;j<=8;j++) {
                V pos=Bezier(a,b,c,tip,j/8f);
                float side=j%2==0?-1:1;
                d.Brush(pos,pos+(V)(2*side,-2),pos+(V)(3*side,1),pos+(V)(3*side,4),
                    .6f,4.1f,.3f,gathered?bud:((Ink)0xe9d8ad),bud,5);
            }
        }
    }
}
