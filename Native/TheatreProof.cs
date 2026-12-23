using System;
using System.IO;

namespace Qris
{
    partial class Player
    {
        // Offscreen route from the street through the normal E action and page turn.
        partial void TheatreProof(string[] args)
        {
            const string dir=".work/theatre/";
            if(!off)throw new InvalidOperationException("Theatre proof requires an offscreen host.");
            Directory.CreateDirectory(dir);
            bool film=Array.IndexOf(args,"film")>0,quiet=Array.IndexOf(args,"quiet")>0;
            bool reverse=Array.IndexOf(args,"reverse")>0;
            const float dt=1f/60;
            var brush=new Painter(c);
            if(Array.IndexOf(args,"quay")>0) {
                foreach(int x in new[]{250,720,3120,3650,3880,5250,5640,6125,6520}) {
                    float y=x<5000?670:x<=5280?545:x<6000?545+(x-5280)*125f/720:670;
                    var sample=new Album {started=true,x=x,y=y,bells=x<900?0:x<=3880?1:3,quiet=quiet};
                    var route=new Passage(0,sample,this,false,true);
                    for(int i=0;i<144;i++)route.Step(default,dt);
                    if(MathF.Abs(route.x-x)>1)throw new InvalidOperationException($"Bad quay sample at {x}.");
                    c.Begin(route.time);
                    brush.Scene(route);
                    Draw(dir+"quay"+x+".png");
                }
                Console.Error.WriteLine("PASS  lighthouse / quayside / station");
                return;
            }
            var visit=new Album {started=true,stage=0,x=7480,y=562,bells=3,pages=3,quiet=quiet};
            WriteSave(visit.Encode());
            var game=new Game(this);
            int frame=0;
            void Advance(Key held=0, Key tap=0)
            {
                game.Advance(new Controls{held=held,tap=tap},dt);
            }
            void Take(string name)
            {
                var p=game.walk;
                if(!film&&name==null)return;
                brush.Draw(game);
                if(game.screen==Page.Walk&&p.x>=8370&&c.water<1)
                    throw new InvalidOperationException("Water leaked into the auditorium.");
                if(film)Draw("-");
                else {
                    var note=(quiet?"quiet-":"")+(reverse?"reverse-":"")+name;
                    Draw(dir+note+".png");
                    Console.Error.WriteLine($"{note}  x={p.x:0} y={p.y:0}  end={p.ending:0.00}  {c.nBatch} batches");
                }
            }
            for(int i=0;i<130;i++)Advance();
            Advance(Key.Accept,Key.Accept);
            for(int i=0;i<130;i++)Advance();
            var walk=game.walk;
            if(game.screen!=Page.Walk||walk==null||walk.x<7470)
                throw new InvalidOperationException("Could not resume on the approach to the theatre.");
            int[] places={7500,7770,7960,8100,8175,8210,8250,8310,8390,8590,8730};
            int next=0;
            while(walk.x<(reverse?8945:8740)&&frame++<350) {
                Advance(Key.Right);
                Take(next<places.Length&&walk.x>=places[next]?"walk"+places[next++]:null);
            }
            if(reverse)for(int i=0;i<10;i++){Advance(Key.Left);Take(null);}
            for(int i=0;i<54;i++){Advance();Take(i==53?"empty":null);}
            if(walk.near?.kind!=Sign.Theatre||walk.floor==null)
                throw new InvalidOperationException("Unreachable empty seat.");
            int[] times={0,12,22,28,35,41,55,71,94,118,140,164,192,211,233,251,259,290,375,495};
            next=0;
            for(int i=0;i<=times[times.Length-1];i++) {
                if(i==0)Advance(Key.Sing,Key.Sing);else Advance();
                Take(next<times.Length&&i==times[next]?"seat"+times[next++]:null);
            }
            if(!walk.complete||game.screen!=Page.Still||game.chapter!=0)
                throw new InvalidOperationException("Theatre page was not reached.");
            Console.Error.WriteLine("PASS  street / audience aisle / seat / theatre painting");
        }
    }
}
