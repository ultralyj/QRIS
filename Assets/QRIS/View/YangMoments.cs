using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        static int YangExposure(float start,float interval,float seconds,int last=7) =>
            (int)Clamp(Floor((seconds-start)/interval),0,last);

        static Cel YangScene(int chapter,float sec,ref int side)
        {
            switch(chapter) {
                case 1:
                    return YangBow[YangExposure(1.26f,.127f,sec,5)];
                case 2:
                    // A nod to LLQ, then meet the camera just before the shutter.
                    side=sec<2.85f?-1:1;
                    return YangRest[sec<1.23f?0:sec<1.49f?2:sec<1.69f?3:sec<1.79f?2:
                        sec<1.92f?0:sec<2.09f?6:sec<3.01f?7:sec<3.19f?6:1];
                case 3:
                    return YangSupper[SupperExposure(sec,false)];
                case 4:
                    if(sec<1.08f)return YangRest[0];
                    if(sec<1.43f)return YangRest[Abs(sec-1.25f)<.076f?7:6];
                    return YangRest[sec>2.15f&&sec<2.69f?4:0];
                case 5:
                    return YangRain[YangExposure(.86f,.116f,sec)];
                case 6:
                    // He settles on one knee before he lifts the lid.
                    return sec<.24f?YangRest[0]:YangOffer[
                        sec<.49f?0:sec<.71f?1:sec<.89f?2:sec<1.09f?3:
                        sec<1.48f?4:sec<1.76f?5:sec<2.04f?6:7];
                case 8:
                    return YangThermos[sec<1.02f?0:sec<1.19f?1:sec<1.34f?2:
                        sec<1.58f?3:sec<1.77f?4:sec<2.14f?5:sec<2.39f?4:
                        sec<2.81f?6:7];
                default:
                    return YangRest[0];
            }
        }

        // The two bowls travel on different beats. LLQ blows before she sips.
        static int SupperExposure(float sec,bool lian)
        {
            float u=sec-(lian?.092f:0);
            if(u<1.49f)return YangExposure(.47f,.24f,u,3);
            if(lian)u+=.32f;
            return u<2.29f?4:u<2.59f?5:u<2.91f?6:u<3.37f?7:u<3.65f?6:u<3.89f?5:4;
        }

        bool YangMoment(Passage a)
        {
            float sec=a.ending;
            if(sec<=0)return false;
            Cel key;
            switch(a.index) {
                case 1:
                    key=LianTouch[YangExposure(1.26f,.135f,sec,4)];
                    break;
                case 2:
                    key=LianSky[sec<1.83f?0:sec<2?1:sec<3?2:sec<3.2f?1:0];
                    break;
                case 3:
                    key=LianSupper[SupperExposure(sec,true)];
                    break;
                case 5:
                    key=LianFlowers[sec<1.35f?0:sec<1.56f?1:sec<1.74f?2:
                        sec<2.12f?3:sec<2.67f?4:sec<2.99f?5:sec<3.56f?6:7];
                    break;
                case 6:
                    key=LianReply[sec<.74f?0:sec<1.31f?1:sec<1.86f?2:sec<2.47f?3:
                        sec<2.96f?4:sec<3.21f?5:6];
                    break;
                case 8:
                    if(sec<1.19f)key=LianSky[0];
                    else if(sec<2.47f) {
                        int frame=sec<1.86f?YangExposure(1.21f,.137f,sec,4):
                            YangExposure(0,.098f,2.49f-sec,4);
                        key=LianTouch[frame];
                    } else key=LianSky[4+YangExposure(2.51f,.18f,sec,3)];
                    break;
                default:return false;
            }
            float wet=d.wet;d.wet=.34f;
            d.At(a.x,a.y);
            if(a.floor!=null)Sole(a,a.x,a.y,1,4,14,a.index==3?Smooth(.8f,.52f,sec):1);
            if(a.level.Dark)d.Glow(0,-53,73,126,((Ink)0xffdb8c).Alpha(.21f+.044f*Sin(t*2)));
            float weight=Sin(a.time*2.11f-.53f)+.27f*Sin(a.time*3.78f);
            float ease=a.index==1||a.index==8?.35f:1;
            float lean=a.index==1?.0086f*Smooth(1.86f,2.2f,sec):
                a.index==2?.039f*Bump(1.99f,2.39f,2.72f,3.13f,sec):0;
            d.Push(0,0,1,1+weight*.0039f*ease,weight*.0067f*ease+lean);
            PaintCel(key,Ink.White);
            if(a.index==3)YangSoup(key,true);
            d.Pop();d.Pop();d.wet=wet;
            return true;
        }

        // The positions below are measured on complete paintings. Fine moving
        // accents stay registered to the painted rim as each object is lifted.
        void YangSteam(V rim,float size,float opacity)
        {
            d.At(rim.x,rim.y,size,0,opacity);
            for(int j=0;j<2;j++) {
                float u=Fract(j*.52f+t*.63f),x=Sin(t*2.4f+u*4.7f)*1.23f;
                V a=(x-1.6f+3*j,-8*u);
                d.Brush(a,a+(V)(-4,-3),a+(V)(5,-6),a+(V)(x,-12),
                    .4f,1.31f,.08f,Cream.Alpha(Bell(u)*.72f),Cream.Alpha(0),11);
            }
            d.Pop();
        }
        static readonly V[] HisRims={(271,266),(283,226),(254,206),(231,177),(216,165)};
        static readonly V[] HerRims={(259,249),(260,210),(237,173),(216,167),(212,160)};
        void YangSoup(Cel key,bool lian)
        {
            if(key.slot<3)return;
            V p=(lian?HerRims:HisRims)[key.slot-3];
            YangSteam(key.Point(p.x,p.y),1,key.slot>=6?.5f:1);
        }
        void YangWarmth(Cel key)
        {
            V rim=key.slot==4?key.Point(248,152):key.slot==5?key.Point(231,162):
                key.slot==6?key.Point(246,145):key.Point(251,145);
            YangSteam(rim,.69f,.83f);
        }
        void YangRing(Cel key,float sec)
        {
            V tip=key.slot==6?key.Point(287,213):key.Point(315,185);
            float open=Smooth(1.82f,2.07f,sec);
            float flare=.24f+.62f*Bump(1.91f,2.1f,2.16f,2.65f,sec)+.14f*Cos(5.8f*sec);
            d.Fade(open);d.Glow(tip.x,tip.y,31+13*flare,Butter.Alpha(.74f*flare));
            d.Ring(tip.x,tip.y+1.2f,1.44f,.58f,Gold,17);
            Star(tip.x,tip.y,2.3f+7*flare,Cream);
            d.Pop();
        }
    }
}
