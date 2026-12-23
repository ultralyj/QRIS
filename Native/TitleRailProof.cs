using System;
using static System.MathF;
using static Qris.Q;

namespace Qris
{
    partial class Player
    {
        void RailProof(bool film)
        {
            const string dir=".work/title/";
            var pen=new Painter(c);
            Passage p=null;
            Ledge car=null;
            void Set(float x,float y,int flags,float stop=0){
                // Enter through the bookmark reader so the camera's zoom,
                // previous subject and platform pivot match a real arrival.
                var album=new Album{started=true,stage=4,unlocked=4,pages=(1<<18)-1,x=x,y=y,bells=flags};
                p=new Passage(4,album,this,true,true);
                car=p.level.RailCar;
                if(p.x!=x||p.y!=y||p.flags!=flags||p.train!=stop||p.floor==null)
                    throw new Exception("Unexpected rail bookmark at "+x);
                p.time=6;p.colour=1;
                foreach(var g in p.level.ledges)g.Update(p.time,0,p.flags,p.train,true);
                p.drape.Settle(p);
            }
            void Paint(string name){
                c.Begin(p.time);
                pen.Scene(p);
                if(!film&&(name=="embark"||name=="arrive"||name=="inCar"||name=="returning"||name=="back"))
                    MeasureRailContact(p,car,name);
                Draw(film?"-":dir+name+".png");
            }
            void Dock(string name,bool east,float zoom=1.65f,float pan=0){
                float cx=p.camX,cy=p.camY,z=p.zoom;
                p.camX=(east?8099:4691)+pan;p.camY=554;p.zoom=zoom;
                Paint(name);
                p.camX=cx;p.camY=cy;p.zoom=z;
            }
            if(!film){
                VerifyRailReveal();
                VerifyRailBookmarks();
                VerifyRailJumps(pen,dir);
                TestRoute.RailLandings((walk,i)=>{
                    c.Begin(walk.time);
                    pen.Scene(walk);
                    Draw(dir+"landing"+i+".png");
                });
                Set(243,Stage.RailPlatformY,0);Paint("stationWest");
                Set(2720,Stage.RailPlatformY,1);Paint("shelter");
                Set(4550,Stage.RailPlatformY,3);Paint("signal");
                Set(8540,Stage.RailPlatformY,3,1);Paint("stationEast");
                foreach(bool east in new[]{false,true}){
                    string side=east?"east":"west";
                    Set(east?8418:4510,Stage.RailPlatformY,3,east?1:0);
                    if(east){
                        p.face=-1;p.drape.Settle(p);
                        Dock("eastReference",true,1.5f);
                        // Camera right at 8209, just short of the x=9000
                        // sign's culling bound. The lip must already be whole.
                        Dock("eastApproach",true,2,-290);
                    }
                    Dock(side+"Dock",east);
                    Dock(side+"Sill",east,2.25f);
                    // Stay on the platform and inspect the exposed bearing
                    // after the train has cleared the station in each direction.
                    p.train=1-p.train;
                    car.Update(p.time,0,p.flags,p.train,true);
                    Dock(side+"Empty",east);
                }
            }
            Set(4500,Stage.RailPlatformY,3);
            bool outbound=false,arrived=false,returning=false,back=false;
            float full=0,returned=0,low=880,high=0,drift=0;
            float baseline=p.ToView(p.x,p.y).y;
            bool firstMid=false,secondMid=false;
            for(int j=0;j<2100;j++){
                bool active=p.inTransit;
                Key button=Key.Right;
                if(active)button=p.boarded<2.36f?Key.Right:p.boarded<4.73f?Key.Left:
                    p.boarded<6.88f?Key.Right:p.boarded<7.74f?Key.Left:0;
                else if(arrived&&full>.58f||back)button=Key.Left;
                if(arrived&&!returning)full+=1/60f;
                if(!arrived&&j<130||active&&p.boarded>3&&p.boarded<4)button|=Key.Umbrella;
                var keys=new Controls{held=button};
                p.Step(keys,Game.Tick);p.Step(keys,Game.Tick);
                drift=Max(drift,Abs(p.ToView(p.x,p.y).y-baseline));
                if(!outbound&&p.inTransit){
                    outbound=true;
                    if(!film)Paint("embark");
                }
                if(!firstMid&&p.train>.48f) {
                    firstMid=true;
                    if(!film)Paint("inCar");
                }
                if(!film&&p.inTransit&&p.boarded>=2.45f&&p.boarded<2.45f+2*Game.Tick)
                    Dock(arrived?"eastLeaving":"westLeaving",arrived);
                if(!film&&p.inTransit&&p.boarded>=8.66f&&p.boarded<8.66f+2*Game.Tick)
                    Dock(arrived?"westOpening":"eastOpening",!arrived,2.25f);
                if(!arrived&&p.train==1&&!p.inTransit){
                    arrived=true;
                    if(!film)Paint("arrive");
                }
                if(arrived&&p.inTransit)returning=true;
                if(returning&&!secondMid&&p.train<.51f){
                    secondMid=true;
                    if(!film)Paint("returning");
                }
                if(returning&&p.train==0&&!p.inTransit) {
                    if(!back&&!film)Paint("back");
                    back=true;returned+=1/60f;
                }
                if(p.inTransit) {
                    if(!p.riding)throw new Exception("No foot contact during rail passage");
                    if(p.open)throw new Exception("Open umbrella in cabin");
                    low=Min(p.x-car.X,low);high=Max(p.x-car.X,high);
                    if(Abs(p.y-car.Top(p.x))>.1f)throw new Exception("Car floor mismatch");
                    if(car.Y!=Stage.RailPlatformY||car.Top(car.Right)!=Stage.RailPlatformY)
                        throw new Exception("Car left the level track");
                }
                if(film)Paint("");
                if(returned>2.47f)break;
            }
            Console.Error.WriteLine($"Train · boarded {outbound} arrived {arrived} returned {back}, cabin range {low:F1}–{high:F1} x {p.x:F1} y {p.y:F1}");
            // MoveOnLand starts braking at x=192 and x=652 in the moving
            // cabin; inertia is allowed within the hard limits of 88 and 792.
            if(!back||low>192||high<652||low<87.99f||high>792.01f)
                throw new Exception("Rail direction or bounds");
            if(drift>.02f)throw new Exception("Rail camera moved the platform vertically");
            if(!film)Console.WriteLine($"PASS · round trip foot line {baseline:F2}, max vertical drift {drift:F4} px");
        }

        void VerifyRailReveal()
        {
            var stage=new Stage(4);
            var car=stage.RailCar;
            for(int i=0;i<120;i++){
                car.Update(i*Game.Tick,Game.Tick,2,i/119f);
                if(car.Y!=Stage.RailPlatformY||car.Top(car.Right)!=car.Y)
                    throw new Exception("Rail height changed during signal reveal or travel");
            }
            if(!car.Solid||car.X!=car.x+car.dx)throw new Exception("Train failed to reach the far stop");
        }

        void VerifyRailBookmarks()
        {
            // Coordinates written by the earlier flat approaches, two ramps,
            // and both ends of the station road. Use the actual Q3 reader.
            foreach(var spot in new[]{(250,670),(2231,654),(4470,626),(4748,626),
                (8052,591),(8700,591),(9455,621),(10240,658),(11970,658)}) {
                var old=new Album{started=true,stage=4,unlocked=6,x=spot.Item1,y=spot.Item2,
                    bells=3,pages=(1<<8)|(1<<9)};
                var p=new Passage(4,Album.Read(old.Encode()),this,true,true);
                if(p.x!=old.x||p.y!=p.floor.Top(p.x)||p.y!=Stage.RailPlatformY||!p.floor.Stable||
                    p.flags!=old.bells||p.book.pages!=old.pages||p.train!=(old.x>=7990?1:0))
                    throw new Exception($"Rail bookmark ({old.x}, {old.y}) restored to ({p.x}, {p.y})");
            }
            Console.Error.WriteLine("PASS · 9 legacy rail bookmarks retained position, platform, train direction, flags and letters");
        }

        void VerifyRailJumps(Painter pen,string dir)
        {
            foreach(int direction in new[]{1,-1}) {
                var book=new Album{stage=4,unlocked=4,started=true,bells=3,
                    x=direction>0?4500:8300,y=Stage.RailPlatformY};
                var p=new Passage(4,book,this,true,true);
                var car=p.level.ledges.Find(g=>g.kind==Land.Train);
                Key forward=direction>0?Key.Right:Key.Left;
                float dest=direction>0?1:0;
                bool entered=false,aboard=false,jumpedInCar=false,landedInCar=false,exited=false,outside=false;
                bool openedOnApproach=false,folded=false;
                float entryRise=0,cabinRise=0,exitRise=0;
                int releaseTick=0;
                for(int j=0;j<2400;j++) {
                    bool jump=false;
                    float oldVy=p.vy;
                    float fromDoor=direction>0?p.x-car.X:car.Right-p.x;
                    if(!entered&&fromDoor>-65){
                        if(p.floor?.kind!=Land.Rail)throw new Exception("Door jump did not start on the platform");
                        entered=true;jump=true;
                    }
                    if(p.inTransit&&p.boarded>3&&!jumpedInCar){
                        if(!p.riding)throw new Exception("Cabin jump did not start on the aisle");
                        jumpedInCar=true;jump=true;
                    }
                    if(p.train==dest&&!p.inTransit&&aboard&&!exited&&fromDoor>car.w-80){
                        if(!p.riding)throw new Exception("Exit jump did not start inside the car");
                        exited=true;jump=true;
                    }
                    if(jump)releaseTick=j+35;
                    p.Step(new Controls{held=forward|Key.Umbrella|(j<releaseTick?Key.Jump:0),tap=jump?Key.Jump:0},Game.Tick);
                    if(jump&&p.floor!=null)throw new Exception("Jump input failed at threshold or in car");
                    if(p.respawn>0)throw new Exception("Fall during door crossing");
                    if(!entered&&p.open&&p.umbrella>.9f)openedOnApproach=true;
                    if(entered&&!aboard)entryRise=Max(entryRise,car.Y-p.y);
                    if(exited)exitRise=Max(exitRise,car.Y-p.y);
                    if(oldVy<0&&p.vy>=0&&p.floor==null){
                        string view=exited?(direction>0?"eastJumpOut":"westJumpOut"):
                            jumpedInCar?(direction>0?"cabinHop":"returnHop"):
                            direction>0?"westJumpIn":"eastJumpIn";
                        c.Begin(p.time);pen.Scene(p);Draw(dir+view+".png");
                    }
                    if(p.inTransit){
                        aboard=true;
                        if(p.open)throw new Exception("Umbrella opened inside moving train");
                        if(p.umbrella<.02f)folded=true;
                        if(jumpedInCar&&!jump&&p.riding)landedInCar=true;
                        if(p.y>car.Y+.1f)throw new Exception("Passed through the cabin during a jump");
                        if(jumpedInCar)cabinRise=Max(cabinRise,car.Y-p.y);
                    }
                    if(exited&&!p.riding&&p.floor?.kind==Land.Rail&&p.open&&p.umbrella>.9f){
                        outside=true;break;
                    }
                }
                if(!outside||!openedOnApproach||!folded||!landedInCar)
                    throw new Exception($"Rail jump {direction}: approach {openedOnApproach}, folded {folded}, landed {landedInCar}, exit {outside}, x {p.x} y {p.y}");
                if(cabinRise<24||cabinRise>Stage.RailCabinHopHeight+3||entryRise<90||exitRise<90)
                    throw new Exception($"Rail clearance {direction}: door entry {entryRise:F1}, cabin {cabinRise:F1}, door exit {exitRise:F1}");
                Console.Error.WriteLine($"direction {direction} · door jump in {entryRise:F1}, cabin hop {cabinRise:F1}, door jump out {exitRise:F1}");
            }
            Console.Error.WriteLine("PASS · jumped across both doors in both directions, jumped and landed in the moving cabin, umbrella folded aboard and reopened on each platform");
        }

        void MeasureRailContact(Passage p,Ledge car,string name)
        {
            c.Finish();
            int train=Art.Id("TitleTrain");
            for(int i=0;i<c.nBatch;i++) {
                var batch=c.batches[i];
                if(batch.image!=train||batch.count<6)continue;
                int index=c.indices[batch.start];
                V corner=c.vertices[index].p,across=c.vertices[index+1].p-corner,down=c.vertices[index+3].p-corner;
                if(across.x<p.zoom*car.w)continue; // distant train on a separate bridge
                V Pixel(int x,int y)=>corner+across*(x/2172f)+down*(y/724f);
                float door=Max((Pixel(235,431)-p.ToView(car.X,car.Y)).Length,
                    (Pixel(1821,431)-p.ToView(car.Right,car.Y)).Length);
                float tread=0;
                int visible=0;
                foreach(int x in new[]{195,352,1759,1917}){
                    V wheel=Pixel(x,512);
                    if(wheel.x<0||wheel.x>1600)continue;
                    float gap=float.PositiveInfinity;
                    // The viaduct is drawn before the car. Exclude cabin
                    // trim and overlay strokes from the contact measurement.
                    for(int j=0;j<index-1;j++){
                        var a=c.vertices[j];var b=c.vertices[j+1];
                        if(a.uv.x<0&&a.p.x<=wheel.x&&b.p.x>=wheel.x&&
                            b.p.x-a.p.x>80&&Abs(a.p.y-b.p.y)<.001f)
                            gap=Min(gap,Abs(a.p.y-wheel.y));
                    }
                    tread=Max(tread,gap);visible++;
                }
                if(visible==0||door>.01f||tread>.01f)
                    throw new Exception($"{name}: painted thresholds {door:F4} px, wheel gap {tread:F4} px");
                Console.Error.WriteLine($"{name} · door/floor {door:F4} px, {visible} visible wheel/rail contacts within {tread:F4} px");
                return;
            }
            throw new Exception("No foreground train painting at "+name);
        }
    }

    sealed partial class TestRoute
    {
        internal static void RailLandings(Action<Passage,int> capture)
        {
            var run=new TestRoute();
            var seen=new System.Collections.Generic.HashSet<Ledge>();
            run.OnStep=(walk,input,tick)=>{
                var step=walk.floor;
                if(step?.kind!=Land.Lift||!seen.Add(step))return;
                if(Abs(walk.y-step.Y)>.01f)throw new Exception("Missed station stair tread");
                Console.Error.WriteLine($"landing {seen.Count} · feet ({walk.x:F1}, {walk.y:F1}), tread y {step.Y:F1}");
                capture(walk,seen.Count);
            };
            run.RunOne(4,false);
            if(seen.Count!=4)throw new Exception("Station route failed to land on all four treads");
        }
    }
}
