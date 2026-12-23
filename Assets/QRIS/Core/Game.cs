using System;
using static Qris.Q;
using static System.MathF;
namespace Qris
{
    public enum Page { Title, Walk, Pause, Settings, Book, Letter, Still, Table, Map, Home, Gallery }
    public sealed class Game
    {
        readonly IPort host;
        public Album book { get; private set; }
        public Passage walk { get; private set; }
        public Page screen { get; private set; }
        public Page back { get; private set; }
        public Page letterBack { get; private set; }
        public Lens lens { get; private set; }
        public bool CanFrame => host is IPostcard &&
            (screen==Page.Walk&&walk.respawn<=0||screen==Page.Still||screen==Page.Table||
             screen==Page.Gallery||screen==Page.Home||screen==Page.Letter);
        public float elapsed, since, fade, mix, selectClock, toast, choiceTime, updateDelay;
        public int focus, chapter, letter, chosen=-1;
        public int clue {get;private set;}=-1;
        public bool pad, clean;
        public bool CanSeeArt => chapter<book.unlocked||chapter==9&&book.unlocked==9;
        public int GalleryCount => book.unlocked<9?book.unlocked:10;
        public string toastText="";
        string playing="";
        bool localMute;
        int backFocus;
        float fadeStep,repeat,repeatDir;
        Action change;
        public const float Tick=1/120f;
        public Game(IPort port) {
            host=port;
            book=Album.Read(port.ReadSave());screen=Page.Title;
            fade=1;fadeStep=-.75f;mix=1;
            SetMix();Track("Prelude",1.9f);
        }
        public bool Busy=>change!=null;
        public bool Dark=>screen==Page.Pause||screen==Page.Settings&&back==Page.Pause;
        public bool InBook=>screen==Page.Book||screen==Page.Letter;
        void Track(string name,float sec=1.75f)
        {
            if(name==playing)return;
            playing=name;host.Music(name,.91f,sec,true);
        }
        public void SetMix()
        {
            bool silent=book.mute||localMute;
            host.Mix(silent?0:Sq(book.music/10f)*mix,silent?0:Sq(book.fx/10f)*(mix*.43f+.57f));
        }
        public void Preserve()
        {
            if(walk!=null&&screen==Page.Walk&&!walk.replay)walk.Save();
            else host.WriteSave(book.Encode());
        }
        public void Blur()
        {
            if(screen==Page.Walk&&walk.ending<=0&&!Busy&&lens==null)Pause();
            Preserve(); localMute=true;SetMix();
        }
        public void Wake() {localMute=false;SetMix();}
        void Ui(string sound="turn",float volume=.43f){host.Sound(sound,volume,0,1);}
        void Select(int index,bool sound=true) {
            if(index==focus)return;
            focus=index;selectClock=0;clue=-1;
            if(sound)Ui("move",.32f);
        }
        void Toast(string message) {toastText=message;toast=1.63f;}
        public void ReportSave(bool recovered) {
            Toast(recovered?"已从上次的备份恢复旅程":"无法读写旅册，请检查本机存储空间");
            toast=6.3f;
        }
        void Show(Page name,int initial=0)
        {
            screen=name;since=0;focus=initial;selectClock=0;clue=-1;
            repeat=0;repeatDir=0;updateDelay=.085f;
        }
        void Dissolve(Action next,float seconds=.52f)
        {
            if(Busy)return;
            change=next;fadeStep=1/seconds;fade=Min(fade,.93f);
        }
        void Start(int n,bool replay,bool resume=false)
        {
            if(n==9){Table();return;}
            walk=new Passage(n,book,host,replay,resume);
            if(!replay)walk.Save();
            Show(Page.Walk);Track(Story.Tracks[n]);
        }
        void Title()
        {
            walk=null;Show(Page.Title);Track("Prelude");chosen=-1;
        }
        void Pause() {walk.Save();Show(Page.Pause);Ui("hush",.33f);}
        void Continue() { Show(Page.Walk); Ui("move",.23f); }
        void Settings() {back=screen;backFocus=focus;Show(Page.Settings);Ui();}
        void Journal() {
            if(screen==Page.Walk)walk.Save();
            back=screen;backFocus=focus;
            chapter=walk==null?book.unlocked:walk.index;
            Show(Page.Book,chapter);Ui("page",.46f);
        }
        void OpenLetter(int n)
        {
            if(!book.HasPage(n)) {Ui("hush");clue=n;return;}
            letter=n;chapter=n/2;letterBack=screen;
            Show(Page.Letter);Ui("page",.64f);
        }
        void Back() {
            if(screen==Page.Pause){Continue();return;}
            Ui("move");
            if(screen==Page.Letter)Show(letterBack,letterBack==Page.Walk?0:10+letter%2);
            else if(screen==Page.Settings||screen==Page.Book) {
                Show(back,backFocus);
                if(back==Page.Pause)Track(Story.Tracks[walk.index]);
                if(back==Page.Title)Track("Prelude");
            }
        }
        void Print()
        {
            Show(Page.Gallery);Ui("page");
            if(walk==null)Track(Story.Tracks[chapter]);
        }
        void LeavePrints()
        {
            Show(Page.Book,chapter);Ui("page");
            if(walk==null)Track(back==Page.Home?"Table":"Prelude");
        }
        void Still()
        {
            chapter=walk.index;
            if(!walk.replay) {
                book.stage=chapter+1;book.bells=0;book.unlocked=Math.Max(book.stage,book.unlocked);
                book.x=250;book.y=Stage.StartHeight(book.stage);
                host.WriteSave(book.Encode());
            }
            Show(Page.Still);Ui("page",.4f);
        }
        void CloseStill()
        {
            if(walk.replay) {
                walk=null;back=Page.Title;backFocus=1;
                Show(Page.Book,chapter);
                Track("Prelude");
            }else Start(book.stage,false);
        }
        void Table()
        {
            walk=null;chosen=-1;choiceTime=0;
            Show(Page.Table);
            Track("Table");
        }
        void Compose(Controls ctl,float dt)
        {
            int button=ctl.Hit(Key.Click)&&!lens.hidden?Lens.Button(ctl.mouse):-1;
            if(ctl.Hit(Key.Photo|Key.Back|Key.Pause)||pad&&ctl.Hit(Key.Umbrella)||button==0) {
                lens=null;toast=0;Ui("move",.24f);return;
            }
            if(lens.Step(ctl,button,dt,book.quiet))Ui("move",.31f);
            if(lens.flash>0||!ctl.Hit(Key.Accept|Key.Sing)&&button!=3)return;
            if(((IPostcard)host).SavePicture(this)) {
                Ui("shutter",.56f);
                lens.flash=.4f;
                Toast("已保存到「图片 / QRIS」");toast=2.43f;
            }else {
                Ui("hush",.38f);
                Toast("没能保存这张相片，请检查图片目录的权限和可用空间");toast=4;
            }
        }
        public void Advance(Controls ctl,float dt)
        {
            dt=Clamp(dt,0,.1f);
            toast-=dt;updateDelay-=dt;
            pad=ctl.pad;
            if(ctl.Hit(Key.Mute)){book.mute=!book.mute;Preserve();SetMix();Toast(book.mute?"已静音":"声音已开启");}
            if(ctl.Hit(Key.Full))host.Fullscreen();
            float goal=screen==Page.Pause||InBook||screen==Page.Settings?.46f:1;
            float nextMix=ExpTo(mix,goal,6,dt);
            if(Abs(nextMix-mix)>.00009f) {mix=nextMix;SetMix();}
            if(lens!=null){Compose(ctl,dt);return;}
            if(CanFrame&&!Busy&&fade<=.01f&&updateDelay<=0&&
               (ctl.Hit(Key.Photo)||ctl.Hit(Key.Click)&&
                (screen==Page.Walk&&walk.ending<=0&&Abs(ctl.mouse.x-1466)<34&&Abs(ctl.mouse.y-56)<34||
                 screen==Page.Letter&&Abs(ctl.mouse.x-1440)<112&&Abs(ctl.mouse.y-817)<39))) {
                lens=new Lens(this,ctl);toast=0;Ui("move",.24f);return;
            }
            elapsed+=dt;since+=dt;selectClock+=dt;
            if(fadeStep!=0) {
                fade=Sat(fade+fadeStep*dt);
                if(change!=null&&fade>=1) {
                    var fn=change;change=null;fn();fadeStep=-1.32f;
                    return;
                }
                if(fade<=0)fadeStep=0;
            }
            if(Busy)return;
            if(updateDelay>0)ctl.Consume();
            if(screen==Page.Walk) {
                if(walk.ending<=0) {
                    if(ctl.Hit(Key.Pause|Key.Back)||ctl.Hit(Key.Click)&&ctl.mouse.x>1500&&ctl.mouse.y<93) {Pause();return;}
                    if(ctl.Hit(Key.Book)) {
                        if(walk.picked>0)OpenLetter(walk.recently); else Journal();
                        return;
                    }
                }
                // Divide long presentation frames, consuming button edges only once.
                while(dt>.000001f) {
                    float step=Min(Tick,dt);
                    walk.Step(ctl,step);ctl.Consume();dt-=step;
                }
                if(walk.complete)Dissolve(Still,.8f);
                return;
            }
            bool confirm=ctl.Hit(Key.Accept|Key.Sing|Key.Jump);
            bool cancel=ctl.Hit(Key.Back|Key.Pause)||(pad&&ctl.Hit(Key.Umbrella));
            bool click=ctl.Hit(Key.Click);
            if(screen==Page.Still||screen==Page.Table) {
                bool last=screen==Page.Table;
                if(since>(last?9.3f:8.6f)||(since>.9f&&(click||confirm||cancel))) {
                    if(last)Dissolve(()=>Show(Page.Map,1),.73f);
                    else Dissolve(CloseStill,.72f);
                }
                return;
            }
            int dir=Nav(ctl,dt,true);
            int side=Nav(ctl,dt,false);
            if(screen==Page.Gallery) {
                if(cancel||ctl.Hit(Key.Book)||click&&ctl.mouse.x<215&&ctl.mouse.y>763) {
                    Dissolve(LeavePrints,.35f);return;
                }
                int axis=side!=0?side:dir;
                if(click&&ctl.mouse.x>1440)axis=1;
                if(click&&ctl.mouse.x<160)axis=-1;
                if(axis!=0&&GalleryCount>1) {
                    int next=(chapter+axis+GalleryCount)%GalleryCount;
                    Dissolve(()=>{chapter=next;Print();},.34f);
                }else if(confirm||click)clean=!clean;
                return;
            }
            int hover=ctl.pointer||click?HitTest(ctl.mouse):-1;
            if(hover==-2&&click)cancel=true;
            if(hover>=0&&(screen!=Page.Map||chosen<0)) {Select(hover,!click);if(click)confirm=true;}
            if(screen==Page.Home) {
                if(since<2.1f)return;
                int d=dir!=0?dir:side;
                if(d!=0)Select((focus+d+3)%3);
                if(confirm||cancel) {
                    int f=cancel?0:focus;
                    Ui();
                    if(f==1)Dissolve(()=>{chosen=-1;choiceTime=0;Show(Page.Map,1);});
                    else if(f==2)Journal();
                    else Dissolve(Title);
                }
                return;
            }
            if(screen==Page.Map) {
                if(chosen>=0) {
                    choiceTime+=dt;
                    if(choiceTime>=3.4f)Dissolve(()=>Show(Page.Home),.92f);
                    return;
                }
                if(cancel) {Dissolve(Title);return;}
                int n=side!=0?side:dir;
                if(n!=0)Select((focus+n+3)%3);
                if(confirm) {
                    chosen=focus;choiceTime=0;book.finished=true;
                    book.endings|=1<<chosen;Preserve();Ui("resolve",.77f);
                }
                return;
            }
            if(cancel&&screen!=Page.Title){Back();return;}
            if(screen==Page.Letter) {
                if(confirm||ctl.Hit(Key.Book))Back();
                else {
                    int ix=side!=0?side:dir;
                    if(click&&Abs(ctl.mouse.y-817)<37&&Abs(ctl.mouse.x-800)<193&&Abs(ctl.mouse.x-800)>69)
                        ix=ctl.mouse.x>800?1:-1;
                    if(ix!=0)for(int j=1;j<=18;j++) {
                        int n=(letter+j*ix+18)%18;
                        if(book.HasPage(n)&&n!=letter){chapter=n/2;letter=n;since=0;Ui("page");break;}
                    }
                }
                return;
            }
            if(screen==Page.Book) {
                if(ctl.Hit(Key.Book)){Back();return;}
                if((focus==14&&confirm||focus<10&&ctl.Hit(Key.Sing))&&CanSeeArt) {
                    clean=false;Dissolve(Print,.36f);return;
                }
                if(focus==14&&(dir!=0||side!=0)) {Select(side<0?chapter:chapter==9?12:10);return;}
                if(focus<10) {
                    if(dir!=0)Select((10+focus+dir)%10);
                    chapter=focus;
                    if(side>0||confirm&&!click) {
                        Select(chapter<=book.unlocked?12:13);return;
                    }
                    if(confirm&&click&&chapter>book.unlocked)Toast("旅程还没有到这里");
                } else {
                    if(side<0){Select(chapter);return;}
                    if(chapter>book.unlocked) {
                        Select(13);
                        if(confirm)Back();
                        return;
                    }
                    if(dir!=0)Select(chapter==9?12+(focus+dir+2)%2:10+(focus-10+dir+4)%4);
                    if(confirm) {
                        if(focus==13)Back();
                        else if(focus<=11)OpenLetter(chapter*2+focus-10);
                        else {
                            int n=chapter;Ui("chord",.45f);
                            if(back==Page.Pause)walk.Save();
                            Dissolve(()=>Start(n,true));
                        }
                    }
                }
                return;
            }
            if(ctl.Hit(Key.Book)&&screen!=Page.Settings){Journal();return;}
            int size=screen==Page.Settings?7:screen==Page.Pause?5:4;
            if(dir!=0)Select((focus+dir+size)%size);
            if(screen==Page.Settings) {
                if(click&&hover>=0&&hover<=1) {
                    if(ctl.mouse.x<795)return;
                    int count=(int)Clamp(Round((ctl.mouse.x-814)/25),0,10);
                    if(hover==0)book.music=count;else book.fx=count;
                    book.mute=false;Preserve();SetMix();Ui("move");return;
                }
                if(side!=0||confirm) {
                    int k=side!=0?side:1;
                    switch(focus) {
                        case 0:book.music=(int)Clamp(book.music+k,0,10);book.mute=false;break;
                        case 1:book.fx=(int)Clamp(book.fx+k,0,10);book.mute=false;break;
                        case 2:book.assist=!book.assist;break;
                        case 3:book.guide=!book.guide;break;
                        case 4:book.quiet=!book.quiet;break;
                        case 5:host.Fullscreen();break;
                        case 6:Back();return;
                    }
                    Preserve();SetMix();Ui("move");
                }
                return;
            }
            if(!confirm)return;
            if(screen==Page.Title) {
                switch(focus) {
                    case 0:
                        Ui("chord",.58f);
                        Dissolve(()=>{
                            bool restart=book.finished&&book.stage==9;
                            Start(restart?0:book.stage,false,!restart&&book.started);
                        },.88f);
                        break;
                    case 1:Journal();break;
                    case 2:Settings();break;
                    case 3:host.Quit();break;
                }
            } else if(screen==Page.Pause) {
                switch(focus){
                    case 0:Continue();break;
                    case 1:Journal();break;
                    case 2:Settings();break;
                    case 3:Ui();Dissolve(()=>Start(walk.index,walk.replay));break;
                    case 4:walk.Save();Ui();Dissolve(Title);break;
                }
            }
        }
        int Nav(Controls ctl,float dt,bool vertical)
        {
            Key a=vertical?Key.Up:Key.Left|Key.Previous;
            Key b=vertical?Key.Down:Key.Right|Key.Next;
            int code=vertical?1:2;
            if(ctl.Hit(a|b)) {repeat=.385f;repeatDir=ctl.Hit(a)?-code:code;return Sign(repeatDir);}
            if(Abs(repeatDir)==code) {
                if(!ctl.Has(a|b)){repeatDir=0;return 0;}
                repeat-=dt;
                if(repeat<=0){repeat=.141f;return Sign(repeatDir);}
            }
            return 0;
        }
        public static readonly V[] MapPins={ (383,326),(909,230),(1344,526) };
        int HitTest(V m)
        {
            bool At(float x,float y,float w,float h)=>Abs(m.x-x)<w*.5f&&Abs(m.y-y)<h*.5f;
            if((InBook||screen==Page.Settings||screen==Page.Map)&&At(129,817,194,85))return -2;
            if(screen==Page.Title)for(int j=0;j<4;j++){if(At(447,495+j*61,242,57))return j;}
            if(screen==Page.Pause)for(int j=0;j<5;j++){if(At(800,395+j*62,326,56))return j;}
            if(screen==Page.Settings)for(int j=0;j<7;j++){if(At(800,246+j*72,659,66))return j;}
            if(screen==Page.Book) {
                if(CanSeeArt&&At(1007,283,665,360))return 14;
                for(int j=0;j<10;j++)if(At(312,192+j*58,406,54))return j;
                for(int j=chapter>book.unlocked?3:chapter==9?2:0;j<4;j++)if(At(1007,550+j*61,665,54))return 10+j;
            }
            if(screen==Page.Letter)return At(800,817,135,76)?0:-1;
            if(screen==Page.Map)for(int j=0;j<3;j++)if(At(MapPins[j].x,MapPins[j].y+19,281,173))return j;
            if(screen==Page.Home)for(int j=0;j<3;j++)if(At(174+172*j,752,170,65))return j;
            return -1;
        }
    }
}
