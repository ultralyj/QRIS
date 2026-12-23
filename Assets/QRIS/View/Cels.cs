using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        // An animation peg is the projection of the player's world origin
        // into a complete drawing. No body parts are extracted or morphed.
        public bool poseGuide;
        readonly struct Cel
        {
            public readonly int image,slot;
            public readonly float x,y,size;
            public Cel(int image,int slot,float x,float y,float scale)
            {this.image=image;this.slot=slot;this.x=x;this.y=y;this.size=scale;}
            public V Point(float u,float v)=>((u-x)*size,(v-y)*size);
        }
        static readonly Cel[] Strides={
            new Cel(Art.Run,0,216,419,.295f),new Cel(Art.Pass,0,212,423,.291f),
            new Cel(Art.Run,1,216,418,.294f),new Cel(Art.Pass,1,199,423,.292f),
            new Cel(Art.Run,2,213,418,.295f),new Cel(Art.Pass,2,184,421,.294f),
            new Cel(Art.Run,3,218,420,.295f),new Cel(Art.Pass,3,178,420,.294f),
            new Cel(Art.Run,4,217,416,.297f),new Cel(Art.Pass,4,210,422,.278f),
            new Cel(Art.Run,5,216,418,.294f),new Cel(Art.Pass,5,197,416,.282f),
            new Cel(Art.Run,6,214,417,.295f),new Cel(Art.Pass,6,185,422,.279f),
            new Cel(Art.Run,7,217,420,.295f),new Cel(Art.Pass,7,177,421,.281f)
        };
        static readonly Cel[] WindPoses={
            new Cel(Art.Glide,0,229,425,.29f),new Cel(Art.Glide,1,221,425,.29f),
            new Cel(Art.Glide,2,209,422,.291f),new Cel(Art.Glide,3,200,419,.291f),
            new Cel(Art.Glide,4,229,408,.29f),new Cel(Art.Glide,5,214,408,.29f),
            new Cel(Art.Glide,6,205,405,.291f),new Cel(Art.Glide,7,194,403,.291f)
        };
        static readonly Cel[] StartRun={
            new Cel(Art.Takeoff,0,217,440,.279f),new Cel(Art.Takeoff,1,204,439,.279f),
            new Cel(Art.Takeoff,2,200,439,.277f),new Cel(Art.Takeoff,3,192,439,.276f),
            new Cel(Art.Takeoff,4,211,431,.274f),new Cel(Art.Takeoff,5,201,431,.275f),
            new Cel(Art.Takeoff,6,193,435,.272f),new Cel(Art.Takeoff,7,196,434,.272f)
        };
        static readonly Cel[] Leap={
            new Cel(Art.Rise,0,218,410,.296f),new Cel(Art.Rise,1,203,415,.296f),
            new Cel(Art.Rise,2,189,423,.294f),new Cel(Art.Rise,3,183,420,.295f),
            new Cel(Art.Rise,4,213,406,.295f),new Cel(Art.Rise,5,204,406,.294f),
            new Cel(Art.Rise,6,193,408,.293f),new Cel(Art.Rise,7,185,408,.287f)
        };
        static readonly Cel[] Pivots={
            new Cel(Art.Pivot,0,219,445,.254f),new Cel(Art.Pivot,1,212,449,.258f),
            new Cel(Art.Pivot,2,201,449,.259f),new Cel(Art.Pivot,3,207,449,.259f),
            new Cel(Art.Pivot,4,210,451,.254f),new Cel(Art.Pivot,5,200,450,.254f),
            new Cel(Art.Pivot,6,193,450,.254f),new Cel(Art.Pivot,7,187,447,.254f)
        };
        static readonly Cel[] SwimPoses={
            new Cel(Art.Swim,0,212,235,.323f),new Cel(Art.Swim,1,204,236,.323f),
            new Cel(Art.Swim,2,202,243,.325f),new Cel(Art.Swim,3,216,244,.321f),
            new Cel(Art.Swim,4,217,235,.321f),new Cel(Art.Swim,5,206,236,.322f),
            new Cel(Art.Swim,6,215,237,.318f),new Cel(Art.Swim,7,210,238,.319f)
        };
        static readonly int RollArt=Art.Id("InkSwivel");
        static readonly Cel[] Roll={
            new Cel(RollArt,0,225,241,.324f),new Cel(RollArt,1,216,251,.319f),
            new Cel(RollArt,2,217,256,.312f),new Cel(RollArt,3,210,257,.304f),
            new Cel(RollArt,4,200,244,.304f),new Cel(RollArt,5,171,239,.313f),
            new Cel(RollArt,6,153,236,.315f),new Cel(RollArt,7,182,235,.307f)
        };
        // The last three in-betweens have wide arms and share different
        // gutters. These stops sit in clear space between the fingers.
        static readonly float[] RollGutters={0,410,779,1213,1672};
        void DiveStroke(Passage a,float opacity)
        {
            float depth=a.wet;
            float angle=.42f+Clamp(a.vy/651,-.58f,.61f)+.043f*Sin(a.time*3);
            var motion=a.drape;
            float side=motion.turning?motion.turnFrom:a.face;
            float q=motion.turning?motion.crossing:0;
            float pitch=motion.turning?angle*side*Cos(PI*q)*(1-Bell(q)*.79f):angle*side;
            d.Push(a.x,a.y-53,side,1,pitch,opacity);
            float bob=Sin(a.time*3.1f);
            if(a.level.Dark)d.Glow(3,-8,152,81,((Ink)0xffefae).Alpha(.25f+.04f*bob));
            var key=motion.turning?Roll[Frame(q)]:SwimPoses[Frame(motion.swimStroke)];
            Ink tone=Ink.White.To(0xb9f7ee,.22f*depth);
            if(motion.turning&&key.slot>=4) {
                int k=key.slot-4;
                float l=RollGutters[k],r=RollGutters[k+1];
                d.Image(key.image,(l-k*CellW-key.x)*key.size,-key.y*key.size+bob*2.8f,
                    (r-l)*key.size,CellH*key.size,l/1672,.5f,r/1672,1,tone);
            }else PaintCel(key,tone,0,bob*2.8f);
            d.Pop();
        }
        const float CellW=418,CellH=470.5f;
        void PaintCel(Cel key,Ink tint,float dx=0,float dy=0)
        {
            float sx=key.slot%4*.25f,sy=key.slot/4*.5f;
            d.Image(key.image,dx-key.x*key.size,dy-key.y*key.size,CellW*key.size,CellH*key.size,
                    sx,sy,sx+.25f,sy+.5f,tint);
        }
        // The first pin sits just behind the temple in each drawing. Keep the
        // registration in cel pixels so it follows the same peg as the hair.
        static readonly V[] RunPins={(245,89),(248,98),(246,87),(245,80),(247,88),(249,97),(247,86),(244,78)};
        static readonly V[] PassPins={(241,96),(232,90),(221,79),(210,84),(249,77),(236,74),(226,62),(214,65)};
        static readonly V[] StartPins={(208,78),(202,76),(205,78),(204,80),(230,68),(227,66),(227,75),(228,75)};
        static readonly V[] RisePins={(250,105),(215,88),(196,84),(188,83),(224,69),(211,68),(201,69),(223,91)};
        static readonly V[] WindPins={(226,97),(214,98),(204,94),(200,93),(231,80),(216,79),(203,78),(195,75)};
        static readonly V[] TurnPins={(236,60),(200,59),(182,51),(183,39),(219,29),(206,46),(188,52),(157,58)};
        void PaintTraveler(Passage a,Cel key)
        {
            PaintCel(key,Ink.White);
            if(a.index!=5||(a.flags&7)==0)return;
            V pin;
            switch(key.image) {
                case Art.Rest:pin=(192,74);break;
                case Art.Run:pin=RunPins[key.slot];break;
                case Art.Pass:pin=PassPins[key.slot];break;
                case Art.Takeoff:pin=StartPins[key.slot];break;
                case Art.Rise:pin=RisePins[key.slot];break;
                case Art.Glide:pin=WindPins[key.slot];break;
                case Art.Pivot:pin=TurnPins[key.slot];break;
                default:return;
            }
            bool turn=key.image==Art.Pivot;
            // Front-facing drawings show the flowers across the brow.
            float tilt=turn&&(key.slot==3||key.slot==4)?.49f:0;
            HairFlowers(a,key.Point(pin.x,pin.y),turn&&key.slot>=4?-1:1,tilt);
        }
        void HairFlowers(Passage a,V pin,int side=1,float tilt=0)
        {
            d.Push(pin.x,pin.y,side,1,side*tilt);
            // Work from the crown down, leaving the first ivory flower in
            // front. The closing two-person painting already has the wreath.
            if((a.flags&4)!=0)HairBlossom(a,4,10.6f,-6.8f,4.2f,0xffc456,0xb9472d);
            if((a.flags&2)!=0)HairBlossom(a,2,4.3f,-5.8f,4.8f,0xee5949,0x9f2533);
            if((a.flags&1)!=0)HairBlossom(a,1,0,0,5.1f,0xffefd0,0xd7793b);
            d.Pop();
        }
        void HairBlossom(Passage a,int bit,float x,float y,float radius,Ink petal,Ink centre)
        {
            float open=!a.book.quiet&&a.lastMark?.bit==bit?Smooth(0,.7f,a.lastMark.lit):1;
            d.At(x,y,radius*(.62f+.38f*open+.15f*Bell(open)),bit*.8f);
            d.Wash(0,.11f,1.39f,1.28f,((Ink)0x713936).Alpha(.43f),bit);
            for(int j=0;j<6;j++) {
                V ray=Polar(j*Turn/6,1);
                if(j%2==0) {
                    V end=ray*1.45f+ray.Perp*.25f;
                    d.Brush(ray*.55f,ray,ray*1.24f,end,.12f,.58f,.03f,0x625135,0xc4ad62,6);
                    V bud=ray*1.15f-ray.Perp*.31f;
                    d.Wash(bud.x,bud.y,.31f,.28f,Gold,j);
                    d.Dot(bud.x,bud.y,.16f,Cream,7);
                }
                V p=ray*Range(7*bit+j,.51f,.64f);
                d.Wash(p.x,p.y,.64f,.61f,centre.To(petal,.32f),bit+j);
                d.Brush(ray*.1f,p-ray.Perp*.1f,p*1.6f,p*1.78f,.16f,.98f,.26f,
                    petal.To(centre,.29f),petal.To(Cream,.25f*Hash(j+bit)),6);
            }
            Flower(0,0,.66f,petal.To(Cream,.27f),centre,.42f,5);
            d.Dot(0,0,.24f,centre,8);
            d.Dot(-.08f,-.08f,.12f,Lemon,7);
            d.Pop();
        }
        static int Frame(float v,int n=8)=>(int)Clamp(Floor(v*n),0,n-1);
        static Cel FlightCel(Passage a)
        {
            if(a.glide>.51f)return WindPoses[Frame(Fract(a.time*1.51f))];
            if(a.vy!=0) {
                if(a.vy<-660)return Leap[0];
                if(a.vy<-471)return Leap[1];
                if(a.vy<-188)return Leap[2];
                if(a.vy<63)return Leap[3];
                if(a.vy<345)return Leap[4];
                if(a.vy<547)return Leap[5];
                return Leap[6];
            }
            return Leap[1+Frame(.5f+a.fall*.5f,6)];
        }
        bool KeyDrawing(Passage a,float opacity)
        {
            if(a.umbrella>.02f&&a.index==4){RainWalk(a,opacity);return true;}
            if(a.index==7&&KiteDrawing(a,opacity))return true;
            if(a.ending>0&&a.index!=7)return false;
            var cloth=a.drape;
            if(a.index==2&&Wishing(a,opacity))return true;
            if(a.swimming||a.wet>.6f) {DiveStroke(a,opacity);return true;}
            if(a.floor!=null&&a.ending<=0&&cloth.turning) {
                float q=cloth.crossing;
                int index=Frame(q);
                if(q<.5f&&cloth.turnSpeed>7.25f)index=System.Math.Max(2,index);
                if(q>=.5f&&Abs(a.vx)<43&&a.run<.28f)index=System.Math.Min(5,index);
                d.Push(a.x,a.y,cloth.turnFrom,1,0,opacity);
                PaintTraveler(a,Pivots[index]);d.Pop();
                return true;
            }
            int frame=(int)Floor(Fract(a.stride/Turn)*16+.5f)%16;
            Cel cel;
            if(a.floor==null)cel=FlightCel(a);
            else if(cloth.afterLanding<.076f)cel=Leap[7];
            else if(a.run>.12f||Abs(a.vx)>22) {
                if(cloth.sprint<.173f)cel=StartRun[Frame(cloth.sprint/.173f,5)];
                else cel=Strides[frame];
            }
            else if(cloth.sprint>.012f)cel=StartRun[Frame(cloth.sprint/.38f,4)];
            else cel=Still;
            d.Push(a.x,a.y,a.face,1,0,opacity);
            if(a.level.Dark)d.Glow(0,-52,73,126,((Ink)0xfad583).Alpha(.22f+.044f*Sin(t*2)));
            if(cel.image==Art.Rest)Stillness(a);else PaintTraveler(a,cel);
            d.Pop();
            return true;
        }
    }
}
