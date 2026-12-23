using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        // One wind field runs through the painting. The kite receives a
        // gust first, then the hair, then the trailing end of the ribbon.
        static float TitleGust(float s) =>
            .73f*Sin(.72f*s+.2f)+.27f*Sin(1.15f*s-.91f);

        void TitleCoast(bool quiet)
        {
            float clock=quiet?3:t;
            var pose=quiet?default:new CoastPose(clock,coastPoints);
            d.Push(0,0,1600f/1671,900f/941);
            pose.Paint(d);
            TitleStrait(clock);
            if(!quiet)PaperDust(.42f);
            TitleHair(clock,pose);
            d.Glow(1245,391,539,Butter.Alpha(.072f+.018f*Sin(clock*.91f)));
            TitleSwallow(clock,pose);
            d.Pop();
        }

        // Trace the outer ink on the original sheet, including the sky between
        // the wrist and shoulder and the sea below the flying hem.
        static readonly V[] FigureOutline={
            (1182,338),(1198,318),(1229,314),(1269,324),(1302,345),(1327,378),
            (1337,410),(1367,448),(1369,463),(1346,506),(1326,532),(1306,535),
            (1343,554),(1369,578),(1384,634),(1408,722),(1452,690),(1509,670),
            (1544,669),(1601,642),(1642,636),(1671,637),(1671,876),(1634,873),
            (1591,849),(1547,826),(1507,826),(1476,870),(1440,909),(1471,941),
            (1057,941),(1076,864),(1054,857),(1045,840),(1036,808),(1015,781),
            (1007,758),(1011,732),(1034,681),(1047,652),(1044,629),(1020,605),
            (1017,593),(1022,565),(1030,554),(1032,546),(1039,547),(1046,560),
            (1062,575),(1072,599),(1071,617),(1077,641),(1087,655),(1094,665),
            (1105,637),(1121,584),(1133,553),(1149,536),(1175,529),(1201,522),
            (1196,505),(1171,488),(1157,483),(1152,447),(1135,442),(1133,409),
            (1148,396),(1145,383),(1156,356)
        };
        static readonly float[] SheetX={0,980,999,1015,1031,1046,1061,1078,1089,1095,1114,1132,
            1150,1171,1194,1219,1245,1271,1298,1325,1351,1376,1402,1430,1461,1494,1528,
            1563,1599,1636,1671};
        static readonly float[] SheetY={0,279,301,319,337,360,385,409,433,457,481,502,520,536,
            550,564,581,601,620,639,659,681,705,731,758,783,805,829,853,877,903,926,941};
        static readonly float[,] FigureMask=MakeFigureMask();
        readonly V[,] coastPoints=new V[SheetY.Length,SheetX.Length];

        static float[,] MakeFigureMask()
        {
            var mask=new float[SheetY.Length,SheetX.Length];
            for(int row=0;row<SheetY.Length;row++)for(int col=0;col<SheetX.Length;col++){
                V p=(SheetX[col],SheetY[row]);
                float nearest=float.MaxValue;
                bool inside=false;
                V a=FigureOutline[FigureOutline.Length-1];
                foreach(V b in FigureOutline){
                    V edge=b-a,delta=p-a;
                    float along=Sat((delta.x*edge.x+delta.y*edge.y)/(edge.x*edge.x+edge.y*edge.y));
                    nearest=Min(nearest,(delta-edge*along).Length);
                    if((a.y>p.y)!=(b.y>p.y)&&p.x<a.x+edge.x*(p.y-a.y)/edge.y)
                        inside=!inside;
                    a=b;
                }
                mask[row,col]=inside?1:Smooth(23,4,nearest);
            }
            return mask;
        }

        readonly struct CoastPose
        {
            public static readonly V Nape=(1230,521);
            public readonly V headShift;
            public readonly float nod;
            readonly V[,] points;
            readonly float breath,weight,wind,cuff,hem,cos,sin;
            public CoastPose(float clock,V[,] points)
            {
                // The weight shift is slower than a breath. The elbow takes the
                // load of the line before the silk at the wrist and hem catches up.
                breath=.86f*Sin(1.37f*clock)+.14f*Sin(2.74f*clock-.6f);
                weight=.76f*Sin(.69f*clock-.58f)+.24f*TitleGust(clock-.73f);
                wind=TitleGust(clock+.28f);
                cuff=TitleGust(clock-.42f);
                hem=TitleGust(clock-1.18f);
                float settle=Sin(1.37f*clock-.34f);
                headShift=(3.4f*weight+.64f*settle,-2.9f*breath-.75f*settle);
                nod=.0084f*weight+.0036f*settle;
                cos=Cos(nod);sin=Sin(nod);
                this.points=points;
                for(int row=0;row<SheetY.Length;row++)for(int col=0;col<SheetX.Length;col++){
                    V p=(SheetX[col],SheetY[row]);
                    points[row,col]=Place(p,FigureMask[row,col]);
                }
            }
            V Place(V p,float mask)
            {
                if(mask==0)return p;
                float rise=Smooth(928,532,p.y);
                V body=new V(3.4f*weight+.004f*(p.x-Nape.x)*breath,-3.25f*breath)*rise;
                V neck=p-Nape;
                V head=headShift+new V((cos-1)*neck.x-sin*neck.y,sin*neck.x+(cos-1)*neck.y);
                body=Mix(body,head,Smooth(549,508,p.y)*Smooth(1100,1140,p.x));
                float arm=Smooth(1162,1086,p.x)*Smooth(833,625,p.y);
                V hand=(1.2f*weight+2.75f*wind,-1.6f*breath-2.45f*wind);
                body=Mix(body,hand,arm);
                body+=new V(1.5f*cuff,-2.7f*cuff)*Smooth(1180,1088,p.x)*Bump(630,710,773,864,p.y);
                body+=new V(1.7f*hem,-5.2f*hem)*Smooth(1286,1609,p.x)*Smooth(939,865,p.y);
                return p+new V(body.x*Smooth(1671,1600,p.x),body.y)*mask;
            }
            // One opaque tiling of the sheet. Adjacent cells use identical
            // projected corners and UVs, so no second silhouette shows through.
            public void Paint(Canvas2D d)
            {
                if(points==null){
                    d.Picture(Art.Title,0,0,1671,941);
                    return;
                }
                for(int r=1;r<SheetY.Length;r++)for(int c=1;c<SheetX.Length;c++){
                    float x=SheetX[c-1],y=SheetY[r-1];
                    int first=d.nVert;
                    d.Image(Art.Title,x,y,SheetX[c]-x,SheetY[r]-y,
                        x/1671,y/941,SheetX[c]/1671,SheetY[r]/941,Ink.White);
                    PlaceCorner(first,points[r-1,c-1]);PlaceCorner(first+1,points[r-1,c]);
                    PlaceCorner(first+2,points[r,c]);PlaceCorner(first+3,points[r,c-1]);
                }
                void PlaceCorner(int index,V point)
                {
                    Vertex stamp=d.vertices[index];
                    d.vertices[index]=new Vertex(d.Project(point),stamp.uv,stamp.tint);
                }
            }
            // Find attachments in the same two triangles used by Canvas2D.Image.
            public V Pigment(float x,float y)
            {
                if(points==null)return (x,y);
                int col=1,row=1;
                while(SheetX[col]<x)col++;
                while(SheetY[row]<y)row++;
                float u=(x-SheetX[col-1])/(SheetX[col]-SheetX[col-1]);
                float v=(y-SheetY[row-1])/(SheetY[row]-SheetY[row-1]);
                V a=points[row-1,col-1],b=points[row,col];
                return u>v?a+(points[row-1,col]-a)*(u-v)+(b-a)*v:
                    a+(points[row,col-1]-a)*(v-u)+(b-a)*u;
            }
        }

        void TitleStrait(float clock)
        {
            float wet=d.wet;
            d.wet=.58f;
            float rotor=clock-.09f*Cos(.72f*clock)-.04f*Cos(1.15f*clock);
            TitleTurbine(540,776,13,rotor*.55f+.37f,.53f);
            TitleTurbine(631,760,19,rotor*.48f-2.8f,.64f);
            TitleTurbine(877,744,25,rotor*.42f+.26f,.76f);

            // Slow, translucent strands of haze trail across the bridge piers.
            for(int j=0;j<8;j++){
                int n=j*24;
                float wander=clock*Range(n,.13f,.27f)+j*1.74f;
                float x=81+j*113+54*Sin(wander);
                float y=Range(n+1,780,805)+7*Sin(wander*.69f);
                d.Wash(x,y,Range(n+2,97,194),Range(n+3,11,25),Paper.Alpha(.083f+.032f*Cos(wander)),n);
                d.Glow(x,y,248,48,Paper.Alpha(.105f));
            }
            d.Glow(774,824,259,91,Butter.Alpha(.32f+.095f*Sin(clock*.91f)));

            // A low swell builds, crests in broken pools of white, then recedes.
            // Keep the foam behind her sleeve and off the bridge deck.
            for(int j=0;j<37;j++){
                int n=78+j*127;
                float f=Fract(clock*Range(n,.102f,.207f)+Hash(n+1));
                float near=Range(n+2,.05f,1);
                float x=Range(n+3,-63,930)+f*38*near;
                float y=825+110*near+near*13*f;
                float w=Range(n+4,37,114)*(.45f+.55f*near);
                float rise=Bell(f);
                d.Wash(x,y+3,w,4+11*near,((Ink)0x266777).Alpha(.13f*rise),n);
                d.Wash(x,y,w*.81f,4+6*near,Paper.Alpha(.13f*rise),n+1);
                for(int k=0;k<8;k++){
                    float u=Range(n+k+5,-.84f,.79f);
                    float crest=Bell((1+u)*.5f);
                    float px=x+u*w;
                    float py=y+u*u*5*near+Range(n+k+13,-1.2f,1.2f);
                    float width=Range(n+k+24,.025f,.21f);
                    d.Wash(px,py,width*w,Range(n+k+33,.99f,3.18f),Paper.Alpha(.52f*crest*Sq(rise)),n+k);
                }
            }
            for(int j=0;j<81;j++){
                int n=j*71;
                float f=Fract(clock*Range(n,.243f,.54f)+Hash(n+1));
                float x=772+Range(n+2,-184,173)+f*10;
                float y=Range(n+3,815,932)+f*3;
                float a=Sq(Bell(f))*(1-Sq((x-774)/188));
                float r=Range(n+4,3,21)*(.55f+.45f*a);
                Ink shine=(j%3==0?Butter:Paper).Alpha(.91f*a);
                d.Glow(x,y,r*2.4f,6,shine.Alpha(.72f));
                d.Wash(x,y,r,Range(n+5,1,2.19f),shine,n);
                if(j%5==0)d.Dot(x,y,1.21f,Ink.White.Alpha(a));
            }
            d.wet=wet;
        }

        void TitleTurbine(float x,float y,float span,float phase,float haze)
        {
            Ink wash=0x73838d,edge=0x475869;
            float w=span*.14f;
            d.At(x,y,1,0,haze);
            V basePoint=(0,812-y),hub=(0,0);
            d.Taper(basePoint,hub,w,w*.4f,wash.Alpha(.62f),edge.Alpha(.74f));
            d.Taper(basePoint+new V(-w*.21f,0),hub,w*.38f,.47f,Paper.Alpha(.76f),Paper.Alpha(.36f));
            d.Taper(basePoint,basePoint-new V(0,6),w*1.47f,w,edge.Alpha(.47f),wash.Alpha(.2f));
            d.Push(0,0,span*.94f,span);
            for(int j=0;j<3;j++){
                d.At(0,0,1,phase+j*(Turn/3));
                d.Brush((.03f,0),(.19f,.026f),(.42f,-.016f),(1,-.033f),
                    .051f,.103f,.017f,edge.Alpha(.8f),wash.Alpha(.76f),7);
                d.Taper((.13f,-.018f),(1,-.038f),.023f,.005f,edge.Alpha(.61f),edge.Alpha(.4f));
                d.Pop();
            }
            d.Pop();
            d.Dot(0,0,w*.64f,edge.Alpha(.81f));
            d.Dot(-.45f,-.33f,w*.36f,wash);
            d.Pop();
        }
    }
}
