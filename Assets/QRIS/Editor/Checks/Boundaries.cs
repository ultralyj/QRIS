using System;
using System.IO;
using static System.MathF;

namespace Qris
{
    sealed partial class TestRoute : IPostcard
    {
        int snaps;
        public bool SavePicture(Game g) {snaps++;return g.lens!=null;}
        static void Assert(bool result,string what)
        {
            if(!result)throw new InvalidOperationException(what);
        }

        static void FileTests()
        {
            string dir=Path.Combine(Path.GetTempPath(),"qris-bookmark-"+Guid.NewGuid().ToString("N"));
            string path=Path.Combine(dir,"sample.dat");
            try {
                Bookmark file=new Bookmark(path);
                var b=new Album {stage=2,unlocked=3,pages=9,bells=3,started=true,x=2911,y=405};
                string v1=b.Encode();b.pages=13;string v2=b.Encode();b.pages=15;string v3=b.Encode();
                Assert(file.Read()=="","new file");
                file.Put(v1);file.Put(v2);file.Put(v3);file.Put(v3);
                Assert(File.ReadAllText(path+".prev")==v2&&file.Read()==v3,"rotate saves, ignore duplicates");
                File.WriteAllText(path,"Q3|3|2|4");
                Assert(file.Read()==v2&&file.Recovered,"recover a truncated save");
                file.Put(v3);
                Assert(file.Read()==v3&&File.ReadAllText(path+".prev")==v2,"repairs do not replace the backup");
                File.Delete(path);File.Delete(path+".prev");File.WriteAllText(path+".new",v1);
                Assert(file.Read()==v1,"recover a lost rename");
                file.Put(v2);
                Assert(file.Read()==v2&&File.ReadAllText(path+".prev")==v1,"scratch recovery");
                Assert(!Album.TryRead(v1.Replace("Q3|2|","Q3|-1|"),out _),"invalid chapter");
                Assert(!Album.TryRead(v1.Replace("Q3|2|","Q3|4|"),out _),"locked chapter");
                Assert(!Album.TryRead("abc",out _),"invalid string");
            }
            finally {if(Directory.Exists(dir))Directory.Delete(dir,true);}
            Console.WriteLine("PASS · atomic bookmark, duplicate, truncated, interrupt, range");
        }

        Passage From(int n,int flags,float x,float y)
        {
            p=new Passage(n,new Album {stage=n,unlocked=n,bells=flags,x=x,y=y,started=true},this,false,true);
            held=0;ticks=0;log="boundary";
            Wait(.25f);
            Check(p.floor!=null&&Abs(p.x-x)<7,"test anchor");
            return p;
        }

        void MotionChecks()
        {
            float original=Dt;
            foreach(int hz in new[]{24,30,45,60,75,90,120,144}) {
                Dt=1f/hz;
                From(2,7,9280,670);
                for(int j=0;j<hz;j++)Step(Key.Right);
                Step(Key.Left);
                Check(p.drape.turning&&p.drape.turnFrom==1&&p.drape.crossing>0,"first reverse input");
                float last=p.drape.direction;
                for(int j=1;j<=hz*.46f;j++){
                    Step();
                    Check(p.drape.direction<=last,"release interrupted a turn");
                    last=p.drape.direction;
                }
                Check(!p.drape.turning&&last==-1&&p.vx==0,"settle after a tap");
                for(int j=0;j<Max(2,hz/10);j++)Step(Key.Right);
                float part=p.drape.crossing;
                Step(Key.Left);
                Check(p.drape.turnFrom==-1&&p.drape.crossing<part,"retracing interrupted motion");
                for(int j=0;j<hz/2;j++)Step(Key.Right);
                Check(p.drape.direction==1&&p.vx>300,"complete a sprint");

                From(8,1,1145,646);
                for(int j=0;j<hz*2;j++)Step(Key.Right|Key.Down);
                Check(p.swimming&&p.wet>.9f&&p.drape.swimStroke>0,"dive and pull");
                int mask=0;
                for(int j=0;j<hz;j++) {
                    Step(Key.Right);
                    mask|=1<<(int)(p.drape.swimStroke*8);
                }
                Check(mask==255,"a complete stroke");
                Step(Key.Left);
                Check(p.drape.turning&&p.drape.turnFrom==1,"enter water turn");
                Wait(.51f);
                Check(!p.drape.turning&&p.face==-1&&p.drape.direction==-1,"resurface from a roll");
            }
            Dt=original;
            Console.WriteLine("PASS · tap, release, interrupted reversals, eight swim poses and roll at eight rates");
        }
        void StopChecks()
        {
            float original=Dt,largest=0,aisle=0;
            int count=0;
            foreach(int hz in new[]{24,30,45,60,75,90,120,144})
            foreach(bool quiet in new[]{false,true})
            foreach(bool theatre in new[]{false,true})
            foreach(int dir in new[]{-1,1}) {
                Dt=1f/hz;
                From(theatre?0:2,theatre?3:7,theatre?(dir>0?8300:8870):9280,670);
                p.book.quiet=quiet;
                for(int j=0;j<hz;j++)Step(dir>0?Key.Right:Key.Left);
                Check(dir*p.vx>350,"running before stop");
                float release=p.camX;
                Until(()=>p.vx==0,hz);
                float stop=p.camX,scale=p.zoom;
                Check(dir*(stop-release)>=-.02f,"camera reversed during braking");
                for(int j=0;j<hz*2;j++) {
                    Step();
                    float tail=dir*(p.camX-stop);
                    Check(tail>=-.02f&&tail<=(theatre?2.5f:10),"camera travelled after the last step");
                    if(theatre) {
                        Check(Abs(p.zoom-scale)<.0002f,"seat zoom before input");
                        aisle=Max(aisle,tail);
                    }
                    largest=Max(largest,tail);
                }
                count++;
            }
            Dt=original;
            Console.WriteLine($"PASS · {count} run stops, no reverse pan. Max settling {largest:F2}, theatre {aisle:F2} world units");
        }
        void RunChecks()
        {
            MotionChecks();
            StopChecks();
            From(6,15,9780,540);
            p.book.guide=false;
            Check(p.captionTime>0&&p.caption.Contains("未来"),"imagined scene on resume");
            Step(Key.Sing);Wait(1.1f);
            Check(p.ending>1&&p.captionTime>0,"thought before opening the ring box");

            From(7,0,2337,576);Step(Key.Sing);
            for(int j=0;j<103;j++)Step(Key.Left);
            Step(Key.Sing);
            Check(p.flags==3&&p.caption.Contains("爪子"),"quick return to the kite");
            Wait(1.5f);
            Check(p.caption.Contains("线轴")&&p.captionTime>2,"spool line follows the dog");

            From(8,3,3920,605);Swim(6870,1280);Step(Key.Sing);
            Check(p.flags==11&&p.caption.Contains("回头"),"deep star first");
            Swim(5170,928);Step(Key.Sing);
            Check(p.flags==15&&p.caption.Contains("上去"),"last star in reverse order");
            Console.WriteLine("PASS · tea house resume, swift kite pickup, underwater stars in reverse");
            // Use local fixtures to test edge cases separately from --journey.
            for(int i=0;i<9;i++) {
                var stage=new Stage(i);
                From(i,stage.all,stage.Exit.x,stage.Exit.y);
                for(int j=0;j<120;j++)Step(Key.Right);
                p.Save();
                var atEnd=Album.Read(saved);
                Check(atEnd.x<=stage.limit&&atEnd.x>=stage.Exit.x,"bookmark past chapter exit "+i);
                var restored=new Passage(i,atEnd,this,false,true);
                Check(restored.near==restored.level.Exit,"restore at exit "+i);
                atEnd.x=stage.limit+2;
                if(i==2)atEnd.y=610;
                restored=new Passage(i,atEnd,this,false,true);
                Check(restored.near==restored.level.Exit&&restored.x==stage.limit,"legacy exit overrun "+i);
                foreach(var wall in stage.gates) {
                    int valid=stage.all&~wall.need;
                    var target=stage.NextMark(valid);
                    if(target==null||target.order!=0||target.y>800||target.kind==Sign.Kite)continue;
                    if(i==7&&wall.need==1)valid=0;
                    if(i==4&&wall.need==2)valid=1;
                    var m=From(i,valid,target.x,target.y);
                    for(int j=0;j<106;j++)Step(Key.Right);
                    Check(m.near!=null&&m.near.bit==target.bit,"ran past gate "+i);
                    Step(Key.Right|(target.kind==Sign.Together?Key.Down:Key.Sing));
                    Check(target.On(m.flags),"cannot open gate "+i);
                }
            }
            Console.WriteLine("PASS · hold right, save and reload at all nine exits, including legacy overrun");
            Console.WriteLine("PASS · keep moving to single-step gates, activate at far edge");

            From(0,0,250,670);
            Step(Key.Sing);Wait(.35f);
            Check(p.bearing.bit==1&&p.flight>0&&p.flags==0,"swallow");
            for(int j=0;j<315;j++)Step(Key.Right);
            Step(Key.Right|Key.Sing);
            for(int j=0;j<290;j++)Step(Key.Right);
            Check(p.x>1500&&p.floor!=null,"kept running over the first bridge");
            while(p.respawn<=0&&p.time<20)p.Step(new Controls{held=Key.Right},Dt);
            Check(p.respawn>0,"fall detection");
            for(int j=0;j<138;j++)p.Step(default,Dt);
            Check(p.floor!=null&&p.flags==1&&p.x>1700,"fall recovery");

            From(1,0,3130,615);Step(Key.Sing);
            Check(p.flags==0&&p.flight>0&&p.bearing.order==1,"wrong note");
            E(3400,2);Go(3130);Step(Key.Sing);
            Check(p.flags==3&&p.level.NextNote(p.flags).order==3,"correct note");
            From(8,1,4200,605);Step(Key.Sing);
            Check(p.bearing.x==2420&&p.bearing.y==1180&&p.flight>0,"underwater return direction");
            Console.WriteLine("PASS · swallow, water clue, motif, fall and restore");

            From(2,3,2911,405);
            Check(p.floor.kind==Land.Causeway&&p.y==670&&p.flags==3,"v0.1 bridge migration");
            From(2,0,250,670);
            E(760,1);E(3220,2);Go(5500);E(7500,4);Go(9920);Go(11650);
            Check(p.floor.kind==Land.Causeway&&p.flags==7&&p.book.pages==0&&p.missed==0&&p.level.ledges.Count==1,"no jump bridge");
            Console.WriteLine("PASS · legacy save and continuous journey from Longhua to the sunset");

            From(4,3,4470,Stage.RailPlatformY);
            for(int j=0;j<245;j++) {
                Step(Key.Right);
                Check(Abs(p.ToView(p.x,p.y).y-652)<.02f,"station floor moved during camera zoom");
            }
            Check(p.inTransit&&p.riding,"board the train");
            for(int j=0;j<390;j++)Step(Key.Right|Key.Jump);
            Go(8180);
            Wait();
            Check(!p.inTransit&&p.train==1&&p.floor.kind==Land.Rail,"arrival platform");
            for(int j=0;j<300;j++)Step(Key.Left);
            Check(p.inTransit&&p.riding,"return train");
            Step(Key.Jump|Key.Left);
            Go(4460);Wait();
            Check(!p.inTransit&&p.train==0&&p.floor.kind==Land.Rail,"return platform");
            for(int j=0;j<515;j++)Step(Key.Right);
            Check(p.inTransit,"board again");
            p.Step(new Controls{tap=Key.Reset},Dt);
            for(int j=0;j<147;j++)p.Step(default,Dt);
            Check(!p.inTransit&&p.train==0&&p.floor!=null&&p.flags==3,"reset during travel");
            Console.WriteLine("PASS · train forward, jump on board, disembark, return, reboard, reset");

            saved="";game=new Game(this);Rest(2);Tap(Key.Book);
            Tap(Key.Right);Tap(Key.Up);Tap(Key.Up);Tap(Key.Accept);Rest(6);
            Assert(game.clue==0&&game.toast<=0,"a clue stays with its envelope");
            Tap(Key.Down);Assert(game.clue<0,"a clue never follows another envelope");
            Tap(Key.Accept);Assert(game.clue==1,"second letter clue");
            Tap(Key.Back);Assert(game.clue<0,"no floating clue after closing the book");
            Tap(Key.Book);Tap(Key.Down);Tap(Key.Right);Tap(Key.Up);
            Assert(game.screen==Page.Book&&game.focus==13,"hidden album commands");
            Tap(Key.Left);Tap(Key.Up);Tap(Key.Back);Tap(Key.Accept);Screen(Page.Walk);
            Rest(.5f);p=game.walk;Go(777);Step(Key.Sing);Wait(.45f);
            game.Blur();float frozen=p.time;Rest(.32f);game.Wake();
            Check(game.screen==Page.Pause&&p.time==frozen,"lost focus");
            Tap(Key.Back);Tap(Key.Book);Tap(Key.Right);Tap(Key.Accept);Screen(Page.Walk);
            Check(game.walk.replay&&game.walk.flags==0,"replay opening");
            Rest(.32f);Tap(Key.Pause);Tap(Key.Up);Tap(Key.Accept);Screen(Page.Title);Rest(1.4f);
            Tap(Key.Accept);Screen(Page.Walk);
            Check(!game.walk.replay&&game.walk.flags==1,"resume after gallery");
            Console.WriteLine("PASS · hidden album entries, focus loss, replay and resume");
            Rest(1);
            Frame(Key.Right|Key.Jump);Frame(Key.Right);
            p=game.walk;
            float at=game.elapsed,t=p.time,x=p.x,y=p.y;
            string original=game.book.Encode();
            Frame(Key.Right|Key.Photo);
            for(int i=0;i<120;i++)Frame(Key.Right);
            Check(game.lens!=null&&game.lens.zoom==1&&snaps==0,"hold walking direction entering photo");
            Rest(.2f);Tap(Key.Jump);Tap(Key.Next);
            for(int i=0;i<200;i++)Frame(Key.Down|Key.Left);
            var lens=game.lens;
            Check(lens.zoom>1.7f&&lens.Offset.x<.01f&&lens.Offset.y+900*lens.zoom>=899.98f,"camera bounds");
            Tap(Key.Book);Check(lens.hidden,"viewfinder");
            Frame(Key.Sing);Frame(Key.None);Tap(Key.Accept);
            Check(snaps==1,"explicit shutter with cooldown");
            game.Blur();Rest(.3f);game.Wake();
            Check(game.screen==Page.Walk&&game.lens==lens&&t==p.time&&at==game.elapsed&&p.x==x&&p.y==y,"freeze airborne");
            Check(original==game.book.Encode(),"no changes to journey");
            Frame(Key.Back);Check(game.lens==null&&t==p.time,"resume exact pose");
            Rest(.25f);Check(p.time>t,"motion after shutter");
            Console.WriteLine("PASS · photo mode, held direction, pan, crop, focus loss, shutter and clean resume");
        }
        public static int Edges()
        {
            FileTests();new TestRoute().RunChecks();return 0;
        }
    }
}
