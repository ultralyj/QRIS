using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        static readonly Ink Paper=0xfff6e8, Indigo=0x23374a, Seal=0xaf3521, Pencil=0x455666;
        static readonly string[] PauseItems={"继续旅程","旅册","设置","重走本章","回到标题"};
        static readonly string[] TitleItems={"启程","旅册","设置","离开"};
        static readonly string[] Preferences={"音乐","音效","跳跃","旅途提示","镜头","切换全屏","返回"};
        static readonly string[] Notes={
            "调整配乐的音量","调整脚步、回声与环境音的音量",
            "轻盈模式让起跳更宽松，在空中自动滑翔，风雨中自动撑伞。",
            "关闭后，保留对白与可回应的金光。",
            "平稳模式关闭推拉镜头，减少近景的移动。",
            "也可以按 F 切换窗口和全屏。","返回上一页"
        };
        static readonly string[] PageCount=Numbers();
        static string[] Numbers() {
            var result=new string[19];
            for(int j=0;j<19;j++)result[j]=j.ToString("00");
            return result;
        }
        // The game and all its menus share one 16:9 paper surface.
        public void Draw(Game g,bool cleanFrame=false)
        {
            d.Begin(g.elapsed);t=g.elapsed;
            var lens=g.lens;
            bool showLens=lens!=null&&!cleanFrame;
            if(lens!=null) {
                cleanFrame=true;
                d.At(lens.Offset.x,lens.Offset.y,lens.zoom);
            }
            switch(g.screen) {
                case Page.Title: Front(g,cleanFrame); break;
                case Page.Walk:
                    Scene(g.walk);if(!cleanFrame)WalkWords(g);
                    if(p.vibe>0&&!g.book.quiet) {
                        var at=p.ToView(p.wx,p.wy);
                        d.source=(at.x/1600,at.y/900);
                        d.ripple=1-p.vibe/2.8f;
                        d.strength=Bell(d.ripple)*(p.lastMark?.kind==Sign.Bell?.26f:p.ending>0?.37f:1);
                    }
                    break;
                case Page.Pause: Break(g); break;
                case Page.Settings: Settings(g); break;
                case Page.Book: AlbumView(g);break;
                case Page.Letter: LetterView(g,cleanFrame);break;
                case Page.Gallery: case Page.Still: case Page.Table: Vignette(g,cleanFrame);break;
                case Page.Map: Map(g);break;
                case Page.Home: After(g,cleanFrame);break;
            }
            if(lens!=null) {
                d.Pop();
                d.source=(d.source.x*lens.zoom+lens.Offset.x/1600,d.source.y*lens.zoom+lens.Offset.y/900);
                if(d.water<1)d.water=d.water*lens.zoom+lens.Offset.y/900;
                if(showLens)Viewfinder(g);
            }
            if(g.toast>0&&(!cleanFrame||showLens)) {
                d.Fade(Smooth(0,.33f,g.toast));Label(g.toastText,800,showLens?158:74,21);d.Pop();
            }
            float white=g.fade;
            if(g.screen==Page.Walk&&g.walk.respawn>0)
                white=Max(white,Bump(0,.4f,.59f,.95f,g.walk.respawn));
            if(white>0) {
                d.dissolve=Sat(white);
                d.travel=g.book.quiet?0:g.Busy||g.walk!=null&&g.walk.respawn>.49f?1:-1;
                if(g.screen==Page.Walk) {
                    var at=g.walk.ToView(g.walk.x,g.walk.y-70);
                    d.centre=(Clamp(at.x/1600,.31f,.69f),Clamp(at.y/900,.31f,.69f));
                }
            }
        }

        // A custom title in four nib strokes. The Q's tail is also the kite thread.
        public void Wordmark(float x,float y,float size,Ink ink)
        {
            d.At(x,y,size);
            d.Brush((-186,-61),(-269,-61),(-267,57),(-188,58),2.2f,16.4f,2.4f,ink,ink,53);
            d.Brush((-186,-61),(-106,-60),(-107,59),(-188,58),2.2f,15.7f,2.4f,ink,ink,53);
            d.Brush((-208,46),(-185,2),(-136,110),(-63,77),0,8.6f,.4f,Seal,Vermilion,46);
            d.Brush((-162,49),(-102,82),(-76,73),(-42,57),.2f,1.35f,0,Vermilion,Amber,36);
            d.Dot(-54,80,1.84f,Amber);
            d.Taper((-62,-59),(-62,56),6.8f,8.5f,ink,ink);
            d.Line(-82,-59.5f,-41,-59.5f,2.2f,ink);
            d.Line(-82,56,-42,56,2.2f,ink);
            d.Brush((-43,-59.5f),(13,-60),(13,1),(-43,2),2.25f,14.5f,2.8f,ink,ink,38);
            d.Line(-63,2,-40,2,2.7f,ink);
            d.Brush((-45,2),(-14,2),(-18,60),(23,56.6f),2.9f,14.6f,1.5f,ink,ink,44);
            d.Taper((91,-59),(91,56),7.3f,8.3f,ink,ink);
            d.Line(73,-59.5f,109,-59.5f,2.2f,ink);d.Line(73,56,109,56,2.2f,ink);
            d.Brush((240,-39),(240,-69),(175,-70),(175,-35),2.2f,1.8f,7.5f,ink,ink,29);
            d.Brush((175,-35),(175,-5),(240,-6),(240,27),7.5f,11.8f,7.9f,ink,ink,37);
            d.Brush((240,27),(240,69),(169,69),(169,35),7.9f,2.9f,2.2f,ink,ink,36);
            d.Taper((240,-38),(240,-56),2.2f,.7f,ink,ink);
            d.Taper((169,36),(169,53),2.2f,.8f,ink,ink);
            d.Pop();
        }
        void PaperDust(float strength,bool dark=false)
        {
            for(int j=0;j<64;j++) {
                int n=j*912+90;
                float a=Fract(Hash(n)+t*Range(n+1,.012f,.065f));
                float x=Wrap(1840*Hash(n+3)+t*Range(n+7,8,32),1740)-60;
                float y=Hash(n+4)*960-113*a+Sin(x*.016f)*11;
                float r=Range(n+5,.8f,3.6f);
                Ink ink=dark?(j%3==0?Butter:Cream):(j%3==0?Amber:Ink.White);
                d.Fade(strength*Bell(a));
                if(dark)d.Glow(x,y,r*7,ink.Alpha(.23f));
                if(j%7==0)d.Gem(x,y,r*.62f,2*r,ink);
                else d.Dot(x,y,r*.73f,ink);
                d.Pop();
            }
        }
        void Front(Game g,bool cleanFrame)
        {
            TitleCoast(g.book.quiet);
            float f=Smooth(.1f,1.7f,g.elapsed);
            d.At(447,275+(1-f)*15,1,0,f);
            Wordmark(0,0,.98f,Indigo);
            d.Text("风从海上来",0,115,24,Indigo,14);
            d.Pop();
            if(cleanFrame)return;
            for(int j=0;j<4;j++) {
                string word=TitleItems[j];
                if(j==0&&g.book.started)word=g.book.stage==9&&g.book.finished?"再启程":
                    g.book.stage==9?"下一站":"继续旅程";
                float show=Smooth(.55f+j*.11f,1.74f+j*.11f,g.elapsed);
                d.Fade(show);
                Choice(g,word,447,495+61*j+(1-show)*8,j,false);
                d.Pop();
            }
            if(g.book.mute)Mute(1533,63,Indigo);
        }
        void Mute(float x,float y,Ink ink)
        {
            d.At(x,y);
            d.Fill(-15,-4,7,8,ink);
            d.Quad((-10,-4),(-3,-11),(-3,11),(-10,4),ink);
            d.Line(4,-5,14,5,1.7f,ink);d.Line(4,5,14,-5,1.7f,ink);d.Pop();
        }
        void Choice(Game g,string word,float x,float y,int n,bool dark=false,float sz=25)
        {
            bool current=g.focus==n;
            float amount=Smooth(0,.24f,g.selectClock);
            Ink ink=dark?(current?Butter:Paper):(current?Seal:Indigo);
            float spacing=word.Length<=2?10:5;
            float w=d.Width(word,sz,spacing)*.5f;
            if(current) {
                float space=26+4*Sin(2*t)+7*(1-amount);
                if(!dark) {
                    d.Glow(x,y,151,45,Ink.White.Alpha(.45f));
                    Kite(x-w-space,y,.56f,-.24f,24);
                }else {
                    d.Gem(x-w-space,y,4,7,Ink.Gold);
                    d.Gem(x+w+space,y,4,7,Ink.Gold);
                }
            }
            d.Text(word,x,y,sz,current?ink:ink.Alpha(.84f),spacing);
        }
        void BackMark(Game g,bool dark=false)
        {
            Ink ink=dark?Paper:Indigo;
            d.At(129,817);
            d.Line(-62,0,-25,0,1.2f,ink);
            d.Line(-62,0,-55,5,1.3f,ink);d.Line(-62,0,-55,-5,1.3f,ink);
            d.Text(g.pad?"B  返回":"Esc  返回",36,0,19,ink,1.8f);
            d.Pop();
        }
        void Break(Game g)
        {
            Scene(g.walk);t=g.elapsed;d.water=2;
            d.Cover(((Ink)0x122334).Alpha(.79f));
            d.Glow(800,460,975,787,Deep.Alpha(.6f));
            int n=g.walk.index;
            d.Text(g.walk.replay?"重访":"歇一会儿",800,146,20,Cream.Alpha(.74f),8);
            d.Text(Story.Names[n],800,221,47,Paper,18);
            d.Text(Story.Places[n],800,288,20,Butter,5);
            for(int j=0;j<5;j++)Choice(g,PauseItems[j],800,395+62*j,j,true);
            d.Text(g.pad?"左摇杆  移动        A  跳跃        X  回应        B  伞        Y  旅册        R3  留影":
                "方向键  移动       空格  跳跃       E  回应       S  撑伞       Tab  旅册       Q  留影       R  回到落脚处",800,791,19,Cream.Alpha(.92f),1.28f);
            d.Text(g.pad?"不知往哪儿走时，按下 X，纸燕会带路。":"不知往哪儿走时，按下 E，纸燕会带路。",800,841,17,Butter.Alpha(.86f),2);
            if(g.book.mute)Mute(1516,63,Paper);
        }
        void Settings(Game g)
        {
            if(g.back==Page.Pause)Scene(g.walk);
            else TitleCoast(g.book.quiet);
            t=g.elapsed;d.water=2;d.colour=1;
            d.Cover(Paper.Alpha(.889f));d.Glow(800,459,1050,1050,Paper.Alpha(.85f));
            d.Text("设置",800,119,40,Indigo,22);
            Album b=g.book;
            for(int j=0;j<7;j++) {
                bool focus=j==g.focus; Ink ink=focus?Seal:Indigo;
                int y=246+j*72;
                if(focus)Kite(471+4*Sin(t*2.6f),y,.58f,-.24f,18);
                d.Text(Preferences[j],518,y,24,ink,5,0);
                if(j<=1) {
                    int count=j==0?b.music:b.fx;
                    d.Line(814,y,1064,y,1,Pencil.Alpha(.55f));
                    for(int k=0;k<=10;k++) {
                        int x=814+k*25;
                        if(k==count) { d.Dot(x,y,8,ink);d.Dot(x,y,4,Paper); }
                        else d.Dot(x,y,k<count?3.8f:2,ink);
                    }
                    d.Text(b.mute?"静音":PageCount[count],1128,y,18,ink,2);
                }else {
                    string value=j==2?(b.assist?"轻盈":"标准"):j==3?(b.guide?"开":"关"):
                        j==4?(b.quiet?"平稳":"流动"):j==5?"F":"";
                    d.Text(value,1068,y,22,ink,4,1);
                }
                if(j<6)d.Line(518,y+36,1081,y+36,.8f,Pencil.Alpha(.22f));
            }
            d.Text(Notes[g.focus],800,755,21,Pencil,1.5f);
            BackMark(g);
            d.Text(g.pad?"左右调整   A 确认":"左右调整    回车确认    M 静音",1499,818,18,Indigo,1.6f,1);
        }
        void Label(string line,float x,float y,float size=22)
        {
            float w=d.Width(line,size,2);
            d.At(x,y);
            float reach=w*.5f+34;
            d.Glow(0,0,w*1.47f+141,80,Deep.Alpha(.75f));
            for(int i=-1;i<=1;i++) {
                d.Glow(i*w*.32f,0,reach,51,Deep.Alpha(.76f));
                d.Wash(i*w*.31f,0,.74f*reach,24,Deep.Alpha(.25f),i+10);
            }
            d.Text(line,0,0,size,Paper,2);d.Pop();
        }
    }
}
