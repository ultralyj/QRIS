using static System.MathF;
using static Qris.Q;
namespace Qris
{
    public sealed partial class Painter
    {
        static readonly string[] Actions={
            "回应","入座","靠近","回应","听风","许愿","点灯","轻唤","坐下","拾起伞","候车","撑伞","簪花","点灯","唤小狗","牵起风筝","回应","看远方","牵手"
        };
        void WalkWords(Game g)
        {
            if(p.respawn>0)return;
            // A tea-house bookmark can open on the last action. Let the
            // sentence finish its original fade without flashing on the cut.
            if(p.ending>0&&(!p.futureThought||p.captionTime<=0||p.ending>=1.95f))return;
            bool dark=s.Dark||s.id==0&&p.x>8190;
            var high=dark?Paper:Indigo;
            var low=dark?Deep:Paper;
            bool shown=p.captionTime>0;
            float opening=Bump(.33f,1.41f,3.3f,4.45f,p.time)*Smooth(720,480,p.x)*(shown?0:1);
            if(opening>0) {
                d.Fade(opening);
                d.Glow(800,116,638,206,low.Alpha(.81f));
                d.Text(Story.Numbers[s.id],800,65,20,s.Dark?Butter:Seal,2);
                d.Taper((702,65),(767,65),0,1.4f,high.Alpha(.4f),high.Alpha(.67f));
                d.Taper((833,65),(898,65),1.4f,0,high.Alpha(.67f),high.Alpha(.4f));
                d.Text(Story.Names[s.id],800,122,39,high,14);
                d.Text(Story.Places[s.id],800,178,20,high,5);
                d.Pop();
            }
            if(shown) {
                d.Fade(Bump(0,.7f,p.captionLength-.41f,p.captionLength,p.captionTime)*Smooth(1.95f,1.51f,p.ending));
                float w=d.Width(p.caption,25,2.2f);
                d.Glow(800,104,w*1.72f+281,157,low.Alpha(.96f));
                d.Glow(800,104,w*1.47f+171,97,low.Alpha(.73f));
                d.Text(p.caption,800,104,25,high,2.2f);
                d.Pop();
            }
            if(p.ending>0)return;
            if(p.picked>0) {
                float a=Bump(0,.62f,4.01f,4.6f,p.picked);
                d.At(97-(1-a)*23,72,1,0,a);
                d.Glow(80,0,526,180,low.Alpha(.96f));
                Envelope(0,0,1.13f,true);
                d.Text(Story.Letters[p.recently].title,39,0,23,high,3,0);
                if(g.book.guide)d.Text(g.pad?"Y  展开信件":"Tab  展开信件",39,38,18,high,2,0);
                d.Pop();
            }
            if(g.book.mute)Mute(1392,57,high);
            if(g.CanFrame) {
                d.Glow(1466,56,51,low.Alpha(.6f));
                Camera(1466,56,.84f,high.Alpha(.65f));
            }
            d.Glow(1541,56,49,low.Alpha(.45f));
            d.Fill(1535,47,3,18,high.Alpha(.61f));d.Fill(1544,47,3,18,high.Alpha(.61f));
            if(!g.book.guide)return;
            Mark m=p.near;
            if(m!=null&&(!m.end||p.floor!=null)&&(m.order==0||m==s.NextNote(p.flags))) {
                bool open=m.kind==Sign.Together;
                string button=open?(g.pad?"B":"S"):g.pad?"X":"E";
                string verb=Actions[(int)m.kind];
                V anchor=p.ToView(m.x,m.y);
                if(s.id==0&&m.kind==Sign.Chime)verb=m.bit==1?"取票":"看票根";
                if(s.id==7&&m.kind==Sign.Dog&&m.bit==4) {
                    verb="唤小狗追风";
                    anchor=p.ToView(PupStart,m.y+82);
                }
                if(m.end)verb=s.id switch {
                    2=>"合影",4=>"握紧他的手",6=>"想一想",7=>"一起跑",8=>"碰一碰",_=>verb
                };
                ActionHint(button,verb,anchor,m.charge,m);
                return;
            }
            string help=Direction(g);
            if(help!=null) {
                float y=d.water<1?Min(808,d.water*900-51):818;
                d.Fade(Smooth(.35f,1.04f,p.time));
                Label(help,800,y,20);
                d.Pop();
            }
        }
        void Camera(float x,float y,float size,Ink ink)
        {
            d.At(x,y,size);
            d.Line(-16,-10,-7,-10,2,ink);
            d.Line(-7,-10,-4,-14,2,ink);d.Line(-4,-14,5,-14,2,ink);
            d.Line(5,-14,8,-10,2,ink);d.Line(8,-10,16,-10,2,ink);
            d.Line(-16,-11,-16,11,2,ink);d.Line(16,-11,16,11,2,ink);
            d.Line(-16,10,16,10,2,ink);
            d.Ring(0,0,6,1.95f,ink,24);d.Dot(11,-5,1.35f,ink);
            d.Pop();
        }
        void Viewfinder(Game g)
        {
            var frame=g.lens;
            if(!frame.hidden) {
                // The instructions stay in the sky, clear of the water shader.
                d.Gradient(0,0,1600,57,Deep.Alpha(.82f),Deep.Alpha(.71f));
                d.Gradient(0,57,1600,88,Deep.Alpha(.71f),Deep.Alpha(0));
                d.Line(43,62,74,62,1.6f,Paper);
                d.Line(43,62,52,55,1.6f,Paper);d.Line(43,62,52,69,1.6f,Paper);
                d.Text(g.pad?"B  返回":"Q  返回",136,62,19,Paper,2);
                d.Text(g.pad?"A  变焦":"空格  变焦",463,62,19,Paper,2);
                d.Text(frame.Factor,570,62,19,Butter,2);
                d.Line(605,59,615,69,1.6f,Butter);d.Line(605,69,615,59,1.6f,Butter);
                d.Text(g.pad?"左摇杆  构图":"方向键或拖动  构图",800,62,19,Paper,2);
                d.Text(g.pad?"Y  隐藏提示":"Tab  隐藏提示",1107,62,19,Paper,2);
                Camera(1315,62,1,Butter);
                d.Text(g.pad?"X  保存到图片":"E  保存到图片",1443,62,21,Butter,3);
                for(int i=-1;i<2;i+=2)for(int j=-1;j<2;j+=2) {
                    float x=800+i*50,y=450+j*34;
                    d.Line(x,y,x-i*16,y,3,Deep.Alpha(.22f));
                    d.Line(x,y,x,y-j*12,3,Deep.Alpha(.22f));
                    d.Line(x,y,x-i*16,y,1.45f,Paper.Alpha(.87f));
                    d.Line(x,y,x,y-j*12,1.45f,Paper.Alpha(.87f));
                }
            }
            if(frame.flash>0&&!g.book.quiet)d.Cover(Paper.Alpha(.57f*Sq(frame.flash/.4f)));
        }
        string Direction(Game g)
        {
            float x=p.x;
            if(s.id==0) {
                if(x<635&&p.flags==0)return g.pad?"推动左摇杆    行走":"A  D   或   ←  →    行走";
                if(x>905&&x<1990&&(p.flags&1)!=0)return g.pad?"按住 A    向前跃起":"按住空格    向前跃起";
                if(x>8190&&x<8730)return "那个人旁边，正好有个空位。";
                if(x>2600&&x<3380&&!p.book.HasPage(0)&&p.y>566)return "抬头，石阶上有一封信。";
            }
            if((s.id==1||s.id==6)&&x>2720&&x<4100&&(p.flags&7)!=7) {
                var note=s.NextNote(p.flags);
                if(note!=null) return note.x<x?"回头，去亮起的那一盏":"循着金光，依次回应三个音";
            }
            if(p.wall.HasValue) {
                if(s.id==8&&x>2100&&p.silence>2)return g.pad?"按 X    跟着纸燕去找星光":"按 E    跟着纸燕去找星光";
                return p.wall.Value.hint;
            }
            if(s.id==1&&x>4800&&x<5450&&p.y>421&&p.floor?.move!=MoveKind.Float)return "等石阶落下。";
            if(s.id==2) {
                if(p.canGlide&&p.y>480&&
                    ((x>2060&&x<2970&&!p.book.HasPage(4))||(x>7930&&x<8760&&!p.book.HasPage(5))))
                    return g.pad?"想接住信，就在风里按住 A":"想接住信，就在风里按住空格";
            }
            if(s.id==3&&x>5360&&x<6660&&(p.flags&2)!=0&&p.y>309&&!p.flapped)return "跟着小鸟，沿着叶片向上。";
            if(s.id==4) {
                if((p.flags&1)!=0&&x>1055&&(p.storm||x<1656)&&!p.open)return g.pad?"按住 B    撑伞迎风走":"按住 S 或 Shift    撑伞迎风走";
                if((p.flags&2)!=0&&x>4480&&x<4980&&p.train==0&&!p.inTransit)return "走进车厢。";
                if(p.riding&&!p.inTransit&&p.train==1)return "到站了。";
            }
            if(s.id==5&&p.canFlap&&x>860&&x<2120&&p.y>370)return g.pad?"在空中再按一次 A    踏花":"在空中再按一次空格    踏花";
            if(s.id==7&&p.flags==1&&x>2000)return "往左走，拾起那只红燕子。";
            if(s.id==7&&p.flags==7&&x>5800&&x<6350&&p.y>430)
                return g.pad?"跟着蒲公英，按住 A 跃起":"跟着蒲公英，按住空格跃起";
            if(s.id==8) {
                if(x>1138&&x<2420&&(p.flags&2)==0)
                    return g.pad?"推动左摇杆    潜向海里的星":"按住 ↓ 潜入海中    四向游动";
                if(p.swimming&&x>3090&&x<3810&&(p.flags&2)!=0)
                    return g.pad?"向上推动摇杆    跃出海面":"按住 ↑    跃出海面";
            }
            if(p.silence>6.6f&&p.floor!=null&&p.floor.Right-x<150&&!p.riding)
                return p.canFlap?(g.pad?"在空中再按一次 A":"在空中再按一次空格"):
                    p.canGlide?(g.pad?"按住 A    滑翔":"按住空格    滑翔"):(g.pad?"按住 A    向前跃起":"按住空格    向前跃起");
            if(p.silence>5.8f&&!p.inTransit&&p.flight<=0&&p.near==null)
                return g.pad?"按 X    唤纸燕带路":"按 E    唤纸燕带路";
            return null;
        }
        void ActionHint(string button,string verb,V pos,float alpha,Mark mark)
        {
            if(mark.kind==Sign.Theatre) {
                var seat=p.ToView(8852,485);
                d.At(seat.x,seat.y,1,0,alpha);
                d.Glow(0,0,158,64,Deep.Alpha(.89f));
                d.Dot(-35,0,18.4f,Paper);d.Text(button,-35,0,20,Deep);
                d.Text(verb,19,0,21,Paper,2);d.Pop();return;
            }
            float y=Clamp(pos.y-(mark.order>0?280:mark.end?251:mark.kind==Sign.Star&&p.swimming?147:229)*p.zoom,93,690);
            float w=d.Width(verb,21,2);
            d.At(pos.x,y+(1-alpha)*6,1,0,alpha);
            d.Glow(0,0,303,87,Paper);
            d.Glow(0,0,189,62,Paper.Alpha(.92f));
            float cx=-w*.5f-6;
            d.Dot(cx,0,18.4f,Indigo);
            d.Ring(cx,0,20.8f,1.1f,Indigo);
            d.Text(button,cx,0,20,Cream);
            d.Text(verb,23,0,21,Indigo,2);
            d.Pop();
        }
    }
}
