using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        // A lock is painted from a spine and two margins. The spine bends first,
        // then the finer filaments react to the air passing along the lock.
        const int HairSteps=56;
        readonly V[] hairSpine=new V[HairSteps+1];
        readonly V[] hairCross=new V[HairSteps+1];

        void TitleHair(float clock,CoastPose pose)
        {
            // Named positions are in the original 1671 × 941 sheet. Distribute
            // the roots from behind the ear to the crown, leaving the part visible.
            float wet=d.wet;
            float shade=TitleGust(clock-.81f);
            V shadow=pose.Pigment(1306,554);
            d.At(shadow.x,shadow.y-9*shade,1,.38f);
            d.Wash(0,0,89,34,((Ink)0x933915).Alpha(.135f-.047f*shade),43);
            d.Glow(-23,6,119,57,((Ink)0x6a331f).Alpha(.31f-.11f*shade));
            d.Pop();
            V nape=CoastPose.Nape+pose.headShift;
            d.At(nape.x,nape.y,1,pose.nod);
            d.At(-CoastPose.Nape.x,-CoastPose.Nape.y);
            Tress(clock,5, (1237,338),(1342,381),(1421,398),(63,-28),(1546,232),(1758,135),14,.37f);
            Tress(clock,4, (1261,361),(1352,453),(1459,435),(82,-24),(1543,214),(1776,297),79,.84f);
            Tress(clock,8, (1231,390),(1342,474),(1441,472),(70, 7),(1625,284),(1740,267),23,.60f);
            Tress(clock,0, (1210,430),(1278,566),(1393,574),(69,22),(1564,700),(1742,501),31,.56f);
            Tress(clock,2, (1207,414),(1314,529),(1444,529),(71,14),(1605,381),(1794,444),88,.93f);
            Tress(clock,1, (1210,448),(1286,565),(1370,551),(58, 3),(1497,682),(1673,527),44,.80f);
            Tress(clock,3, (1204,394),(1328,496),(1410,476),(73,-15),(1580,565),(1763,422),28,.60f);
            Tress(clock,7, (1193,435),(1220,544),(1338,589),(59,24),(1450,693),(1600,628),14,.64f);
            Tress(clock,6, (1188,435),(1206,530),(1294,592),(45,14),(1332,638),(1480,701),5,.54f);
            Tress(clock,9, (1179,397),(1249,451),(1360,506),(54,16),(1410,573),(1524,527),17,.51f);
            // A few short flyaways on the lit side of her head lift less
            // than the loose ends. No colour falls across her spectacles.
            Ink umber=0x392d27;
            d.wet=.42f;
            float curl=Sin(1.97f*clock-.52f);
            d.Brush((1200,347),(1255+7*curl,300-6*shade),(1298,347+4*curl),
                (1346+9*curl,401-12*shade),.4f,2.29f,.35f,umber.Alpha(.61f),umber.Alpha(.38f),29);
            d.Brush((1172,405),(1185,484),(1180,527+3*curl),
                (1250+7*curl,537-10*shade),1f,2.96f,.24f,umber.Alpha(.84f),umber.Alpha(.47f),23);
            d.Pop();d.Pop();
            d.wet=wet;
        }

        void Tress(float clock,int seed,V root,V arch,V bend,V tangent,V reach,V end,float width,float depth)
        {
            float phase=Range(171*seed,-.62f,.62f);
            float drag=1+phase*.14f;
            for(int i=0;i<=HairSteps;i++) {
                float u=i/(float)HairSteps;
                V p=u<.5f?Bezier(root,arch,bend-tangent,bend,2*u):
                    Bezier(bend,bend+tangent,reach,end,2*u-1);
                float time=clock-2.4f*u*drag;
                float lift=TitleGust(time);
                float sweep=Sin(1.34f*clock-7.1f*u*drag+phase);
                float start=Smooth(.035f,.73f,u);
                hairSpine[i]=p+new V(
                    16*lift+6*Sin(1.58f*clock-u*9+phase),
                    -37*lift+27*sweep+6*Sin(2.06f*clock-12.3f*u+2*phase))*start;
            }
            for(int i=0;i<=HairSteps;i++){
                float u=i/(float)HairSteps;
                V v=hairSpine[i==HairSteps?i:i+1]-hairSpine[i==0?0:i-1];
                float taper=Smooth(0,.31f,u)*Smooth(1,.76f,u);
                float billow=1+.15f*Sin(9*u-1.16f*clock+seed)+.19f*Sin(15*u-1.42f*clock+seed*.26f);
                V cross=Mix(v.Perp.Unit,(0,1),.67f*Smooth(.08f,.42f,u));
                hairCross[i]=cross*(width*.5f*taper*billow);
            }
            // A transparent indigo edge surrounds a deeper pool. Repeated strokes
            // have subtly different curves and widths all the way to the ends.
            HairStroke(clock,seed, -1.1f, 1.08f,depth*.55f,0x162b43,0x455878,0);
            HairStroke(clock,seed, -.97f, .82f,depth,0x16293f,0x50536b,1);
            HairStroke(clock,seed, -.66f, .21f,depth*.56f,0x1a242f,0x253b57,2);
            HairStroke(clock,seed, -.40f, .84f,depth*.42f,0x2c344b,0x5c5766,3);
            int count=width>29?11:5;
            for(int j=0;j<count;j++){
                int n=seed*7+j*83;
                float edge=j%2==0?-1:1;
                float side=j<4?edge*Range(n+2,1f,1.43f):Range(n+3,-.94f,.85f);
                float size=j==0||j==3||j==4?Range(n+7,.12f,.27f):0;
                float weight=Range(n+13,.28f,.79f);
                bool sheen=j==6||j==9;
                HairStroke(clock,seed,side,side+size,sheen?.14f:weight*depth,
                    sheen?0xd0b899:0x131722,sheen?0xb1bbc6:0x263457,j+4);
            }
        }

        void HairStroke(float clock,int seed,float from,float to,float depth,Ink shadow,Ink light,int id)
        {
            int n=seed*151+id*129;
            bool wisp=id>3;
            float shift=Range(n,0,Turn);
            float curl=Range(n+2,.6f,1.43f);
            float reach=(wisp?.4f:.075f)*Range(n+4,.49f,1.16f);
            float thickness=from==to?Range(n+8,.73f,2.55f):0;
            Ink root=id==10||id==13?0xc3ab91:0x24242a;
            for(int i=0;i<=HairSteps;i++){
                float u=i/(float)HairSteps;
                float spread=.85f+.27f*Sin(u*16+shift)+.19f*Sin(u*31-shift);
                float drift=Sin(10*curl*u-clock*1.28f+shift);
                float wave=Cos(15.3f*u-clock*1.9f+shift);
                V b=hairCross[i];
                V p=hairSpine[i]+b*(reach*(drift+.62f*wave));
                if(wisp) p+=new V(12*drift,53*wave*curl)*Sq(u)*reach;
                float air=Smooth(.04f,.29f,u)*Smooth(1,.73f,u);
                float alpha=depth*Smooth(.01f,.25f,u)*Lerp(1,.66f,Smooth(.47f,1,u));
                float tint=Smooth(.16f,.75f,u);
                d.wet=.21f+tint*.36f;
                float fine=.47f+.43f*wave+.1f*drift;
                Ink a=root.To(shadow,tint).Alpha(alpha);
                Ink c=root.To(light,tint).Alpha(alpha*(.83f+.17f*fine));
                V l=p+b*from;
                V r=p+b*to;
                if(thickness>0) r+=b.Unit*(thickness*air*spread);
                d.Band(l,r,a,c,i==0);
            }
        }
    }
}
