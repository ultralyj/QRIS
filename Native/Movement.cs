using System;
using static System.MathF;
using static Qris.Q;
namespace Qris
{
    partial class Player
    {
        // A long take using gamepad-equivalent inputs on level ground. This
        // isolates the rig at 3x magnification without advancing the user's save.
        void Movement(bool record)
        {
            var art=new Painter(c);
            var p=new Passage(3,new Album{pages=(1<<18)-1},this,true);
            p.level.ledges.Clear();
            p.level.gates.Clear();
            var floor=new Ledge{x=-600,w=8800,y=670,kind=Land.Lawn};
            floor.Update(0,0,0,0,true);
            p.level.ledges.Add(floor);
            p.floor=floor;
            float x=p.x, y=p.y;
            for(int j=0;j<20*60;j++) {
                float time=j/60f;
                bool run=j>=627&&j<794||j>=843&&j<865||j>=985&&j<1061;
                bool back=j>=823&&j<843||j>=866&&j<943;
                bool up=(j>=704&&j<733)||(j>=878&&j<958);
                var controls=new Controls{ held=(run?Key.Right:back?Key.Left:0)|(up?Key.Jump:0),tap=j==704||j==878?Key.Jump:0 };
                p.Step(controls,1/120f);controls.tap=0;p.Step(controls,1/120f);
                x=ExpTo(x,p.x+p.vx*.2f,9,1/60f);
                y=Clamp(ExpTo(y,p.y,7,1/60f),p.y-43,p.y+82);
                if(!record&&j%60!=0&&j!=267&&!(j>=201&&j<=330&&j%4==0)&&!(j>640&&j<770&&j%5==0)&&!(j>790&&j<=1090&&j%12==0))continue;
                c.Begin(time);
                c.Picture(Art.Estuary,40-x*.33f,-54+((670-y)*.11f),2430,1000);
                c.At(776-x*3,682-y*3,3);
                c.Gradient(-452,670,2810,110,((Ink)0x335871).Alpha(.2f),((Ink)0x567383).Alpha(0));
                c.wet=.38f;
                for(int n=-22;n<99;n++){
                    float px=19*n, z=px+n%17;
                    if(Abs(x-px)>380)continue;
                    c.Wash(px,673,37,2+5*Hash(2721+n),((Ink)0x36607c).Alpha(.21f),n*8);
                    c.Line(z,670,z+25,670,.44f,((Ink)0x437175).Alpha(.62f));
                    float k=Hash(n*19);
                    float rise=Range(n*43,1,13);
                    c.Brush((px-8,671),(px+3,669),(px+8,670-rise),(px+12+k*4,669-rise),.3f,1.6f,.02f,
                        ((Ink)0x377378).Alpha(k*.55f),((Ink)0x2d855a).Alpha(k*.28f),7);
                }
                art.Lead(p);
                c.Pop();
                c.wet=0;
                c.Text("Q R I S",1418,103,29,((Ink)0x344557).Alpha(.84f),7);
                c.Text("L L Q    /    0 . 2",1419,155,14,((Ink)0x344557).Alpha(.8f),2);
                Draw(record?"-":".work/tests/key"+j+".png");
            }
        }
    }
}
