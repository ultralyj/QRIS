using System;
using static System.MathF;
using static Qris.Q;
namespace Qris
{
    public sealed partial class Painter
    {
        void PropAt(Prop a)
        {
            if(s.id==1){RiverProp(a);return;}
            if(s.id==3&&a.kind!=Feature.Flat){LuoshanProp(a);return;}
            if(s.id==5){FlowerProp(a);return;}
            if(s.id==7&&a.kind==Feature.Maple){MeadowTree(a);return;}
            if(s.id==7&&a.kind==Feature.Grass){MeadowPatch(a);return;}
            d.At(a.x,a.y,a.s);
            float awake=(p.flags&a.bit)==a.bit?1:0;
            int n=(int)a.x*3;
            switch(a.kind) {
                case Feature.Beacon: if(s.id==0)HarbourLamp();else Beacon();break;
                case Feature.Cycle: if(s.id==0)HarbourBicycle();else Cycle();break;
                case Feature.Maple: Tree(0,0,1,n,leaf,true);break;
                case Feature.Arch: Portal(awake,n);break;
                case Feature.MoonDoor: MoonDoor(n);break;
                case Feature.Crane: if(s.id==0)HarbourHoist(a);else Crane();break;
                case Feature.Shrine: if(s.id==6)KyotoHouse(a);else Shrine(false);break;
                case Feature.LanternString: if(s.id==6)KyotoLanterns(a);else LanternString(n);break;
                case Feature.Shelter: if(s.id==0)StationClock();else if(s.id==4)InkShelter();else Shelter();break;
                case Feature.Suitcase: if(s.id==4)InkLuggage();else Boxes();break;
                case Feature.Rooftop: Rooftop(n,awake);break;
                case Feature.Flat: Home(n);break;
                case Feature.TrainStop: if(s.id==0)EstuaryStation();else if(s.id==4)InkStation(a);else TrainStop(a);break;
                case Feature.Gate: Orchestra(n,awake);break;
                case Feature.Blossoms: Blossoms(n);break;
                case Feature.Tea: if(s.id==6)KyotoTea();else Tea();break;
                case Feature.Grass: Grass(-245,0,490,n,59,true);break;
                case Feature.Pine: SnowPine(0,0,1,night,n);break;
                case Feature.Camp: AuroraCamp();break;
                case Feature.Camera: Camera();break;
                case Feature.Viaduct: if(s.id==4)InkViaduct(a,n);else LowClouds(n);break;
            }
            d.Pop();
        }
        void Beacon()
        {
            Ink grey=night.To(mid,.54f);
            d.Glow(0,-379,213,shine.Alpha(.74f));
            d.Taper((0,10),(0,-343),135,65,mid,Porcelain);
            for(int i=0;i<3;i++)d.Taper((0,-80-i*85),(0,-115-i*85),118-i*19,109-i*19,mid,grey);
            d.Quad((-68,0),(-34,-350),(-10,-350),(-27,0),night.Alpha(.71f));
            for(int i=0;i<5;i++){
                d.Fill(11,-35-i*66,11,21,night);
                d.Fill(13,-33-i*66,7,17,shine);
            }
            d.Fill(-56,-351,112,13,night);Fencing(-55,-350,111,32,mid,true);
            d.Fill(-32,-409,64,55,mid);
            for(int i=-1;i<2;i++)d.Fill(-7+19*i,-406,15,48,Cream);
            d.Triangle((-48,-409),(0,-453),(49,-409),night);
            d.Line(0,-431,0,-482,2,night);d.Dot(0,-478,4,shine);
            d.Triangle((0,-404),(0,-366),(1250,-448+240*Sin(t*.34f)),Cream.Alpha(.76f),Cream.Alpha(.49f),Cream.Alpha(0));
            d.Glow(14,-389,192,90,Porcelain.Alpha(.96f));
        }
        void Cycle()
        {
            Ink frame=0x369ac0;
            for(int k=-1;k<2;k+=2) {
                float x=k*38;
                d.Ring(x,-27,26,3.2f,night,32);
                d.Ring(x,-27,23,1.18f,mid,32);
                for(int j=0;j<9;j++)d.Line((x,-27),Polar(j*Turn/9,23)+(V)(x,-27),.7f,mid);
                d.Dot(x,-27,3.7f,night);
            }
            d.Line(-38,-27,-16,-56,3,frame);d.Line(-18,-56,0,-23,3,frame);
            d.Line(-38,-27,0,-23,3,frame);d.Line(38,-27,22,-74,3,frame);
            d.Curve((-10,-41),(-1,-19),(16,-23),(29,-53),4,frame);
            d.Line(-17,-58,-21,-67,3,mid);d.Oval(-22,-67,10,3,night);
            d.Ring(0,-23,7.5f,2,night,15);d.Line(-3,-23,5,-13,1.5f,night);
            d.Line(2,-13,11,-13,2.8f,night);
            d.Curve((23,-69),(21,-79),(17,-76),(10,-78),3.4f,night);
            d.Quad((29,-69),(56,-69),(52,-51),(34,-51),night.Alpha(.75f));
            d.Line(28,-69,58,-69,2.7f,night);d.Line(-61,-56,-23,-56,3,night);
            d.Line(-47,-54,-38,-27,1.9f,night);
            for(int i=0;i<4;i++)Flower(39+i*3,-73-Sin(i*2)*5,4,i%2==1?Cream:Amber,shine);
        }
        void Crane()
        {
            d.Fade(.82f);
            d.Fill(-116,-295,13,295,mid);d.Fill(-83,-295,6,295,mid);
            d.Taper((-158,-268),(228,-399),27,6,mid,night);
            d.Line(-159,-297,-103,-433,2,mid);d.Line(-103,-433,219,-403,1.5f,mid);
            d.Line(-102,-433,-102,-300,7,mid);
            d.Line(213,-396,213,-196,1.7f,mid);d.Line(221,-396,221,-196,1.7f,mid);
            d.Arc(217,-191,6,7,-PI*.3f,PI,2.8f,mid);
            for(int j=0;j<9;j++) {
                d.Line(-113,-j*31,-81,-(j+1)*31,2,mid);d.Line(-81,-j*31,-113,-(j+1)*31,2,mid);
            }
            d.Fill(-148,-290,103,50,night);
            for(int j=0;j<4;j++) d.Fill(-141+23*j,-285,17,24,Porcelain);
            d.Line(-99,-312,-200,-3,4,mid);
            d.Pop();
        }
        static readonly int RotorArt=Art.Id("InkRotor");
        void Turbine(float x,float y,float scale,float angle,Ink i,bool hero)
        {
            d.At(x,y,scale);
            WindTower(hero?98:120,angle,i,hero,false);
            d.Pop();
        }
        void TurbineAtWater(float x,float foot,float scale,float angle,Ink i,bool hero)
        {
            float bottom=hero?98:120;
            d.At(x,foot,scale);
            // Broken strokes carry the sleeve colour into the surface.
            d.Wash(0,2,57,6,i.Alpha(.46f),3);
            for(int k=0;k<7;k++) {
                float y=3+5*k,dx=Sin(k*2.6f+t*1.1f)*k*1.4f;
                float half=18-k*1.5f;
                d.Brush((dx-half,y),(dx-4,y+1),(dx+3,y-1),(dx+half,y),
                    .5f,5-k*.46f,.4f,i.Alpha(.5f-k*.053f),i.Alpha(.18f));
            }
            d.At(0,-bottom);
            WindTower(bottom,angle,i,hero,true);
            d.Pop();d.Pop();
        }
        void WindTower(float bottom,float angle,Ink i,bool hero,bool offshore)
        {
            Ink warm=i.To(0xffae78,.61f),sun=Cream.To(0xfbb17e,.23f);
            d.Taper((0,bottom),(0,-412),35,13,i,warm);
            d.Taper((5,bottom),(2,-412),23,8,warm,Cream);
            d.Taper((14,bottom),(6,-412),6,2,sun,Cream);
            d.Taper((-10,bottom),(-4,-412),4,2,i.To(night,.3f),i);
            for(int j=0;j<4;j++) {
                float at=-301+104*j,half=9+j*2;
                d.Line(-half,at,half,at,1.24f,i.Alpha(.8f));
                d.Line(0,at-1,half,at-1,.92f,sun);
            }
            if(offshore) {
                Ink damp=i.To(mid,.35f),ochre=warm.To(sun,.39f);
                d.Oval(0,bottom-26,19,2.6f,ochre);
                d.Taper((0,bottom),(0,bottom-26),39,38,damp,warm);
                d.Taper((7,bottom),(7,bottom-26),16,17,damp.To(warm,.49f),ochre);
                d.Oval(0,bottom,21,2.4f,damp);
                d.Arc(2,bottom+1,45,4.2f,.08f,PI*1.07f,1.55f,sun.Alpha(.86f));
                d.Arc(-4,bottom+2,78,6.5f,-PI*.8f,.02f,1.2f,ochre.Alpha(.81f));
            } else {
                d.Taper((0,bottom+1),(0,bottom-43),38,36,mid,0xb9654d);
                for(int j=0;j<3;j++) {
                    float dy=bottom+j*6;
                    d.Brush((-55+j*7,dy),(4,dy-6),(18,dy+3),(79-j*15,dy),.1f,4.6f,.1f,
                        Cream.Alpha(.88f),shine.Alpha(.48f),11);
                }
            }
            d.At(0,-412,1,angle);
            if(hero) {
                d.Ring(0,0,295,.86f,Cream.Alpha(.59f),122);
                for(int j=0;j<3;j++) {
                    var z=Polar(j*Turn/3-PI*.5f,295);
                    d.Dot(z.x,z.y,2.87f,Butter);
                }
            }
            // Peg at the illustrated axle, not the centre of its bounds.
            const float ratio=.403f;
            d.Image(RotorArt,-626*ratio,-763*ratio,1254*ratio,1254*ratio,0,0,1,1,
                hero?Ink.White:((Ink)0xffded0).To(i,.19f));
            d.Pop();
        }
        void Portal(float lit,int seed)
        {
            // One circular brass resonator sits inside a pair of tapered stone legs.
            d.Fade(.86f);
            Ink a=night.To(mid,.55f);
            for(int k=-1;k<=1;k+=2){
                float x=k*153;
                d.Taper((x,2),(x,-313),32,13,night,a);
                d.Fill(x-20,-17,40,17,a);d.Fill(x-18,-21,36,2,Gold);
                d.Line(x-3,-23,x-3,-309,1.5f,mid.To(Cream,.35f));
                d.Fill(x-15,-254,30,8,Gold);d.Fill(x-11,-276,22,11,night);
                Pendant(x,-214,83,6,Gold,seed+k);
                if(s.id==5)Ivy(x,-268,176,leaf,seed+k);
            }
            d.Arc(0,-298,153,152,PI,Turn,15,a,58);
            d.Arc(0,-298,164,163,PI,Turn,1.7f,a,58);
            d.Arc(0,-298,141,140,PI,Turn,3.6f,Gold,58);
            d.Ring(0,-304,111,1.4f,Gold,57);
            d.Ring(0,-304,94,.92f,a,64);
            for(int k=0;k<36;k++) {
                var u=Polar(k*Turn/36,102);
                d.Taper((0,-304)+u,(0,-304)+u*(k%3==0?1.18f:1.055f),2,.6f,Gold,Gold);
            }
            d.Glow(0,-315,156,shine.Alpha(.55f+.31f*lit));
            d.Dot(0,-304,39+lit*6,Cream.Alpha(.88f),44);
            d.Ring(0,-304,41+lit*6,1.6f,Gold);
            d.Line(0,-452,0,-163,1.3f,Gold);
            d.Gem(0,-450,8,24,Gold);
            d.Gem(0,-304,8,21,Amber);
            for(int j=0;j<13;j++) {
                float u=PI+j*PI/12;
                if(j%4==1||j%4==3)continue;
                V z=Polar(u,172)+(V)(0,-298);
                d.Dot(z.x,z.y,2.7f,mid);
            }
            d.Pop();
        }
        void MoonDoor(int n)
        {
            d.Ring(0,-222,243,19,mid.To(night,.44f),100);
            d.Ring(0,-222,228,4,Gold,100);d.Ring(0,-222,266,1.35f,mid,106);
            d.Ring(0,-222,210,1.18f,Gold,100);
            for(int i=0;i<40;i++) {
                V u=Polar(i*PI/20,266);
                d.Gem(u.x,u.y-222,i%5==0?4:1.3f,i%5==0?8:2.8f,Gold);
            }
            d.Fill(-360,-12,720,15,mid);d.Fill(-353,-14,706,2,Gold);
            for(int j=0;j<7;j++){
                V a=Polar(PI+.22f*j,247)+(V)(0,-222);
                d.Wash(a.x,a.y,93,55,leaf.Alpha(.85f),j+11);
                Ivy(a.x,a.y,Range(n+j,32,143),leaf,n+j);
            }
            Pendant(86,-425,184,13,Gold,n);
        }
        void Orchestra(int seed,float lit)
        {
            d.Arc(0,-90,506,406,PI,Turn,2,mid.Alpha(.6f),72);
            d.Arc(0,-90,493,393,PI,Turn,1,shine,70);
            d.Curve((-521,-390),(-185,-192),(185,-192),(521,-390),2,mid,52);
            for(int i=0;i<13;i++) {
                float u=i/12f;
                V x=Bezier((-521,-390),(-185,-192),(185,-192),(521,-390),u);
                if(Abs(x.x)<50||Abs(Abs(x.x)-270)<45)continue;
                Pendant(x.x,x.y,Range(seed+i,17,109),4,shine,seed+i);
            }
            d.Dot(0,-444,9,shine);d.Dot(0,-444,6,Cream);
            d.Glow(0,-444,85,shine.Alpha(.38f+lit*.35f));
            d.Ring(0,-444,33,1.4f,shine);d.Ring(0,-444,42,.78f,shine);
            for(int j=0;j<3;j++) {
                int ord=j+1;bool set=false;
                foreach(var m in s.marks)if(m.order==ord&&m.On(p.flags))set=true;
                float x=48*(j-1),y=-347;
                d.Gem(x,y,11,18,night);
                d.Gem(x,y,8,14,set?shine:mid);
                if(set){d.Glow(x,y,32,shine);Star(x,y,14,Cream);}
            }
        }
        void Shrine(bool tall)
        {
            Ink red=night.To(Vermilion,.54f);
            for(int i=0;i<(tall?3:1);i++) {
                float w=318-i*43;
                float y=-221-i*123;
                for(int j=-1;j<2;j+=2) {
                    float x=w*.66f*j;
                    d.Fill(x-9,y,18,i==0?225:109,red);
                    d.Fill(x-9,y,4,i==0?225:109,shine);
                    d.Fill(x-16,y+28,32,16,red);d.Fill(x-12,y+49,24,5,Gold);
                    Lamp(x*1.23f,y+58,.84f,1,0,(i+2)*j);
                }
                d.Fill(-w*.83f,y,w*1.66f,27,red);
                d.Fill(-w*.77f,y+22,w*1.54f,2,Gold);
                if(i>0)for(int j=-7;j<=7;j++) {
                    d.Fill(j*22-8,y+27,16,71,night);
                    d.Fill(j*22-6,y+31,12,59,shine.Alpha(.7f));
                }
                Eaves(-w,y,w*2,night,i+49,true);
                if(!tall||i==2){
                    d.Triangle((-w*.82f,y+2),(0,y-110),(w*.82f,y+2),night);
                    d.Line(0,y-110,0,y-170,4,Gold);
                    for(int k=0;k<6;k++)d.Oval(0,y-115-k*9,14-k*1.7f,3,night);
                }
            }
            if(tall) {
                d.Line(2,-204,2,-161,4,mid);d.Ring(2,-153,12,5,mid);
                d.Silk((-18,-143),(-51,-143),(-22,-94),(-53,-72),
                    (18,-143),(51,-143),(22,-94),(53,-72),night,mid);
                d.Oval(0,-72,54,7,night);
                d.Fill(-49,-82,98,3,Gold);
                d.Ring(0,-109,12,1,Gold);
                d.Dot(0,-109,7,shine);
            }
        }
        void Eaves(float x,float y,float w,Ink color,int seed,bool curved)
        {
            float h=curved?34:9;
            d.Fill(x,y,w,22,color);
            d.Fill(x,y+19,w,3,color.To(shine,.47f));
            int count=(int)(w/18);
            for(int j=0;j<count;j++) {
                float u=x+j*w/count;
                d.Oval(u+8,y+6,8,6,color.To(mid,Hash(seed+11*j)*.62f));
                d.Arc(u+8,y+6,6,5,0,PI,.92f,Gold.Alpha(.62f),7);
            }
            for(int j=0;j<2;j++) {
                d.Push(j==0?x:x+w,y,j==0?1:-1,1);
                d.Silk((-31,-h),(13,5),(94,-5),(126,1),
                       (-31,-h),(13,28),(95,19),(126,16),color,color,14);
                d.Curve((-31,-h),(4,13),(70,15),(116,13),1.8f,Gold.Alpha(.65f));
                d.Pop();
            }
        }
        void Facade(float x,float y,float w,float h,Ink wall,int n)
        {
            d.Gradient(x,y,w,h,wall,night);
            d.Stain(x,y,w,h*.65f,wall,n%15);
            int cols=(int)Max(1,Round(w/93)),rows=(int)Min(7,h/134);
            float cw=w/cols;
            for(int k=0;k<rows;k++){
                float v=y+k*134+31;
                d.Fill(x-4,v,w+8,6,night.Alpha(.65f));
                for(int j=0;j<cols;j++){
                    int z=j*43+k*17+n;
                    float u=x+j*cw+cw*.21f;
                    Ink a=Hash(z)>.62f?shine:mid;
                    d.Fill(u-4,v+26,cw*.61f+8,66,night);
                    d.Gradient(u,v+30,cw*.61f,58,a,a.To(wall,.67f));
                    d.Fill(u+cw*.29f,v+30,3,57,night);d.Fill(u,v+42,cw*.61f,2.4f,night);
                    d.Fill(u-6,v+89,cw*.61f+13,4,mid);
                    if(Hash(z+3)<.17f)Spray(u+cw*.26f,v+89,-4,-26,.4f,night,night,z);
                }
            }
        }
        void Pendant(float x,float y,float l,float r,Ink a,int seed)
        {
            float roll=.105f*Sin(t*1.88f+seed)+.076f;
            d.At(x,y,1,roll);
            d.Line(0,0,0,l,1.15f,a); d.Gem(0,l,r,r*1.66f,a);d.Gem(0,l,r*.56f,r,Porcelain);
            d.Dot(0,l-2.35f*r,1.7f,a);d.Dot(0,l+2.2f*r,1.55f,a);
            d.Pop();
        }
        void Ivy(float x,float y,float len,Ink a,int seed)
        {
            int c=(int)(len/8); float dx=Sin(t*1.55f+seed)*16;
            d.Curve((x,y),(x+19,y+37),(x-14,y+len*.7f),(x+dx,y+len),1.13f,a,16);
            for(int j=0;j<c;j++){
                float t1=(float)j/c;
                V q=Bezier((x,y),(x+19,y+37),(x-14,y+len*.7f),(x+dx,y+len),t1);
                V end=q+(V)((j%2==0?1:-1)*Range(j*3+seed,7,18),Range(j*37+seed,4,16));
                d.Brush(q,q+(V)(1,6),end+(V)(-3,0),end,2,14*(1-t1*.68f),.08f,
                    a.To(mid,.25f),a.To(Cream,Hash(j*9+seed)*.4f),6);
            }
        }
        void Blossoms(int seed)
        {
            Tree(0,0,1,seed,leaf,true);
            for(int j=0;j<25;j++) {
                int k=seed+19*j;
                float x=Range(k,-239,251),y=Range(k+1,-375,-197);
                d.Wash(x,y,62,42,leaf.To(Cream,Hash(k+3)*.39f).Alpha(.89f),j);
                if(j%3==0)Ivy(x,y,Range(k+2,55,134),leaf,k);
                for(int z=0;z<5;z++)Flower(x+Range(k*9+z,-33,33),y+Range(k*7+z,-23,23),
                    Range(k*5+z,3,9),leaf.To(Cream,Hash(k+z)*.56f),Porcelain,z*.6f);
            }
        }
        void Lamp(float x,float y,float size,float power,float roll,int n)
        {
            if(s.id==6){KyotoLamp(x,y,size,power,roll,n);return;}
            d.At(x,y,size,roll+.061f*Sin(t*2+n));
            float a=power*(.93f+.07f*Sin(t*4+n));
            d.Glow(0,0,119,shine.Alpha(a*.72f));
            d.Line(0,-25,0,-53,1.4f,night);
            d.Oval(0,0,22,32,night.To(Vermilion,.29f+a*.71f));
            d.Oval(0,0,17,32,Amber.Alpha(a));
            d.Glow(0,0,26,42,Cream.Alpha(a));
            for(int j=-4;j<=4;j++) {
                float w=22*Sqrt(1-j*j*.037f);
                d.Line(-w,j*6,w,j*6,1,night.Alpha(.33f));
            }
            d.Fill(-12,-34,24,6,night); d.Fill(-12,29,24,6,night);
            d.Line(0,34,0,52,2,Gold);
            d.Taper((0,50),(0,72),5,7,Vermilion,Amber);
            d.Pop();
        }
        void LanternString(int k)
        {
            for(int z=-1;z<=1;z+=2) {
                d.Fill(z*372-5,-384,10,387,night);d.Fill(z*372-13,-386,26,10,mid);
                d.Dot(z*372,-395,9,Gold);
            }
            d.Curve((-375,-375),(-115,-218),(115,-218),(375,-375),2.7f,night,34);
            for(int j=0;j<7;j++) {
                V x=Bezier((-375,-375),(-115,-218),(115,-218),(375,-375),(j+1)/8f);
                Lamp(x.x,x.y+44,j%2==0?.87f:.66f,1,0,k+j);
            }
        }
    }
}
