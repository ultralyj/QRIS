using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int RailCanopy=Art.Id("TitleStation");

        void InkStationLanding(Ledge g)
        {
            // Reuse the station's painted pier, cropped around its flared
            // capital. Each letter landing bears directly on the platform.
            float rise=Stage.RailPlatformY-g.Y;
            float width=g.w*.63f;
            float x=(g.w-width)*.5f;
            Ink stone=0xbacde0;
            d.Image(StationFooting,x,12,width,rise-12,.35f,.224f,.65f,1,stone);
            StepStone(g.w,(int)g.x*11+429);
            d.Line(g.w*.36f,rise-.8f,g.w*.64f,rise-.8f,1.8f,night.Alpha(.64f));
        }

        void GlassRoof(float w,float h)
        {
            // 758 is the foot of the two blue columns; the thin glass
            // columns and the platform share their baseline even at a stop.
            float clock=p.book.quiet?0:t;
            float sx=w/1942f,sy=h/758f;
            d.Push(-w*.5f,-h,sx,sy);
            d.Gradient(330,234,1280,480,((Ink)0x245069).Alpha(.27f),night.Alpha(.01f));
            d.Picture(RailCanopy,0,0,1942,809);
            for(int j=-4;j<=4;j++){
                float px=971+j*163,py=180+4.5f*j*j;
                float a=.71f+.08f*Sin(clock*.91f+j*.21f);
                d.Glow(px,py,201,89,Butter.Alpha(a*.6f));
                d.Glow(px,py+78,291,358,Butter.Alpha(a*.28f));
            }
            for(int side=0;side<2;side++){
                int sign=side==0?-1:1;
                float x=971+sign*842;
                d.Line(x,241,x,269,3,night.Alpha(.72f));
                for(int j=0;j<3;j++){
                    float u=Fract(clock*(.94f+.17f*side)+j/3f);
                    float y=264+372*u*u;
                    float dx=x-30*u;
                    d.Taper((dx,y),(dx+2,y-15),3,1.6f,Paper.Alpha(.67f*Bell(u)),Paper.Alpha(.21f*Bell(u)));
                    d.Dot(dx,y,2.2f,Paper.Alpha(.8f*Bell(u)));
                }
            }
            d.Pop();
        }

        void InkStation(Prop a)
        {
            float saved=d.wet;
            d.wet=.35f;
            bool onward=a.bit>0;
            bool east=a.x>s.RailCar.x+s.RailCar.dx;
            float clock=p.book.quiet?0:t;
            GlassRoof(783,376);
            for(int j=-1;j<=1;j+=2){
                d.Line(j*84,-263,j*84,-226,2.12f,night);
                d.Line(j*84+.54f,-263,j*84+.54f,-226,.76f,leaf);
            }
            d.At(0,-226,1,.009f*Sin(clock*1.72f));
            d.Glow(0,37,226,121,Butter.Alpha(.17f));
            d.Fill(-123,0,246,62,night);
            d.Stain(-122,1,244,59,((Ink)0x154858).Alpha(.72f),2);
            d.Line(-121,1.4f,121,1.4f,2.31f,Gold);
            d.Line(-121,57,121,57,.89f,Gold.Alpha(.78f));
            if(onward||east){
                d.Text(east?"上海虹桥":"杭州东",0,18,23,Paper,3.8f);
                d.Text(east?"← 开往杭州东":"开往上海虹桥 →",0,43,15,Butter,1.6f);
            }else d.Text("杭州东",0,29,24,Paper,6.4f);
            d.Pop();
            d.Line(-186,-251,-186,-217,2.4f,night);
            d.At(-186,-199,1,.019f*Sin(clock*1.61f));
            d.Dot(0,0,25,night,41);
            d.Dot(0,0,22,((Ink)0xffedc8),41);
            d.Ring(0,0,23.1f,23.1f,.87f,Gold,39);
            for(int k=0;k<12;k++) {
                float r=Turn*k/12;
                d.Line(Polar(r,20),Polar(r,k%3==0?15:18),k%3==0?1.7f:1,night);
            }
            d.Line((0,0),Polar(-1.14f+clock*Turn/43200,10),2.21f,night);
            d.Line((0,0),Polar(2.25f+clock*Turn/3600,15.7f),1.51f,night);
            d.Line((0,0),Polar(-PI/2+clock*Turn/60,17.41f),.86f,Vermilion);
            d.Dot(0,0,2,Seal);
            d.Pop();
            if(onward){
                d.At(262,0);
                d.Line(0,-173,0,0,6.3f,night);
                d.Line(-1.44f,-172,-1.44f,0,1.35f,mid);
                d.Fill(-19,-201,38,77,night);
                for(int j=0;j<2;j++){
                    bool go=(p.flags&a.bit)!=0;
                    Ink lamp=j==0?Vermilion:0x91ffd3;
                    float y=-182+39*j;
                    bool lit=go==(j==1);
                    d.Dot(0,y,13,lit?lamp:mid);
                    d.Glow(0,y,75,lamp.Alpha(lit?.64f:.07f));
                    d.Arc(0,y,15,15,3.4f,5.9f,2,leaf);
                    if(lit)d.Dot(-3,y-5,2.47f,Paper.Alpha(.75f));
                }
                d.Pop();
            }else WaitingSeat(-172);
            d.wet=saved;
        }

        // The two boarding bays are in front of the train. Cut the painted
        // end as a projecting stone lip over a swept steel bracket. X runs
        // into the station, starting on the actual end of the walkable line.
        void BoardingEdge(Ledge platform,int first)
        {
            var car=s.RailCar;
            if(car==null)return;
            bool west=platform.Contains(car.x);
            float door=west?car.x:car.x+car.dx+car.w;
            if(!platform.Contains(door))return;
            float lip=west?platform.Right:platform.X;
            float offset=Abs(door-lip);
            if(!Seen(lip+(west?-135:135),140))return;
            d.Push(west?platform.w:0,0,west?-1:1);
            float screenX=d.Project((0,0)).x;
            // Trim the outer edge of the terminal bay only. Use its actual
            // scale and UVs so the paint matches across mirrored spans.
            int last=d.nVert;
            for(int i=first;i<last;i++){
                var edge=d.vertices[i];
                if(edge.uv.y!=0||edge.uv.x<0||Abs(edge.p.x-screenX)>p.zoom)continue;
                int next=west?-1:1;
                var inner=d.vertices[i+next];
                float span=Abs(inner.p.x-edge.p.x)/p.zoom;
                const float joint=88;
                float u=(inner.uv.x-edge.uv.x)/span;
                float U(float x)=>edge.uv.x+u*(x+.55f);
                void Trim(int index) {
                    var v=d.vertices[index];
                    d.vertices[index]=new Vertex((d.Project((joint,0)).x,v.p.y),(U(joint),v.uv.y),v.tint);
                }
                Trim(i);
                Trim(i+(west?1:3));
                Bearing(joint,U(0),u);
                break;
            }
            BoardingSill(offset,west);
            d.Pop();
        }

        void Bearing(float joint,float start,float scale)
        {
            Ink steel=0xb7c8ec,edge=0x31394e;
            // The sheet's flagstones, yellow stripe, flange and hanging
            // cables all have different returns. Only the central pier
            // continues below this crop.
            void Course(float x,float y,float x2,float y2){
                int first=d.nVert;
                d.Image(StationFooting,x,y,joint-x,y2-y,start+x*scale,.087f+y/293,
                    start+joint*scale,.087f+y2/293,steel);
                var v=d.vertices[first+3];
                d.vertices[first+3]=new Vertex(d.Project((x2,y2)),(start+x2*scale,v.uv.y),v.tint);
            }
            Course(16,-9,0,0);
            Course(0,0,2,8);
            Course(2,8,5,11);
            Course(5,11,9,19);
            Course(9,19,13,20);
            Course(13,20,19,29);
            Course(19,29,30,37);
            Course(30,37,46,43);
            Course(46,43,64,47);
            // The rail underneath terminates behind this capital. The outer
            // knee bolts to the splice plate just inside the curved return.
            // Both runouts (134 and 154 from the lip) lie inside the
            // stem, between 118 and 165. Keep the rear knee clear of the bay.
            d.Image(StationFooting,65,45,152,149,.344f,.238f,.64f,.82f,steel);
            d.WashImage(StationFooting,65,194,152,275,.344f,.82f,.64f,1,steel,steel.Alpha(0));
            // A riveted splice and the upturned flange seat the projecting
            // slab. Bring the wash of the underside around the exposed end.
            d.Image(StationFooting,65,19,17,27,.217f,.152f,.24f,.245f,steel);
            d.Brush((12,19),(23,41),(49,46),(78,48),4,7,2,edge,night);
            d.Brush((13,19),(24,38),(48,44),(72,45),1,2.6f,.2f,Paper.Alpha(.52f),Gold.Alpha(.21f));
            d.Wash(40,29,23,11,leaf.Alpha(.29f),4);
            d.Wash(21,16,23,12,Gold.Alpha(.15f),8);
            d.Brush((0,0),(.5f,11),(6,17),(11,19),1.6f,3.2f,2,edge,night);
            d.Brush((1,1),(3,11),(5,15),(9,18),1.4f,1.7f,.4f,Butter,mid);
            d.Brush((3,8),(8,12),(39,10),(117,10),1.6f,1.3f,.2f,Gold,Gold.Alpha(.27f));
            d.Brush((0,0),(2,-1),(6,-4),(12,-5),1.2f,1.7f,.2f,Butter,Cream.Alpha(.27f));
        }

        void BoardingSill(float at,bool west)
        {
            // Keep the tread in the paving when the train leaves. Only light
            // coming through the open door follows the carriage.
            var car=s.RailCar;
            float amount=DoorOpening(west);
            float open=car.alpha*amount;
            d.At(at,0);
            d.Gradient(-23,-4,46,9,0xccbb93,mid);
            d.Stain(-22,-3,44,8,((Ink)0xb1a285).Alpha(.53f),5);
            d.Line(-23,5,23,5,1.4f,night.Alpha(.77f));
            for(int j=-5;j<=5;j++) {
                d.Line(j*4,-2.5f,j*4,3,1.2f,night.Alpha(.42f));
                d.Line(j*4+.8f,-2.5f,j*4+.8f,2.8f,.6f,Paper.Alpha(.62f));
            }
            d.Brush((-at,0),(-at*.6f,1),(-13,.3f),(76,0),1.5f,3,.2f,
                Butter.Alpha(.56f+.42f*open),Gold.Alpha(.22f));
            if(open>0){
                float half=27*car.w/(EastDoor-WestDoor);
                float outer=(west?car.x-car.X:car.X-car.x-car.dx)-half;
                float center=outer+half*amount;
                d.Glow(center,0,86,22,Butter.Alpha(.66f*open));
                d.Glow(center,17,36,34,Gold.Alpha(.32f*open));
                d.Line(outer,0,center+half*amount,0,1.8f,Paper.Alpha(.93f*open));
            }
            d.Pop();
        }

        void InkShelter()
        {
            float saved=d.wet;
            d.wet=.48f;
            // The shelter beside the east vestibule needs one clear bay for
            // boarding between the first column and the end of the bench.
            var car=s.RailCar;
            bool dock=Abs(d.Project((0,0)).x-p.ToView(car.x+car.dx+car.w,car.y).x)<160*p.zoom;
            if(dock)d.At(24,0);
            GlassRoof(dock?408:474,304);
            WaitingSeat(dock?-68:-85);
            if(dock)d.Pop();
            d.wet=saved;
        }

        void WaitingSeat(float x)
        {
            d.At(x,0);
            Ink wood=0x824728,light=0xefbb73;
            for(int j=0;j<2;j++){
                float u=20+j*126;
                d.Taper((u,-75),(u,-2),5,8,mid,night);
                d.Line(u-8,0,u+8,0,3,night);
                d.Brush((u,-51),(u+12,-51),(u+14,-28),(u,-24),2.6f,5,3,leaf,mid,8);
            }
            for(int j=0;j<4;j++) {
                float y=-74+j*11+(j==3?4:0);
                d.Gradient(0,y,166,8,light.To(wood,.38f),wood);
                d.Line(0,y,166,y,1,light);
                d.Line(1,y+8,166,y+8,1.86f,night);
                for(int k=0;k<2;k++)d.Dot(20+k*126,y+4,1.21f,night);
            }
            d.Pop();
        }

        void InkLuggage()
        {
            float saved=d.wet;
            d.wet=.41f;
            for(int j=0;j<2;j++) {
                d.At(j*55,-4,j==0?1:.78f,j==0?-.036f:.067f);
                Ink hide=j==0?0x984626:0x204258;
                Ink edge=hide.To(night,.58f);
                for(int k=0;k<2;k++) {
                    float u=14+17*k;
                    d.Line(u,-97,u,-64,2.64f,night);
                    d.Line(u+.63f,-97,u+.63f,-64,.69f,Paper.Alpha(.6f));
                    d.Dot(k==0?7:39,1,3.3f,night);
                }
                d.Line(12,-97,34,-97,4.52f,night);
                d.Gradient(0,-65,46,65,hide.To(Gold,.38f),hide);
                d.Stain(0,-65,46,65,hide.Alpha(.47f),7+j);
                d.Line(0,-64,46,-64,1.52f,Gold);
                d.Line(0,0,46,0,2.4f,edge);
                for(int k=0;k<2;k++){
                    float u=k==0?8:37;
                    d.Line(u,-66,u,0,4,edge);
                    d.Fill(u-2.65f,-36,5.3f,6,Gold);
                    d.Fill(u-1.7f,-34,3.4f,3,hide);
                }
                d.At(23,-64,1,.27f+.077f*Sin(t*2.56f+j));
                d.Line(0,0,0,8,1.24f,edge);
                d.Fill(-4.8f,6,9.6f,14,Paper);
                d.Line(-3,12,3,12,1,Gold);
                d.Pop();d.Pop();
            }
            d.wet=saved;
        }
    }
}
