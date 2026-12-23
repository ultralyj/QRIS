using System;
using static System.MathF;
using static Qris.Q;

namespace Qris
{
    partial class Player
    {
        // Exercise only the ordinary game controls from the first blade of
        // grass to the ending. The offscreen player's album stays in memory.
        void YangJourney(bool guide)
        {
            if(!off)throw new InvalidOperationException("Offscreen test only");
            var brush=new Painter(c);
            var ui=guide?new Game(this):null;
            var a=new Passage(7,ui?.book??new Album(),this,true);
            int steps=0;
            void Check(bool okay,string message)
            {
                if(!okay)throw new InvalidOperationException($"{message} @ ({a.x:0},{a.y:0}), flags {a.flags}, step {steps}");
            }
            void Plate(string name)
            {
                Console.WriteLine($"{name}: ({a.x:0},{a.y:0}), step {steps}");
                c.Begin(a.time);brush.Scene(a);
                if(guide)brush.YangHints(ui);
                Draw(YangDir+(guide?"guide-":"live-")+name+".png");
            }
            void Input(Key held=Key.None,Key tap=Key.None)
            {
                steps++;
                a.Step(new Controls{held=held,tap=tap},1f/60);
                Check(a.respawn<=0&&steps<4050,"Path interrupted");
                c.Begin(a.time);brush.YangTrailBoard(a);c.Finish();
                for(int n=0;n<c.nVert;n++) {
                    V pt=c.vertices[n].p;
                    Check(float.IsFinite(pt.x+pt.y),"Invalid vertex");
                }
            }
            void Hold(int frames,Key held=Key.None)
            {
                for(int j=0;j<frames;j++)Input(held);
            }
            void To(float target,Key held=Key.Right)
            {
                bool left=(held&Key.Left)!=0;
                int guard=0;
                while(left?a.x>target:a.x<target) {
                    Check(++guard<600,"Could not reach "+target);
                    Input(held);
                }
            }
            void Respond(int mask)
            {
                Hold(24);
                Input(Key.Sing,Key.Sing);
                Check((a.flags&mask)==mask,"Missed call");
            }
            To(2395);
            Plate("before");
            Respond(1);
            Hold(18);Plate("reach");Hold(59);
            To(2000,Key.Left);Respond(3);
            Hold(29);Plate("launch");Hold(66);
            Hold(7,Key.Right);Hold(3,Key.Left);Hold(6,Key.Right);
            Hold(22);
            To(2822);Plate("run");
            const Key lift=Key.Jump|Key.Right;
            Input(lift,Key.Jump);To(3240,lift);Plate("gust");
            To(4110,lift);Plate("ridge");
            To(4650,lift);Plate("return");
            To(5905);Plate("wait");Respond(7);
            Hold(30);Plate("chase");Hold(29);Plate("pounce");
            Hold(23,Key.Right);Plate("seeds");
            To(6230);Input(lift,Key.Jump);
            To(7025,lift);Plate("fly");
            To(7840,lift);Plate("high");
            if(a.floor!=null)Input(lift,Key.Jump);
            To(9050,lift);Plate("far");
            if(a.floor!=null)Input(lift,Key.Jump);
            To(10050,lift);Plate("home");
            To(10408);
            Respond(a.level.Exit.bit);
            Hold(90);Plate("pass");
            Hold(130);Plate("together");
            while(!a.complete)Input();
            Console.WriteLine($"Chapter 8 completed from controls in {steps} frames with {a.missed} misses.");
        }
    }

    public sealed partial class Painter
    {
        internal void YangHints(Game ui)=>WalkWords(ui);

        internal void YangTrailBoard(Passage a)
        {
            p=a;s=a.level;t=a.time;
            left=a.cameraLeft;right=left+1600/a.zoom;
            foreach(var mark in s.marks)if(Seen(mark.x,412))Marker(mark);
            Companions();
            if(a.flags>=3)PaperFlight();
            Lead(a);
        }
    }
}
