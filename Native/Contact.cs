using System;
namespace Qris
{
    partial class Player
    {
        void Poses()
        {
            var art=new Painter(c);
            c.Begin(2);
            c.Picture(Art.Estuary,0,0,2400,900);
            for(int j=0;j<8;j++) {
                var p=new Passage(j>=5?5:0,new Album(),this,false);
                p.time=j+.7f;p.stride=j*.82f;
                p.run=j==0?0:1;p.flags=7;
                if(j>=4){p.air=1;p.floor=null;p.glide=j==5?1:0;p.fall=j==4?-.9f:.4f;}
                if(j==6){p.wet=1;p.vy=218;}
                if(j==7){p.umbrella=1;p.air=0;p.run=0;}
                p.x=0;p.y=0;p.drape.Settle(p);
                c.At(211+j%4*382,j<4?322:757,j==7?2.41f:2.54f);
                art.Lead(p);
                c.Pop();
            }
            Draw(".work/tests/poses.png");
        }
    }
}
