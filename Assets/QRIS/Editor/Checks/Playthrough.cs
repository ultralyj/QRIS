using System;
using static System.MathF;
using static Qris.Q;
namespace Qris
{
    // Input-level route tests. These send the same controls a player sends.
    // No teleporting, collectible or event injection, or physics overrides.
    sealed partial class TestRoute : IPort
    {
        string saved;
        public string ReadSave() => saved;
        public string ReadGlyphs() => "";
        public void WriteSave(string save) =>saved=save;
        public void Fullscreen(){}
        public void Quit(){}
        public void Music(string name,float gain,float duration,bool loop){}
        public void Sound(string name,float gain,float pan,float pitch)=>OnSound?.Invoke(name,gain,pan,pitch);
        public void Mix(float music,float fx){}
        public Action<Passage,Controls,int> OnStep {get;set;}
        public Action<string,float,float,float> OnSound {get;set;}
        Passage p;
        Album book;
        Key held;
        int ticks;
        public float Dt=1/120f;
        Game game;
        public Action<Game,Controls> OnFrame {get;set;}
        bool verbose;
        bool reportChapters=true;
        string log;
        void Check(bool truth,string message) { if(!truth) throw new Exception($"{message} · {Info()}"); }
        string Info() => $"t={p.time:0.00} ({p.x:0},{p.y:0}) v=({p.vx:0},{p.vy:0}) on {p.floor?.kind.ToString()??"-"} flags={p.flags} page={p.book.Count} {log}";
        void Step(Key key=0)
        {
            if(p.index==4&&p.storm&&(p.flags&1)!=0)key|=Key.Umbrella;
            var input=new Controls { held=key,tap=key&~held };
            if(game==null)p.Step(input,Dt);
            else {game.Advance(input,Dt);OnFrame?.Invoke(game,input);}
            held=key;ticks++;
            OnStep?.Invoke(p,input,ticks);
            Check(p.respawn<=0,"fall");
            if(verbose&&ticks%36==0)Console.WriteLine(Info());
        }
        void Wait(float n=.55f)
        {
            // Mono and .NET can truncate 1.1 s at 60 Hz to 65 or 66.
            // Snap roundoff at whole frames, keeping other holds truncated.
            int frames=(int)Floor(n/Dt+.0001f);
            for(int j=0;j<frames;j++)Step();
        }
        void Until(Func<bool> test,int max=1350)
        {
            for(int j=0;j<max;j++){if(test())return;Step();}
            Check(false,"timed out");
        }
        Key Steer(float goal)
        {
            float e=goal-p.x;
            float brake=p.floor==null?1240:2880;
            if(Abs(e)<3||Sign(e)==Sign(p.vx)&&Abs(e)<p.vx*p.vx/(2*brake)+2)return 0;
            return e>0?Key.Right:Key.Left;
        }
        void Go(float x,Key extra=Key.None)
        {
            log=$"walk to {x}";
            for(int i=0;i<1500;i++){
                if(Abs(x-p.x)<5&&Abs(p.vx)<25)return;
                Step(Steer(x)|extra);
            }
            Check(false,"walk blocked");
        }
        void Jump(float start,float goal,float y,bool twice=false,float delay=.405f,bool shorten=false)
        {
            log=$"jump {start} => {goal} @ {y}";
            if(Abs(start-p.x)>8) {
                int dir=Sign(start-p.x);
                for(int j=0;j<1100&&dir*(start-p.x)>2;j++)Step(dir>0?Key.Right:Key.Left);
            }
            Check(Abs(start-p.x)<20&&p.floor!=null,"missed run-up");
            if((held&Key.Jump)!=0)Step();
            for(int j=0;j<1200;j++) {
                float t=Dt*j;
                bool down=!twice||t<delay||t>=delay+.042f;
                Step(Steer(goal)|(down&&(!shorten||t<.46f)&&(Abs(p.x-goal)>30||t<.87f)?Key.Jump:0));
                if(j>3&&p.floor!=null){
                    Check(Abs(p.y-y)<69||y>1600,"landed on wrong tier");
                    return;
                }
            }
            Check(false,"flight too long");
        }
        void Double(float start,float goal,float y)=>Jump(start,goal,y,true);
        void E(float at,int bit,Key extra=Key.None)
        {
            Go(at,extra);
            Wait(.25f);Step(Key.Sing|extra);Wait(.72f);
            Check((p.flags&bit)!=0,$"could not trigger {bit}");
        }
        void Finish(bool collectLetters)
        {
            E(p.level.Exit.x,1<<18);
            Wait(4.1f);
            Check(p.complete,"did not finish");
            if(collectLetters)Check(book.HasPage(p.index*2)&&book.HasPage(p.index*2+1),"missing letter");
            else Check(book.pages==0,"unexpected letter");
            var restore=Album.Read(saved);
            Check(restore.pages==book.pages&&restore.stage==p.index,"bad save");
            var reloaded=new Passage(p.index,restore,this,false,true);
            Check(reloaded.floor!=null&&Abs(reloaded.x-restore.x)<8&&reloaded.flags==p.level.all,"bad resume");
        }
        void Swim(float tx,float ty)
        {
            log=$"swim to {tx},{ty}";
            for(int j=0;j<1450;j++) {
                if(p.swimming&&Abs(p.x-tx)<25&&Abs(p.y-ty)<24)return;
                Key k=0;
                float dx=tx-p.x-p.vx*.164f,dy=ty-p.y-p.vy*.163f;
                if(Abs(dx)>9) k|=dx>0?Key.Right:Key.Left;
                if(Abs(dy)>9) k|=dy>0?Key.Down:Key.Up;
                Step(k);
            }
            Check(false,"could not swim there");
        }
        void Climb(float tx)
        {
            for(int j=0;j<1200;j++) {
                Step(Steer(tx)|Key.Up);
                if(p.floor!=null&&p.floor.Contains(tx))return;
            }
            Check(false,"could not surface");
        }
        void RunOne(int n,bool assist,bool collectLetters=true)
        {
            ticks=0;held=0;
            if(game==null) {
                book=new Album { assist=assist };
                p=new Passage(n,book,this,false);p.Save();
            } else {
                p=game.walk;book=game.book;
                Check(p.index==n&&!p.replay&&p.flags==0,"bad chapter entry");
            }
            Wait(1.1f);
            switch(n) {
                case 0:
                    E(777,1);Jump(1950,2300,656);Jump(2460,2800,592);
                    if(collectLetters) {
                        Go(3170);Jump(3180,3310,540);Jump(3290,3110,422);Go(3105);
                        Jump(3110,3350,540);
                    }
                    E(3835,2);
                    Jump(4030,4250,630);Jump(4350,4660,565);Jump(4765,5090,545);
                    if(collectLetters) {
                        Jump(6180,6340,548);Jump(6400,6600,436);Jump(6650,7040,624);
                    } else Jump(6730,7050,624);
                    Jump(7140,7420,562);
                    break;
                case 1:
                    Jump(930,1250,592);Jump(1435,1715,510);Jump(1790,2090,433);
                    if(collectLetters) {
                        Jump(2060,2110,309);Jump(2050,1850,208);
                        Jump(1840,2110,309);Go(2245);Wait(.58f);
                    }
                    Jump(2270,2620,515);Jump(2720,2980,615);
                    E(3400,2);E(3130,1);E(3670,4);
                    Go(5020);Until(()=>p.level.ledges.Find(a=>a.move==MoveKind.Float).Y>484);
                    Jump(5040,5310,1800);Until(()=>p.floor!=null&&p.floor.Y<253);
                    Jump(p.x,5670,287);Go(6080);
                    var ferry=p.level.ledges.Find(a=>a.x==6270);
                    Until(()=>ferry.X<6300&&(collectLetters||ferry.X<ferry.lastX));
                    Jump(6090,ferry.X+153,1800);Until(()=>ferry.X>6490);
                    Jump(ferry.X+186,6990,300);
                    if(collectLetters){Jump(6980,7110,175);Jump(7160,7370,65);}
                    Jump(collectLetters?7370:7300,7660,380);Jump(7720,8050,450);Jump(8180,8570,524);
                    break;
                case 2:
                    E(760,1);
                    if(collectLetters)Jump(2510,2840,670);
                    E(3220,2);Go(5500);E(7500,4);
                    if(collectLetters)Jump(8290,8620,670);
                    Go(10600);
                    break;
                case 3:
                    Jump(1355,1660,594);Jump(1800,2080,511);Jump(2230,2510,445);
                    E(2690,1);Go(2820);
                    var wire=p.level.ledges.Find(a=>a.x==2980);
                    Until(()=>wire.X<3020);Jump(2850,3210,1800);
                    Until(()=>wire.X>(collectLetters?3310:3160));
                    if(collectLetters) {
                        Jump(wire.X+188,3850,263);Jump(3820,3630,153);Jump(3650,4110,393);
                    } else Jump((int)wire.X+188,3850,393);
                    Jump(4330,4690,502);Jump(4820,5180,585);
                    E(5600,2);Jump(5720,5890,458);Jump(5790,5600,327);Jump(5660,5870,215);
                    Jump(5950,6200,144);E(6435,4);
                    if(collectLetters){Jump(6430,6350,20);Jump(6390,6820,150);}
                    else Jump(6660,7000,175);
                    Jump(7120,7480,262);Jump(7680,7980,354);Jump(8090,8450,474);
                    Jump(8680,8990,573);
                    break;
                case 4:
                    E(855,1);
                    if(collectLetters){Jump(2500,2620,514);Jump(2670,2850,399);Jump(2850,3340,626);}
                    else Go(2850);
                    E(4460,2);Go(5060);Until(()=>p.train>=1,1590);Go(8180);
                    if(collectLetters){Jump(8230,8360,456);Jump(8410,8620,350);Jump(8650,8920,591);}
                    E(10230,4,Key.Umbrella);
                    break;
                case 5:
                    E(720,1);Double(1450,1850,435);Double(2020,2430,221);
                    if(collectLetters){Double(2420,2380,12);Double(2380,2190,-152);Jump(2180,2580,221);}
                    Jump(2620,3030,353);Jump(p.x,3650,391);
                    E(3960,2);Double(4290,4640,178);Double(p.x,5220,20);
                    Jump(5500,5890,163);Jump(p.x,6470,370);
                    if(collectLetters){Double(6570,6690,163);Double(6660,6400,-50);}
                    Jump(collectLetters?6400:6680,7240,488);E(7330,4);
                    Double(7530,7920,1800);Jump(p.x,8340,285);
                    Jump(p.x,8940,370);Double(p.x,9760,530);
                    break;
                case 6:
                    Double(1310,1740,510);Double(1860,2300,1800);Double(p.x,2870,380);
                    E(3330,2);E(3600,4);E(3060,1);
                    Double(3890,4030,190);
                    if(collectLetters)Double(3990,3740,-28);
                    Jump(collectLetters?3770:4030,4360,263);
                    Double(4450,4890,1800);Double(p.x,5500,420);
                    Double(5880,6310,220);E(6330,8);
                    if(!collectLetters) {
                        var lantern=p.level.ledges.Find(a=>a.x==6640);
                        Until(()=>lantern.X>6820&&lantern.X>lantern.lastX);
                    }
                    Double(6420,6900,1800);Double(p.x,7480,247);
                    if(collectLetters){Double(7470,7580,11);Double(p.x,7840,-170);}
                    Jump(collectLetters?7820:7610,8160,397);Jump(8220,8980,540);
                    break;
                case 7:
                    E(2450,1);E(1980,2); Jump(2800,3810,240);
                    if(collectLetters){Double(3790,3890,20);Double(3880,3640,-188);}
                    Double(collectLetters?3640:4090,4900,475);E(5940,4);
                    Jump(6160,7720,-16);
                    if(collectLetters)Double(p.x,7840,-213);
                    Jump(collectLetters?p.x:7940,9060,262);Double(9150,10100,576);break;
                case 8:
                    E(990,1);Swim(2420,1180);Step(Key.Sing);Check((p.flags&2)!=0,"star 1");
                    if(collectLetters)Swim(3160,1450);
                    Swim(3790,870);Climb(3920);
                    Swim(5170,928);Step(Key.Sing);Check((p.flags&4)!=0,"star 2");
                    Swim(6870,1280);Step(Key.Sing);Check((p.flags&8)!=0,"star 3");
                    Swim(7870,915);Climb(7980);
                    Jump(8220,9040,233);
                    if(collectLetters)Double(p.x,9050,2);
                    Double(collectLetters?p.x:9140,10070,598);break;
            }
            Finish(collectLetters);
            if(reportChapters)Console.WriteLine($"PASS {n} · {p.time:0.0}s · {book.Count} letters · save / resume");
        }
        public static int Run(string[] args)
        {
            int failures=0;
            for(int n=0;n<9;n++) {
                if(args.Length>1&&args[1]!="all"&&args[1]!=n.ToString())continue;
                try {new TestRoute { verbose=Array.IndexOf(args,"trace")>=0 }.RunOne(n,Array.IndexOf(args,"easy")>=0);}
                catch(Exception ex){Console.WriteLine($"FAIL {n} · {ex.Message}");failures++;}
            }
            return failures;
        }
    }
}
