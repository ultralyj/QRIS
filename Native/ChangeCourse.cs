using System;
using static System.MathF;
using static Qris.Q;
namespace Qris
{
    partial class Player
    {
        // Exercise held keys, taps, a reversal interrupted twice, then a
        // dive and an ascent through the actual first strait in chapter nine.
        // Use the same walk, water, scene, book and controller code as the game.
        void ChangeCourse(bool record)
        {
            var brush=new Painter(c);
            for(int part=0;part<2;part++) {
                bool deep=part==1;
                var book=new Album{started=true,x=deep?970:9350,y=deep?646:670,stage=deep?8:2,
                    bells=deep?1:7,unlocked=9};
                var p=new Passage(book.stage,book,this,true,true);
                float sx=p.x,sy=p.y;
                Key prev=0;
                var frames=deep?669:541;
                for(int j=0;j<frames;j++) {
                    bool Span(int a,int b)=>j>=a&&j<b;
                    Key k=0;
                    if(!deep){
                        if(Span(57,139)||Span(247,252)||Span(301,307)||Span(316,383)||Span(391,401)||Span(411,458))k=Key.Right;
                        if(Span(139,215)||Span(307,316)||Span(383,391)||Span(401,411))k=Key.Left;
                    } else {
                        if(Span(24,349)||Span(419,633))k=Key.Right;
                        if(Span(349,397))k=Key.Left;
                        if(Span(85,174)||Span(275,310))k|=Key.Down;
                        if(Span(385,429)||Span(466,580))k|=Key.Up;
                        if(j==281)k|=Key.Sing;
                    }
                    var input=new Controls{held=k,tap=k&~prev};prev=k;
                    p.Step(input,1/120f);input.tap=0;p.Step(input,1/120f);
                    sx=ExpTo(sx,p.x+p.vx*.28f,11,1/60f);
                    sy=ExpTo(sy,p.y+Clamp(p.vy*.12f,-49,48),9,1/60f);
                    if(!record) {
                        if(j%30==0||!deep&&((j>=137&&j<166)||(j>=245&&j<271)||(j>=382&&j<429))||
                            deep&&((j>=220&&j<276&&j%2==0)||(j>=346&&j<386&&j%2==0)))
                        Console.Error.WriteLine($"{part} {j} {p.x:F0},{p.y:F0} {k} {p.vx:F0},{p.vy:F0} f{p.face} u{p.drape.direction:F2} swim{p.drape.swimStroke:F2} {p.floor?.kind}");
                        else continue;
                    }
                    c.Begin(p.time);
                    var v=p.ToView(sx,sy);
                    float scale=deep?2.51f:2.68f;
                    c.At(800-scale*v.x,(deep?515:593)-scale*v.y,scale);
                    brush.Scene(p);c.Pop();
                    c.water=2;c.wet=0;
                    Ink label=deep?Ink.Paper:Ink.Dark;
                    c.Text("Q R I S",1418,89,29,label.Alpha(.79f),7);
                    c.Text("L L Q    /    0 . 2",1419,137,14,label.Alpha(.81f),2);
                    int pos=0;
                    void Cap(Key key,string sym) {
                        float x=84+52*pos++,y=820;
                        bool down=(k&key)!=0;
                        c.At(x,y,1,0,down?1:.55f);
                        c.Dot(0,0,19,(down?Ink.Dark:Ink.Paper).Alpha(.84f));
                        c.Ring(0,0,19,1.1f,(down?Ink.Paper:Ink.Dark).Alpha(.68f));
                        c.Text(sym,0,0,22,down?Ink.Paper:Ink.Dark);
                        c.Pop();
                    }
                    Cap(Key.Left,"A");Cap(Key.Right,"D");
                    if(deep){Cap(Key.Up,"W");Cap(Key.Down,"S");Cap(Key.Sing,"E");}
                    float alpha=1-Bump(0,19,frames-24,frames-1,j);
                    if(alpha>0)c.Cover(Ink.Paper.Alpha(alpha));
                    Draw(record?"-":".work/tests/change"+part+"_"+j+".png");
                }
                if(deep&&(p.floor==null||p.x<3470))throw new Exception("The swim did not reach the island.");
            }
        }
    }
}
