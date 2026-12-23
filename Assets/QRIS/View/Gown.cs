using static System.MathF;
using static Qris.Q;
namespace Qris
{
    public sealed partial class Painter
    {
        void Blouse(Passage p,Gesture beat,float breath)
        {
            float y=-37.48f+breath;
            d.Silk((-5.52f,y),(-14,-34),(-10.62f,-19),(-9.1f,-13.47f),
                (5.63f,y+.5f),(16.3f,-24.72f),(10.82f,-23),(10.38f,-13.47f),0xad6528,0xffc553,27);
            d.Silk((4.1f,y),(11.3f,-29.3f),(14.21f,-26.67f),(10.11f,-21.4f),
                    (5.66f,y-.08f),(14.4f,-28.37f),(14.1f,-25.14f),(10.11f,-21.4f),Honey,Lemon,21);
            for(int j=0;j<7;j++) {
                float v=j/6f;
                float x=-7+14*v;
                d.Brush((x*.93f,y+1.4f),(x+3,-29),(x+4.5f-v,-19),(x+Sin(j*.97f),-13),
                    .27f,Range(478+j,1.31f,6.27f),.23f,
                    (j%2==1?Milk:Ochre).Alpha(.54f),(j%2==1?Lemon:Sienna).Alpha(.67f),19);
            }
            d.Silk((-8.96f,-14),(-10.49f,-10),(-11.3f,-7.06f),(-12.71f,-4.35f),
                   (10.49f,-13.27f),(10.85f,-10.05f),(11.66f,-7.36f),(12.29f,-3.43f),
                   0xb96d25,0xffc862,15);
            for(int i=0;i<5;i++) {
                float x=-7+4*i;
                d.Brush((x,-14), (x-1,-11),(x+1,-8),(x*1.34f,-4.23f),
                    .2f,3.71f,.23f,Ochre.Alpha(.67f),Lemon.Alpha(.54f),9);
            }
            d.Curve((-12.63f,-4.63f),(-8,-3.34f),(3,-4.71f),(12.26f,-3.47f),.36f,Sienna.Alpha(.72f),17);
            d.Brush((-8,y+.68f),(-5,y-3.44f),(1,y-2.28f),(6.4f,y+.65f),2.81f,2.34f,.42f,Ochre,Gold,16);
            d.Brush((-6,y-1.41f),(0,y-2.4f),(3.17f,y-.21f),(5.64f,y+1),.4f,1.21f,.08f,Lemon,Milk,14);
        }
        void Sash(Passage p)
        {
            float flow=p.drape.drag;
            d.Brush((-9.44f,-13.7f),(-3,-12.81f),(5,-13.14f),(10.82f,-13.67f),1.28f,2.18f,1.24f,Rust,Vermilion,16);
            d.Brush((-8.81f,-13.75f),(-3,-13.22f),(6,-13.92f),(9.97f,-13.64f),.16f,.63f,.15f,Rust,Peach,15);
            V knot=(7.48f,-13.74f);
            for(int i=-1;i<=1;i+=2) {
                float wave=Sin(t*4.61f+1.02f*i);
                V tip=(9-61*flow+2.53f*wave+3*i,5-14*flow-9*p.drape.billow+3*Cos(t*4+i)+i*3);
                V centre=(8-29*flow+2*i,-4+1.37f*wave-i*1.4f-7*flow);
                d.Brush(knot,knot+(V)(5,-6),knot+(V)(-5*i,1.39f),knot,1.15f,1.23f,1,Vermilion,Rust,9);
                d.Brush(knot,knot+(V)(i*2.36f,5),centre+(V)(3+8*flow,-2+4*flow),centre,1.38f,.96f,1.11f,Rust,Vermilion,12);
                d.Brush(centre,centre+(V)(-3-8*flow,2-4*flow),tip+(V)(4,-6-3.81f*wave),tip,1.11f,1.32f,.19f,Vermilion,Rust.Alpha(.87f),16);
            }
            d.Dot(knot.x,knot.y,1.01f,Gold,12);
        }
        void Sleeve(Passage p,Gesture beat,bool far,float hip,float lean,float pulse)
        {
            float swing=Cos(p.stride+.71f)*(far?-1:1);
            float run=p.drape.wrists,air=p.drape.rise;
            V start=(far?2.74f:-3.28f,-33.19f+.84f*Sin(t*2.13f));
            float trail=(far?5.96f:-1.14f)+1.36f*Sin(t*2.23f+.36f)-p.drape.lag*13;
            V wrist=start+(V)(trail,30.53f);
            float upper=-.56f+.92f*swing;
            float fore=upper+1.58f+.34f*swing-.14f*Sin(p.stride+.77f);
            V runner=start+(V)(Sin(upper)*16.11f+Sin(fore)*14.87f,Cos(upper)*16.11f+Cos(fore)*14.87f);
            wrist=Mix(wrist,runner,run);
            float rise=Smooth(.77f,-.62f,p.fall);
            wrist=Mix(wrist,far?(V)(29-5*rise,-24-27*rise):(-33+6*rise,-25+13*rise),air);
            wrist=Mix(wrist,far?(V)(27,-48.5f+Sin(t*3)*2.9f):(-34,-32-5*Sin(t*2.8f)),p.glide);
            wrist=Mix(wrist,far?(V)(29,-46):(-15,-8),pulse);
            wrist=Mix(wrist,far?(V)(10+12*Sin(t*3),-60):(-21,-11+6*Cos(t*3)),p.wet);
            V grip=Rotate((23,-81-hip-(far?11:0)),-lean);
            wrist=Mix(wrist,grip,p.umbrella);
            wrist=Mix(wrist,far?(V)(27,-31):(19,-13),beat.kiss);
            wrist=Mix(wrist,far?(V)(29,-50):(-6,-5),beat.photo);
            wrist=Mix(wrist,far?(V)(22,-14):(11,-28),beat.kneel);
            wrist=Mix(wrist,far?(V)(26,-18):(15,-18),beat.flower);
            wrist=Mix(wrist,far?(V)(29,-19):(21,-19-beat.sip*14),beat.seat);
            float touch=far?0:p.drape.glasses;
            wrist=Mix(wrist,(11,-45.6f),touch);
            V delta=wrist-start;
            if(delta.Length>31.1f)wrist=start+delta.Unit*31.1f;
            delta=wrist-start;
            float bend=Sqrt(Max(.12f,Sq(15.65f)-Sq(delta.Length*.5f)));
            V normal=delta.Unit.Perp;
            V elbow=Mix(start,wrist,.522f)+normal*bend;
            elbow=Mix(elbow,Mix(start,wrist,.51f)+(V)(-2,Max(4.23f,bend*.85f)),air*(far?.42f:1));
            elbow=Mix(elbow,(12.4f,-26),touch);
            V cuff=(wrist-elbow).Unit;
            V hand=Mix(cuff,(-.67f,-.76f),touch).Unit;
            V end=wrist+hand*8.3f;
            Ink flesh=far?(Ink)0xe7a176:0xf6c09f;
            d.At(wrist.x,wrist.y,1,Atan2(-hand.x,hand.y));
            float close=Sat(Max(touch,Max(run*(1-air),p.umbrella)));
            d.Silk((-1.74f,-2),(-1.28f,1),(-2.74f,2),(-1.49f,4.65f),
                   (1.81f,-2),(1.89f,1),(2.29f,2.47f),(1.61f,4.57f),flesh,Peach,12);
            for(int j=0;j<4;j++) {
                float x=-1.43f+j*.86f,h=(3.88f-.54f*Abs(j-1.37f))*(1-.64f*close);
                d.Brush((x,3.16f),(x+.11f,4),(x+.81f,4.28f+.6f*h),(x+.67f+close,4.62f+h),
                     1.04f,1.09f,.42f,flesh,flesh.To(Peach,.83f),9);
            }
            d.Brush((1.38f,1.77f),(2.11f,2.88f),(3.36f,3),(2.62f,5.11f),1.43f,1.79f,.47f,flesh,Peach,9);
            d.Pop();
            Ink shade=far?(Ink)0xa25324:0xb56c26,baseDye=far?(Ink)0xc57932:0xefaa37;
            Ink light=far?(Ink)0xf5af52:0xffda87;
            // One continuous balloon sleeve from the round shoulder to the
            // gathered cuff, including folds that wrap around the forearm.
            var path=new Bend(start,Mix(elbow,Mix(start,wrist,.52f),.31f),wrist,.79f);
            for(int k=0;k<8;k++) {
                float u0=k/8f,u1=(k+1)/8f;
                for(int j=0;j<=35;j++) {
                    float u=j/35f;
                    float v=-.152f+u*1.15f;
                    V mid=path.Point(v);
                    V norm=path.Normal(v);
                    float r=5.28f*Sqrt(Max(.001f,1-Sq(Sat(-v/.152f))))+1.71f*Smooth(.18f,.82f,v)+
                        1.32f*Bell((v-.57f)/.4f)-4.54f*Smooth(.84f,1,v);
                    float wrinkle=Sin(v*6.27f+1.2f)*(.97f+.54f*Sin(t*2.9f))*Bell(u);
                    mid+=(V)(0,Min(3,r)*Bell(u)*.82f);
                    V a=mid+norm*((u0*2-1)*r+wrinkle*Bell(u0));
                    V b=mid+norm*((u1*2-1)*r+wrinkle*Bell(u1));
                    Ink dye=baseDye.To(shade,.1f+.18f*Bell(v)+.3f*Smooth(.69f,.93f,u));
                    float bright=Hash(k+712)*(.62f+.38f*Cos((v+u0)*7.6f));
                    float dark=Hash(k+211)*Bell(u);
                    Ink ca=dye.To(shade,dark*.51f);
                    Ink cb=dye.To(light,.12f+.74f*bright);
                    if(k==7)cb=cb.To(Milk,.45f);
                    d.Band(a,b,ca,cb,j==0);
                }
            }
            d.Brush(start+(V)(-3,-2),Mix(start,elbow,.71f),Mix(elbow,wrist,.3f),wrist-cuff*3,
                .57f,1.79f,.21f,light.Alpha(.61f),light.Alpha(.43f),22);
            d.Brush(wrist-cuff.Perp*2.73f,wrist+(V)(.1f,.78f),wrist-cuff*.57f,wrist+cuff.Perp*2.67f,
                1.9f,2.12f,1.42f,shade,baseDye,11);
            if(beat.seat>.01f&&!far)SupperBowl(wrist+cuff*4,beat.seat,true,beat.sip);
        }
        void Skirt(Passage p,Gesture beat,float lean)
        {
            var cloth=p.drape;
            float air=p.drape.rise,flow=cloth.drag,fall=cloth.billow;
            float seat=beat.seat;
            float stride=p.run*(1-air);
            float swell=Sin(p.stride*2+1.39f)*stride;
            float knee=Max(knees[0].x,knees[1].x);
            float front=Max(13.52f+4.2f*stride+8.23f*air-10*p.glide,
                Max(knee+6,Max(ankles[0].x,ankles[1].x)*.71f+5.47f));
            float trail=20.74f+23*flow+15*p.glide+2.28f*air;
            V waist=Rotate((0,-15.8f),lean);
            V left=(-trail+2.4f*Sin(3.6f*t),34-15*flow-9*fall-13*p.glide-7*air+4.15f*swell);
            V right=(front,35-stride*3.31f-air*(9+6*Smooth(.9f,-1,p.fall))+3.3f*swell+2.7f*fall);
            left=Mix(left,(-27+2*Sin(t*4),35),p.wet);
            right=Mix(right,(Max(19,knee+5),35),p.wet);
            left=Mix(left,(6,25),seat);right=Mix(right,(42,23),seat);
            float bulge=Max(0,knee-9)+4.6f*air;
            V a=waist+(V)(-8.68f,-.65f),b=waist+(V)(8.8f,-.65f);
            V al=a+(V)(-3,19),ar=b+(V)(.53f*bulge,14-10*seat);
            V bl=Mix(a,left,.53f)+(V)(4,-6+7*seat),br=Mix(b,right,.75f)+(V)(3+.49f*bulge,-1-9*seat);
            float flutter=Cos(t*4.41f)*3.41f+1.78f*swell;
            d.Silk(a,al,bl,left,b,ar,br,right,0xbba3a1,Milk,17);
            d.Silk(left,left+(V)(13,3+flutter),right+(V)(-9,3),right,
                left,left+(V)(16,8+flutter),right+(V)(-10,4.33f),right,0xc7ac9b,0xceab85,17);
            // A few broad overlapping silk panels. The first floats almost
            // horizontally in a gust. The last one rests on the leading knee.
            for(int j=0;j<16;j++) {
                float u=j/16f,v=u+1/16f;
                V c0=Bezier(left,left+(V)(14,8+flutter),right+(V)(-10,5),right,u);
                V c1=Bezier(left,left+(V)(14,8+flutter),right+(V)(-10,5),right,v);
                float fold=Sin(t*4.73f+j*.55f)*.81f;
                V c2=Mix(bl,br,u)+(V)(-.4f+fold,0),c3=Mix(bl,br,v)+(V)(.3f+fold,0);
                Ink fill=((Ink)0x827993).To(0xf3d4bb,Smooth(0,.87f,u)).To(0xffeed6,.22f+Hash(j+98)*.32f);
                d.Silk(Mix(a,b,u),Mix(al,ar,u),c2,c0+(V)(-.4f,fold),
                    Mix(a,b,v),Mix(al,ar,v),c3,c1+(V)(.4f,-fold),
                    fill.Alpha(.95f),Cream.Alpha(.96f),14);
                if(j%3==2)d.Brush(Mix(a,b,u),Mix(al,ar,u),c2,c0,.11f,1.07f,.13f,
                    Sienna.Alpha(.32f),Sienna.Alpha(.09f),12);
            }
            V leaf=left+(V)(-.91f-6*flow,-4+flutter);
            d.Silk(a,al,bl+(V)(-4,0),leaf,(0,-9),al+(V)(0,4),bl+(V)(6,14),leaf,
                ((Ink)0x9f8ea1).Alpha(.71f),Cream.Alpha(.42f),14);
            d.Brush(leaf,left+(V)(8,2),right+(V)(-16,3),right,.1f,.83f,.09f,Milk,Milk,18);
        }
    }
}
