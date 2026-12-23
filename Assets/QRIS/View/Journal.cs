using static System.MathF;
using static Qris.Q;
namespace Qris
{
    public sealed partial class Painter
    {
        void Envelope(float x,float y,float size,bool opened)
        {
            d.At(x,y,size);
            Ink stroke=opened?Pencil:((Ink)0x9a9990);
            if(opened)d.Fill(-15,-9,30,18,Paper);
            d.Line(-15,-9,15,-9,1.15f,stroke);d.Line(-15,9,15,9,1.15f,stroke);
            d.Line(-15,-9,-15,9,1.15f,stroke);d.Line(15,-9,15,9,1.15f,stroke);
            d.Line(-15,-9,0,1,1.1f,stroke);d.Line(15,-9,0,1,1.1f,stroke);
            if(opened)d.Dot(0,1,3.2f,Seal);
            d.Pop();
        }
        void AlbumView(Game g)
        {
            int n=g.chapter;
            bool seen=n<=g.book.unlocked;
            d.Cover(Paper);
            d.Picture(Art.Map,-160,-40,2100,1181,.256f);
            d.Gradient(0,0,1600,900,Paper.Alpha(.56f),Cream.Alpha(.17f));
            d.Fade(Smooth(0,.28f,g.since));
            d.Line(545,89,545,778,1,Pencil.Alpha(.32f));
            d.Text("旅册",136,106,40,Indigo,15,0);
            d.Text("LLQ",444,111,18,Pencil,5,1);
            d.Line(135,151,450,151,1,Pencil.Alpha(.47f));
            for(int j=0;j<10;j++) {
                bool unlocked=j<=g.book.unlocked;
                bool selected=n==j;
                Ink ink=selected?Seal:unlocked?Indigo:Pencil.Alpha(.56f);
                int y=192+j*58;
                if(selected) {
                    if(g.focus<10)Kite(103+Sin(t*1.91f)*3,y,.6f,-.2f,21);
                    else d.Gem(104,y,4,7,Seal);
                }
                d.Text(j<9?PageCount[j+1]:"终",153,y,19,ink,2);
                d.Text(unlocked?Story.Names[j]:"···",213,y,24,ink,5,0);
                if(!unlocked)continue;
                if(j<9) {
                    for(int k=0;k<2;k++) {
                        bool has=g.book.HasPage(2*j+k);
                        float x=418+23*k;
                        if(has)d.Gem(x,y,4.5f,7,Seal);
                        else d.Ring(x,y,3.4f,1.1f,Pencil.Alpha(.57f),18);
                    }
                } else if(g.book.finished)Star(430,y,8,Seal);
            }
            d.At(1007,279);
            d.Fill(-342,-191,685,381,((Ink)0xb3a788).Alpha(.26f));
            d.Fill(-344,-193,685,380,Paper);
            int thumbnail=g.CanSeeArt?Stops[n]:seen?Art.Estuary+n:Art.Map;
            d.Picture(thumbnail,-335,-185,666,364,seen?1:.4f);
            if(g.CanSeeArt) {
                Ink color=g.focus==14?Butter:Paper;
                d.Gradient(-335,74,666,105,Deep.Alpha(0),Deep.Alpha(.76f));
                d.Triangle((-61,136),(-61,150),(-49,143),color);
                d.Text(g.pad?"X  回看":"E  回看",12,143,18,color,2);
            }
            if(seen) {
                d.Text(Story.Places[n],0,218,21,Indigo,4);
                d.Text(Story.Dates[n],0,-225,19,Pencil,4);
                if(n==9) {
                    d.Text("再打开那张地图。",0,290,22,Indigo,3);
                }else {
                    for(int k=0;k<2;k++) {
                        int y=271+k*61;
                        int id=n*2+k;
                        bool active=g.focus==10+k,read=g.book.HasPage(id);
                        Ink ink=active?Seal:read?Indigo:Pencil;
                        if(active)Kite(-239,y,.55f,-.25f,19);
                        Envelope(-190,y,1,read);
                        d.Text(read?Story.Letters[id].title:active?"看看线索":"还没拾到的信",-144,y,22,ink,2,0);
                        d.Text(PageCount[id+1],202,y,18,Pencil,1,1);
                    }
                }
            }else {
                Kite(0,-21,1.2f,-.32f,98);
                d.Text("还没有走到这里",0,67,22,Pencil,5);
            }
            d.Pop();
            if(seen)Choice(g,n==9?"再选下一站":"重访本章",1007,672,12,false,23);
            Choice(g,"返回",1007,733,13,false,21);
            BackMark(g);
            d.Text("拾到的信",324,817,18,Pencil,3);
            d.Text(PageCount[g.book.Count],420,817,22,Seal,1);
            d.Text("/ 18",468,817,19,Pencil,1);
            if(g.clue>=0) {
                d.Taper((764,783),(1007,783),0,1,Seal.Alpha(.14f),Seal.Alpha(.55f));
                d.Taper((1007,783),(1250,783),1,0,Seal.Alpha(.55f),Seal.Alpha(.14f));
                d.Text(Story.Clues[g.clue],1007,817,21,Indigo,1.4f);
            }
            else if(g.focus==12&&n!=9)d.Text("重访时保留原来的旅程进度",1007,817,18,Pencil,2);
            else d.Text(g.pad?"方向键选择     A 确认":"方向键选择    回车确认",1007,817,18,Pencil,2);
            d.Pop();
        }
        void LetterView(Game g,bool clean)
        {
            int n=g.letter;
            Entry e=Story.Letters[n];
            d.vignette=.048f;
            d.Cover(Paper);d.Picture(n/2+Art.Estuary,-62,-45,1750,972,.068f);
            d.Glow(1124,438,1126,985,Paper);
            float a=clean?1:Smooth(0,.32f,g.since);
            d.At(0,g.book.quiet?0:13*(1-a),1,0,a);
            d.Inset(n,801,76,701);
            if(!g.book.quiet)OnPaper(n);
            d.At(144,194);
            Envelope(13,0,1.03f,true);
            d.Text(PageCount[n+1],58,0,19,Seal,2,0);
            d.Taper((116,0),(185,0),1.2f,.45f,Seal,Seal.Alpha(.58f));
            d.Text(Story.Addresses[n],213,0,19,Pencil,4,0);
            d.Text(e.title,-2,100,42,Indigo,6,0);
            d.Text(e.first,0,220,26,Indigo,1.25f,0);
            d.Text(e.second,0,281,26,Indigo,1.25f,0);
            d.Text(e.third,0,342,26,Indigo,1.25f,0);
            float sign=e.third==null?401:451;
            d.Text("LLQ",0,sign,21,Seal,6,0);
            Kite(106,sign,.57f,-.28f,19);
            d.Pop();
            d.Pop();
            if(clean)return;
            BackMark(g);
            if(g.book.Count>1) {
                d.Text("←  上一封",670,817,18,Pencil,2);
                d.Text("下一封  →",930,817,18,Pencil,2);
            }
            d.Text("收起",800,817,21,Seal,6);
            Camera(1375,817,.74f,Indigo);
            d.Text(g.pad?"R3  留影":"Q  留影",1467,817,19,Indigo,3);
        }
        void OnPaper(int n)
        {
            d.At(801,76,701f/887);
            bool rain=n==9||n==11;
            if(rain)for(int j=0;j<132;j++) {
                int seed=j*113;
                float a=Fract(Hash(seed)+t*Range(seed+1,.88f,1.33f));
                float x=Range(seed+3,153,834)-a*(n==9?101:36);
                float y=77+a*689;
                d.Line(x,y,x-3,y+Range(seed+6,9,26),1.26f,Paper.Alpha(.41f*Bell(a)));
            }
            if(n==0||n==5||n==9||n==12)for(int j=0;j<55;j++) {
                int seed=j*537+132;
                float x=n==5?Range(seed,179,698):Range(seed,405,543);
                float y=n==0?Range(seed+1,365,422):n==12?Range(seed+1,589,625):Range(seed+1,578,733);
                float w=Range(seed+2,3,13)*(1+.68f*Sin(j+t*3.7f));
                d.Line(x-w,y,x+w,y,1.7f,Butter.Alpha(.79f*Sq(Sin(t*1.9f+j))));
            }
            if(n==16||n==6) {
                float x=n==6?557:466,y=n==6?411:584;
                for(int j=0;j<4;j++) {
                    float h=Fract(j*.25f+t*.22f),s=17*Sin(h*7+t*.55f);
                    d.Brush((x,y),(x+s*2,y-57),(x-s*3,y-128),(x+s*2,y-215),
                        .6f,9*h,1,Cream.Alpha(.12f*Bell(h)),Cream.Alpha(0),35);
                }
            }
            if(n==17) d.Glow(526,412,43,Butter.Alpha(.24f+.22f*Sin(t*1.7f)));
            if(n==13)d.Glow(514,452,127,Amber.Alpha(.31f+.15f*Sin(t*2.2f)));
            for(int j=0;j<38;j++) {
                int seed=j*41+919;
                float a=Fract(Hash(seed)+t*Range(seed+7,.041f,.127f));
                float x=Range(seed+3,96,772)+49*Sin(a*4+j),y=807-743*a;
                if(n==1)x=451+(x-451)*(.69f-.51f*a);
                float radius=Range(seed+13,.92f,2.6f);
                var tone=(n==1?Butter:Cream).Alpha(Bell(a)*.73f);
                d.Glow(x,y,13,tone.Alpha(.47f));d.Dot(x,y,radius,tone);
            }
            d.Pop();
        }
        static readonly string[] Next={"去看雪山","去灯塔那边","下楼散步"};
        static readonly string[] EndWords={"那就等第一场雪。","这次换我拿望远镜。","楼下的烧饼，该出炉了。"};
        static readonly string[] Response={"出发那天，记得带上保温瓶。","灯转一圈，你就能看见我挥一次手。","他说，那就买两个。"};
        static readonly string[] Farewell={"回到标题","再选一站","旅册"};
        static readonly int[] Places={Art.Snowfall,Art.Headland,Art.Downstairs};
        void Map(Game g)
        {
            float u=g.choiceTime;
            d.Picture(Art.Map,0,0,1600,900);
            d.Text("哎，那下次去这儿？",800,105,32,Indigo,6);
            V origin=(817,658);
            d.Wash(origin.x,origin.y,10,11,Amber.Alpha(.9f),19);
            d.Dot(origin.x,origin.y,3,Seal);
            for(int i=0;i<3;i++) {
                if(g.chosen>=0&&i!=g.chosen)d.Fade(Smooth(1,.05f,u));else d.Push();
                V pin=Game.MapPins[i];bool curr=i==g.focus;
                Ink c=curr?Seal:Indigo;
                if(curr) {
                    float k=g.chosen<0?1:Smooth(.05f,2.1f,u);
                    V a=origin,b=Mix(origin,pin,.35f)+(V)(62,-59),cc=Mix(origin,pin,.68f)+(V)(-79,42);
                    for(int n=0;n<48*k;n++) {
                        V p=Bezier(a,b,cc,pin,n/48f);
                        d.Dot(p.x,p.y,1.41f,c.Alpha(g.chosen>=0?.88f:.44f));
                    }
                    V q=Bezier(a,b,cc,pin,k);
                    if(g.chosen>=0&&k<1)Kite(q.x,q.y,.8f,-PI*.49f,44,i==0);
                }
                d.Glow(pin.x,pin.y,89,Paper.Alpha(curr?.74f:.46f));
                if(curr) {
                    d.Ring(pin.x,pin.y,22+3*Sin(2.4f*t),1.8f,c);
                    d.Ring(pin.x,pin.y,31+4*Sin(2.4f*t),.95f,c.Alpha(.53f));
                }
                if((g.book.endings&(1<<i))!=0) {
                    d.At(pin.x,pin.y,1.1f,-.34f);
                    for(int j=0;j<5;j++)
                        d.Line(Polar(-PI*.5f+j*Turn/5,14),Polar(-PI*.5f+(j+2)*Turn/5,14),1.9f,c);
                    d.Pop();
                }else {d.Dot(pin.x,pin.y,8,c);d.Dot(pin.x,pin.y,4,Paper);}
                d.Glow(pin.x,pin.y+81,252,85,Paper);
                d.Text(Next[i],pin.x,pin.y+81,25,c,3);
                d.Pop();
            }
            if(g.chosen<0) {
                d.Text(g.pad?"左右选择    A 落笔":"左右选择    回车落笔",800,807,20,Indigo,2.5f);
                BackMark(g);
            }else d.Text(EndWords[g.chosen],800,782,27,Seal.Alpha(Smooth(1,2,u)),4);
        }
        void After(Game g,bool cleanFrame)
        {
            int n=g.chosen;float u=g.since;
            d.Picture(Places[n],0,0,1600,900);
            if(!g.book.quiet) {
                if(n==1) {
                    float light=Pow(.5f+.5f*Cos(t*1.8f),9);
                    d.Glow(1479,231,110,55,Butter.Alpha(light*.78f));
                    Star(1479,231,14*light,Ink.White);
                    for(int j=0;j<75;j++) {
                        float x=Range(j+41,574,997),y=Range(j*14,372,548);
                        float a=Pow(.5f+.5f*Sin(t*3.14f+j*9),6);
                        d.Line(x,y,x+Range(j,9,57),y-.75f,1.58f,Cream.Alpha(.77f*a));
                    }
                    for(int j=0;j<4;j++)Bird(643+128*j+38*Sin(t*.35f),119+32*Sin(j*55+t*.87f),.39f,
                        t*4.31f+j,Pencil.Alpha(.63f));
                }
                if(n==0||n==2)for(int j=0;j<(n==0?201:42);j++) {
                    int seed=j*91+46;
                    float v=Fract(Hash(seed)+t*Range(seed+1,.034f,.123f));
                    float x=Range(seed+2,608,1716)+41*Sin(v*7+j)-v*162,y=v*941-11;
                    if(n==0) {
                        float r=Range(seed+4,.8f,4.5f);
                        d.Dot(x,y,r,Cream.Alpha(.81f*Bell(v)));
                        d.Glow(x,y,r*4,Cream.Alpha(.37f*Bell(v)));
                    }else {
                        d.At(x,y,Range(seed+4,.38f,1.11f),v*16+j,Bell(v)*.81f);
                        d.Brush((-10,0),(-3,-3),(4,-2),(12,1),.1f,19,.41f,Sun,Amber,11);
                        d.Line(-13,0,7,-1,1,Gold);d.Pop();
                    }
                }
            }
            if(cleanFrame)return;
            const float cx=346;
            d.Glow(cx,488,728,1133,Paper.Alpha(.63f));
            d.Fade(Smooth(.09f,1.25f,u));
            d.Text("LLQ  &  LYJ",cx,117,17,Seal,5);
            d.Line(cx-151,117,cx-97,117,1.19f,Seal.Alpha(.6f));
            d.Line(cx+97,117,cx+151,117,1.19f,Seal.Alpha(.6f));
            d.Text(EndWords[n],cx,216,27,Indigo,4);
            d.Text(Response[n],cx,276,22,Indigo,2);
            Wordmark(cx,449,.63f,Indigo);
            d.Text("We will go on.",cx,540,22,Pencil,4);
            d.Pop();
            if(g.book.Count==18) {
                d.Glow(cx,640,489,90,Paper.Alpha(.78f));
                d.Text("十八封信都在了，还差明天的那一封。",cx,640,18,Seal.Alpha(Smooth(2.2f,4,u)),1.5f);
            }
            d.Fade(Smooth(1.37f,2.3f,u));
            for(int j=0;j<3;j++) {
                d.Glow(174+j*172,752,203,88,Paper.Alpha(.89f));
                Choice(g,Farewell[j],174+j*172,752,j,false,21);
            }
            d.Pop();
        }
    }
}
