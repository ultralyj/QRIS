using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        // Each rectangle starts inside a painted ridge and ends at its stone sill.
        // Keeping the two samples separate lets the walls sit under the eaves.
        readonly struct KyotoBay
        {
            public readonly int art;
            public readonly float imageW,imageH,u0,u1,ridge,eave,sill;
            public KyotoBay(int art,float imageW,float imageH,float u0,float u1,
                            float ridge,float eave,float sill)
            {
                this.art=art;this.imageW=imageW;this.imageH=imageH;
                this.u0=u0;this.u1=u1;this.ridge=ridge;this.eave=eave;this.sill=sill;
            }
        }

        void KyotoRoof(float width,int seed)
        {
            // The longest ledge is the entrance street. Its houses and posts
            // already stand on Grade's origin, the same datum as the player.
            if(width>2000) {
                KyotoEmbankment(0,4,width,seed);
                KyotoPaving(0,width,seed);
                KyotoStreetReflections(s.ledges[0]);
                return;
            }

            var narrow=new KyotoBay(Willow,1254,1254,158,1097,75,239,1182);
            var shop=new KyotoBay(Tearoom,1774,887,146,1625,183,340,778);
            var lattice=new KyotoBay(Machiya,1706,922,153,985,98,260,848);
            int count=(int)Max(1,Round(width/442));
            float span=width/count;
            int first=(int)Range(seed+1,0,3);
            for(int i=0;i<count;i++) {
                int variant=(first+i)%3;
                KyotoRoofBay(span*i,span,variant==0?narrow:variant==1?shop:lattice,
                             seed+37*i,i==0,i==count-1);
            }
        }

        void KyotoRoofBay(float x,float w,KyotoBay bay,int seed,bool leftEnd,bool rightEnd)
        {
            float scale=Clamp(w/(bay.u1-bay.u0),.29f,.46f);
            float eave=(bay.eave-bay.ridge)*scale;
            float depth=(bay.sill-bay.eave)*scale;
            float wallX=x+(leftEnd?8:0),wallW=w-(leftEnd?8:0)-(rightEnd?8:0);
            float u=bay.u0/bay.imageW,v=bay.u1/bay.imageW;
            Ink slate=0xbcb3d2, wall=0xa49ab5;
            KyotoEmbankment(wallX,eave+depth-1,wallW,seed);
            d.WashImage(bay.art,wallX,eave-1,wallW,depth+2,
                u,bay.eave/bay.imageH,v,bay.sill/bay.imageH,wall,0x80768b);
            d.WashImage(bay.art,x,0,w,eave,u,bay.ridge/bay.imageH,v,bay.eave/bay.imageH,
                        Ink.White,slate);
            d.Line(x,.5f,x+w,.5f,1.8f,((Ink)0xd9c3b8).Alpha(.9f));
            // Small moonlit facets alternate with the original tile pigment.
            int caps=(int)Max(1,Round(w/38));
            for(int i=0;i<caps;i++) {
                float a=x+i*w/caps;
                d.Line(a+1,1.3f,a+Range(seed+i,8,21),1.3f,1.2f,Paper.Alpha(.68f));
            }
        }

        void KyotoEmbankment(float x,float y,float width,int seed)
        {
            // The willow house has a strip of unbroken granite beneath its
            // door. Short, offset samples retain its grain without the windows.
            Ink mortar=0x4d495d, dusk=0xafabbc;
            d.Gradient(x,y,width,202,mortar,mortar.Alpha(0));
            int blocks=(int)Max(1,Round(width/77));
            float pitch=width/blocks;
            for(int row=0;row<6;row++) {
                float shift=row%2==0?0:-pitch*.47f;
                float topY=y+row*27;
                float Joint(int i) => Clamp(i*pitch+shift+Range(seed+71*row+29*i,-9,9),0,width);
                for(int i=0;i<blocks+row%2;i++) {
                    float lo=i==0?0:Joint(i),hi=i+1==blocks+row%2?width:Joint(i+1);
                    int k=seed+71*row+29*i;
                    float sample=Range(k,.12f,.71f);
                    Ink tone=dusk.To(0xe0c8bc,Range(k+1,0,.85f));
                    d.WashImage(Willow,x+lo+.7f,topY,hi-lo-1.4f,25.8f,
                        sample,1157f/1254,sample+.145f,1178f/1254,
                        tone.Alpha(1-row/6f),tone.Alpha(1-(row+1)/6f));
                }
            }
        }

        void KyotoPaving(float x,float width,int seed)
        {
            int stones=(int)Max(1,Round(width/94));
            float pitch=width/stones;
            d.Gradient(x,-5,width,18,0x514a60,0x302b40);
            for(int j=0;j<stones;j++) {
                float a=x+j*pitch;
                int k=seed+31*j;
                Ink tone=((Ink)0x9d91ac).To(0xd3bab1,Range(k,0,.82f));
                float u=Range(k+6,.111f,.698f);
                d.Image(Willow,a+.5f,-4,pitch-1,12,u,1155f/1254,u+.169f,1180f/1254,tone);
                d.Line(a+2,7,a+pitch-1,7,.9f,KojiInk.Alpha(.73f));
                d.Line(a+3,.3f,a+Range(k+3,21,73),.3f,1.4f,Paper.Alpha(.48f));
            }
        }

        void KyotoLane()
        {
            // Neighbouring streets sit lower on the slope. Their sills dissolve
            // in the evening air, while the playable roof ridges stay crisp.
            void InMist(int art,float anchor,float sill,float width,float height,bool reverse)
            {
                float x=anchor+(p.camX-anchor)*.36f;
                if(!Seen(x,width*.52f))return;
                float y=sill+(p.camY-300)*.24f;
                const float split=.64f;
                float u=reverse?1:0,v=1-u;
                Ink tint=((Ink)0xb0a9c7).Alpha(.66f);
                d.Image(art,x-width/2,y-height,width,height*split,u,0,v,split,tint);
                d.WashImage(art,x-width/2,y-height*(1-split),width,height*(1-split),
                            u,split,v,1,tint,tint.Alpha(0));
            }
            InMist(Willow,1280,819,263,263,false);
            InMist(Machiya,2080,854,635,343,true);
            InMist(Tearoom,3660,672,517,259,false);
            InMist(Willow,4495,682,303,303,true);
            InMist(Machiya,5240,709,547,296,false);
            InMist(Tearoom,6830,573,559,280,true);
            InMist(Willow,7100,591,279,279,false);
            InMist(Machiya,8140,712,513,277,true);
            InMist(Tearoom,9020,751,511,256,false);

            foreach(var prop in s.props)
                if(prop.kind==Feature.Gate && Seen(prop.x,530))KyotoNoteTies(prop);
            if(Seen(9920,345))KyotoEaveLights();
        }
    }
}
