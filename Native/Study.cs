using System;
namespace Qris
{
    partial class Player
    {
        void Study(string[] args)
        {
            var painter=new Painter(c);
            foreach(string s in args[1..]) {
                var a=s.Split('.');
                int level=int.Parse(a[0]); var book=new Album();var p=new Passage(level,book,this,false);
                float x=a.Length>1?int.Parse(a[1]):250;
                p.time=a.Length>4?int.Parse(a[4]):6;
                p.x=x;p.flags=a.Length>3?int.Parse(a[3]):0;
                p.y=a.Length>2?int.Parse(a[2]):p.level.startY;
                p.camX=MathF.Max(560,x+130);p.camY=p.y-202;p.zoom=x<=325?1.13f:1;
                p.colour=level==0?.81f:1;p.run=x==250?0:.92f;p.stride=1.12f;
                foreach(var m in p.level.marks)m.lit=m.On(p.flags)?1:0;
                foreach(var g in p.level.ledges)g.Update(p.time,0,p.flags,0,true);
                p.floor=p.level.Floor(x,p.y);p.FindMark();
                if(level==4){p.umbrella=1;p.run=.6f;}
                if(level==8&&p.y>780){p.swimming=true;p.wet=1;}
                if(args[0]=="--places") {
                    var album=new Album{started=true,stage=level,unlocked=9,bells=p.flags,x=x,y=p.y};
                    p=new Passage(level,album,this,true,true);
                    p.time=a.Length>4?int.Parse(a[4]):6;
                    if(a.Length>5) {
                        for(int k=0;k<int.Parse(a[5]);k++)
                            p.Step(new Controls{tap=k==0?Key.Sing:0},1/60f);
                    }
                }
                p.drape.Settle(p);c.Begin(p.time);painter.Scene(p);
                Draw(".work/tests/scene"+s+".png");
                Console.WriteLine($"Scene {s} {c.nVert} verts");
            }
        }
    }
}
