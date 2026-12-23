using System;
using System.Diagnostics;
using System.Threading;

namespace Qris
{
    partial class Player
    {
        partial void YangProof(string[] args);
        partial void TitleProof(string[] args);
        partial void TheatreProof(string[] args);
        static int Review(string[] args)
        {
            if(args[0]=="--test")return TestRoute.Run(args);
            if(args[0]=="--journey")return TestRoute.Trip(args);
            if(args[0]=="--edges")return TestRoute.Edges();
            if(args[0]=="--footsteps")return TestRoute.Footsteps();
            if(args[0]=="--timing"){using(var take=new Performance())take.Play();return 0;}
            var host=new Player(1600,900,args[0]=="--details");
            if(args[0]=="--details"){host.DetailChecks();return 0;}
            if(args[0]=="--lyj"){host.YangProof(args);return 0;}
            if(args[0]=="--title"){host.TitleProof(args);return 0;}
            if(args[0]=="--theatre"){host.TheatreProof(args);return 0;}
            if(args[0]=="--scene"||args[0]=="--places"){host.Study(args);return 0;}
            if(args[0]=="--change"||args[0]=="--turnkeys"){host.ChangeCourse(args[0]=="--change");return 0;}
            if(args[0]=="--pose"){host.Poses();return 0;}
            if(args[0]=="--block"){System.IO.Directory.CreateDirectory(".work/v2/boards");foreach(string name in args[1..])host.Blocking(name);return 0;}
            if(args[0]=="--movement"||args[0]=="--keys"){host.Movement(args[0]=="--movement");return 0;}
            if(args[0]=="--screens"){host.Screens();return 0;}
            Console.Error.WriteLine("Use --playtest, --test, --journey, --edges, --footsteps, --details, --timing, --scene, --screens or --pose.");
            return 1;
        }
        void Screens()
        {
            var brush=new Painter(c);
            var g=new Game(this);
            void Wait(float t) {
                int n=(int)Math.Ceiling(t*60);
                for(int j=0;j<n;j++)g.Advance(default,1/60f);
            }
            void Capture(Page screen,string id) {
                if(g.screen!=screen)throw new Exception($"{id} expected {screen}, got {g.screen}");
                brush.Draw(g);Draw(".work/tests/"+id+".png");
                Console.WriteLine($"PASS {screen} / {id} · {c.nVert}");
            }
            void Press(Key key,float t=.4f) {
                g.Advance(new Controls{tap=key,held=key},1f/60);Wait(t);
            }
            void Click(float x,float y,float t=.4f) {
                g.Advance(new Controls{tap=Key.Click,pointer=true,mouse=(x,y)},1f/60);Wait(t);
            }
            Wait(.68f);Capture(Page.Title,"wash1");Wait(2.52f);Capture(Page.Title,"start");
            Press(Key.Book);Capture(Page.Book,"book0");
            Press(Key.Right);Press(Key.Up);Press(Key.Up);Press(Key.Accept);
            Capture(Page.Book,"clue");Press(Key.Back);
            Press(Key.Down);Press(Key.Down);Press(Key.Accept);
            Press(Key.Down);Press(Key.Down);Capture(Page.Settings,"settings");
            Press(Key.Right);if(!g.book.assist)throw new Exception("assist toggle");Press(Key.Left);
            Press(Key.Back);Click(447,495,1.4f);Capture(Page.Walk,"wash2");Wait(1.8f);Capture(Page.Walk,"coast");
            for(int i=0;i<88;i++)g.Advance(new Controls{held=Key.Right},1f/60);
            Wait(.4f);Capture(Page.Walk,"response");Press(Key.Sing,1.14f);Capture(Page.Walk,"ripple");
            Click(1466,56);Capture(Page.Walk,"compose");Press(Key.Jump);Press(Key.Jump);
            Capture(Page.Walk,"zoom");Click(1421,67,.12f);Capture(Page.Walk,"snap");
            Press(Key.Book);Wait(2.6f);Capture(Page.Walk,"clean");Press(Key.Photo);
            g.Blur();Wait(.42f);g.Wake();Capture(Page.Pause,"paused");Press(Key.Back);
            g.Preserve();g=new Game(this);Wait(2.4f);Capture(Page.Title,"resume");
            Press(Key.Accept,2.3f);
            if(g.walk.flags!=1)throw new Exception("Lost progress");
            g.book.unlocked=9;g.book.pages=(1<<18)-1;
            Press(Key.Book);Click(300,366);Capture(Page.Book,"book");
            Press(Key.Sing,1.81f);Capture(Page.Gallery,"gallery");Press(Key.Left,2);Capture(Page.Gallery,"gallery2");
            Press(Key.Jump);if(!g.clean)throw new Exception("hide captions");
            Press(Key.Photo);Click(514,60);Capture(Page.Gallery,"tripod");Press(Key.Sing);
            Click(108,64);
            if(!g.clean||g.lens!=null)throw new Exception("compose in gallery");
            Press(Key.Right,1.4f);Press(Key.Back,1.2f);Capture(Page.Book,"reread");
            Click(1007,550);Capture(Page.Letter,"letter");
            Press(Key.Right);if(g.letter!=7)throw new Exception("Page turn");
            for(int i=0;i<18;i++) {
                Capture(Page.Letter,"post"+g.letter);
                if(i==1){Click(1466,817);Press(Key.Accept,.66f);Press(Key.Back);}
                Click(900,817);
            }
            if(g.letter!=7)throw new Exception("Album loop");
            Press(Key.Back);Click(1007,672,2.4f);Capture(Page.Walk,"revisit");
            if(!g.walk.replay||g.walk.index!=3||g.book.stage!=0)throw new Exception("Replay modified main save");
            Press(Key.Pause);Click(800,643,1.7f);Press(Key.Book);
            Click(300,714);Capture(Page.Book,"endpage");Click(1007,672,6.3f);
            Capture(Page.Table,"table");Press(Key.Photo,10);Press(Key.Back);
            Capture(Page.Table,"tableResume");Press(Key.Jump,2f);Capture(Page.Map,"map");
            Click(386,341,1.6f);Capture(Page.Map,"choose");Wait(6.9f);Capture(Page.Home,"outro");
            Press(Key.Photo);Capture(Page.Home,"souvenir");Press(Key.Back);
            Click(518,752,.4f);Capture(Page.Book,"endjournal");Press(Key.Back,3.4f);
            Click(346,752,2.3f);Click(1337,540,9.2f);Capture(Page.Home,"outro2");
            Click(346,752,2.3f);Click(907,230,9.2f);Capture(Page.Home,"outro1");
            Click(174,752,2.1f);if(g.book.endings!=7)throw new Exception("Lost endings");
            for(int n=0;n<9;n++) {
                var level=new Stage(n);
                var a=new Album {started=true,stage=n,unlocked=9,bells=level.all,x=level.Exit.x,y=level.Exit.y};
                WriteSave(a.Encode());g=new Game(this);Wait(2);
                Press(Key.Accept,2.15f);Press(Key.Sing,2.44f);Capture(Page.Walk,"last"+n);
                if(n==6){
                    Press(Key.Photo,8);Press(Key.Jump);Press(Key.Jump);Press(Key.Sing,.55f);
                    Capture(Page.Walk,"proposal");Press(Key.Back,.01f);
                }
                Wait(7.42f);Capture(Page.Still,"still"+n);Press(Key.Jump,1.93f);
                if(g.book.stage!=n+1)throw new Exception("Lost chapter "+n);
                Capture(n==8?Page.Table:Page.Walk,"intro"+(n+1));
            }
            Wait(7);Press(Key.Back,2.7f);Press(Key.Accept,7.1f);Press(Key.Accept,2.7f);
            Click(447,495,2.4f);
            if(g.book.stage!=0||!g.book.finished||g.book.unlocked!=9)throw new Exception("New journey");
            Console.WriteLine("PASS · finish, restart and keep discoveries");
        }
        int Loop()
        {
            var g=new Game(this);var brush=new Painter(c);
            var clock=Stopwatch.StartNew();double next=clock.Elapsed.TotalSeconds;
            bool paused=false;
            while(!quit&&qr_poll(out Pad pad)!=0) {
                double now=clock.Elapsed.TotalSeconds;
                float dt=(float)(now-next);next=now;
                if((pad.active==0)!=paused) {
                    paused=pad.active==0;
                    if(paused)g.Blur();else g.Wake();
                }
                qr_audio(dt,paused?1:0);
                if(paused){Thread.Sleep(65);continue;}
                g.Advance(pad.Controls,dt);brush.Draw(g);Draw();
            }
            g.Preserve();qr_close();return 0;
        }
    }
}
