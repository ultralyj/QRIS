using static System.MathF;
using static Qris.Q;
namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int TicketSheet=Art.Id("InkInvitations");

        void Ticket(float x,float y,float w,float r,bool blue,float opacity=1)
        {
            if(opacity<.005f)return;
            d.At(x,y,w/1536,r,opacity);
            float top=blue?.507f:.021f;
            d.Image(TicketSheet,-768,-256,1536,492,0,top,1,top+.48f,Ink.White);
            d.Pop();
        }
        // At the first bell the player chooses to go to a show. Its stub
        // unrolls into the path. Across town a second ticket answers her.
        void Invitation(Mark m)
        {
            bool blue=m.bit==2;
            float light=m.lit;
            if(light>.9997f)return;
            float awake=m.charge;
            float clock=p.book.quiet?0:t;
            float disappear=Smooth(1,.974f,light);
            float floatY=Sin(clock*2.17f+1)*(4+awake*2);
            float height=blue?142:159;
            float ribbon=Smooth(.11f,.997f,light);
            float dx=149*ribbon,dy=-height+floatY-83*Bell(ribbon)+ribbon*36;
            float angle=.073f*Sin(clock*1.9f+.54f)-.13f+.32f*ribbon;
            float size=98+23*awake+72*Bell(light);
            d.Fade(disappear);
            d.Glow(0,-3,93,11,shine.Alpha(.78f));
            d.Ring(0,-2,47+12*awake,4.25f,1.38f,Porcelain);
            d.Glow(dx,dy,131,108,Cream.Alpha(.87f));
            d.Glow(dx,dy,71,86,(blue?((Ink)0x8bc4ef):shine).Alpha(.52f));
            Ticket(dx,dy,size,angle,blue);
            for(int j=0;j<7;j++) {
                float v=Fract(t*.3f+j/7f);
                float u=Turn*v;
                Star(dx+size*.65f*Cos(u),dy+32*Sin(u),3+6*Bell(v),Cream.Alpha(Bell(v)));
            }
            d.Pop();
        }
        void TwoSeats()
        {
            if((p.flags&3)!=3||p.x>8195||p.x<5480)return;
            float u=Smooth(5740,8120,p.x);
            float opacity=Bump(5480,5960,7990,8195,p.x);
            float time=p.book.quiet?0:t;
            for(int k=0;k<2;k++) {
                int sign=k==0?-1:1;
                float x=Lerp(p.x+444,8230,Smooth(.64f,1,u))+sign*Lerp(312,40,u);
                float y=320+53*Sin(6*u+sign*.45f)+Sin(time*2.46f+k)*11+141*Smooth(.75f,1,u);
                float w=Lerp(57,74,u),a=.6f*opacity;
                if(!Seen(x,130))continue;
                d.Glow(x,y,w*1.27f,Cream.Alpha(.76f*opacity));
                Ticket(x,y,w,.18f*Sin(time*1.74f+k)+sign*.12f,k==1,opacity);
                V last=(x-31,y);
                for(int j=1;j<=19;j++) {
                    float f=j/19f;
                    V pt=(x-31-166*f,y+20*f+22*f*Sin(time*3-6*f+k));
                    d.Line(last.x,last.y,pt.x,pt.y,.4f+1.5f*(1-f),
                        (k==0?Amber:mid).Alpha(a*(1-f)));
                    last=pt;
                }
            }
        }
    }
}
