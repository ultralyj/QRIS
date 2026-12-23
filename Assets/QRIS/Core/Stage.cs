using System;
using System.Collections.Generic;
using static Qris.Q;
using static System.MathF;

namespace Qris
{
    public enum Land { Pier, Arch, Garden, Roof, Isle, Lantern, Rail, Room, Lawn, Ice, Mist, Train, Petal, Lift, Leaf, Beam, Causeway }
    public enum Sign { Chime, Theatre, Duet, Note, Mill, Bell, Lamp, Bird, Dinner, Umbrella, Signal, Together, Flower, Lantern, Dog, Kite, Star, Look, Hand }
    public enum Feature { Cycle, Beacon, Maple, Rooftop, Flat, TrainStop, Viaduct, LanternString, Shrine,
                          Tea, Blossoms, Shelter, Suitcase, Dog, Camp, Gate, Arch, Grass, Crane, Pine, Camera, MoonDoor }
    public enum MoveKind { Still, Float, Bob, Rail, Rise, Ferry, Bud }
    public class Ledge
    {
        public float x,y,w,dy,dx,alt,period,phase;
        public int need;
        public Land kind;
        public MoveKind move;
        public float X,Y,lastX,lastY,alpha=1,drop=-1;
        public float Right => X+w;
        public float Top(float at) => Y+dy*Sat((at-X)/w);
        public bool Contains(float at,float margin=0) => at>=X-margin && at<=Right+margin;
        public bool Solid => alpha>.86f && (drop<0||drop<.74f);
        public bool Stable => move==MoveKind.Still && w>=180 && kind!=Land.Petal;
        public void Update(float t,float dt,int flags,float train, bool snap=false)
        {
            lastX=X;lastY=Y;
            float visible=(need&flags)==need?1:0;
            // The first drawn bridge must already catch a player who held
            // forward while ringing the bell at the very end of the pier.
            float speed=kind==Land.Beam||kind==Land.Train?3.25f:1.45f;
            alpha=snap?visible:Q.Move(alpha,visible,dt*speed);
            float v=period>0?.5f-.5f*Cos((t/period+phase)*Turn):0;
            if(move==MoveKind.Rail)v=Ease(train);
            if(move==MoveKind.Rise) v=Ease(alpha);
            if(drop>=0) {drop+=dt;if(drop>2.9f)drop=-1;}
            X=x+dx*v;
            // The signal reveals the train already resting on the rail.
            Y=move==MoveKind.Rail?y:y+alt*v+(1-alpha)*32+(drop<0?0:Smooth(.4f,1.15f,drop)*Smooth(2.9f,2.05f,drop)*90);
            if(snap){lastX=X;lastY=Y;}
        }
    }
    public class Mark
    {
        public float x,y,reach=146;
        public int bit,require,order;
        public Sign kind;
        public string line;
        public float lit,charge;
        public bool end;
        public bool Ready(int flags) => (flags&require)==require;
        public bool On(int flags) => (flags&bit)!=0;
        public float Distance(float px,float py) => new V(x-px,(y-py)*.92f).Length;
    }
    public readonly struct Zone
    {
        public readonly float x,right,ceiling,baseY;
        public readonly int need;
        public Zone(float x,float width,float top,float bottom,int need=0) {this.x=x;right=x+width;ceiling=top;baseY=bottom;this.need=need;}
        public bool In(float px,float py,int f) => px>=x&&px<=right&&py>=ceiling&&py<baseY&&(f&need)==need;
    }
    public readonly struct Wall
    {
        public readonly float x,y;
        public readonly int need;
        public readonly string hint;
        public Wall(float x,float y,int need,string hint) { this.x=x;this.y=y;this.need=need;this.hint=hint; }
    }
    public readonly struct Prop
    {
        public readonly Feature kind;public readonly float x,y,s;public readonly int bit;
        public Prop(Feature kind,float x,float y,float scale,int bit) { this.kind=kind;this.x=x;this.y=y;s=scale;this.bit=bit; }
    }

    public sealed partial class Stage
    {
        public int id;
        public float start=250,limit,water=860,abyss=1070;
        public static float StartHeight(int chapter)=>chapter==4?RailPlatformY:chapter==8?646:670;
        public readonly float startY;
        public Ink deep,mid,leaf,glint,surface;
        public bool Dark => id==4||id==6||id==8;
        public readonly List<Ledge> ledges=new List<Ledge>();
        public readonly List<Mark> marks=new List<Mark>();
        public readonly List<Zone> winds=new List<Zone>();
        public readonly List<Zone> rain=new List<Zone>();
        public readonly List<Wall> gates=new List<Wall>();
        public readonly List<Prop> props=new List<Prop>();
        public readonly V[] letters=new V[2];
        public int sequence, firstNote, countNotes;
        public int all;
        public Stage(int chapter)
        {
            id=chapter;startY=StartHeight(chapter);
            switch(id) {
                case 0: Tide(); break;
                case 1: Answer(); break;
                case 2: WestWind(); break;
                case 3: Window(); break;
                case 4: Rail(); break;
                case 5: Corolla(); break;
                case 6: Lanterns(); break;
                case 7: Swallow(); break;
                case 8: North(); break;
                default: throw new ArgumentOutOfRangeException(nameof(chapter));
            }
            foreach(var l in ledges) l.Update(0,0,0,0,true);
            foreach(var m in marks) if(!m.end)all|=m.bit;
        }
        void Palette(int a,int b,int c,int d,int e) {deep=a;mid=b;leaf=c;glint=d;surface=e;}
        Ledge P(float x,float y,float w,Land k=Land.Arch,float slope=0,int need=0)
        {
            var p=new Ledge {x=x,y=y,w=w,dy=slope,kind=k,need=need};ledges.Add(p);return p;
        }
        void Slide(float x,float y,float w,float dx,float dy,float period,Land kind=Land.Lift,float phase=0,int need=0)
        {
            var p=P(x,y,w,kind,0,need);p.dx=dx;p.alt=dy;p.period=period;p.phase=phase;
            p.move=MoveKind.Float;
        }
        public const float RailPlatformY=626;
        // Allow a short hop beneath the saloon ceiling. The door thresholds
        // remain clear for full jumps to or from a stationary platform.
        public const float RailCabinHopHeight=42;
        public Ledge RailCar { get; private set; }

        // Q3 stores whole-pixel bookmarks on stable ground. Recognise the
        // former road profile without pulling a bookmark across the viaduct.
        public float RestoreRailBookmark(float x,float y)
        {
            float oldGround;
            if(x>=0&&x<=4800)oldGround=Lerp(670,626,Sat((x-1900)/930));
            else if(x>=7990&&x<=limit)oldGround=Lerp(591,658,Sat((x-9140)/700));
            else return y;
            return Abs(y-oldGround)<=1.1f?RailPlatformY:y;
        }
        Mark M(Sign kind,float x,float y,int bit,string line="",int need=0,int order=0)
        {
            var m=new Mark {kind=kind,x=x,y=y,bit=bit,line=line,require=need,order=order}; marks.Add(m);return m;
        }
        void End(Sign kind,float x,float y,int need)
        {
            var m=M(kind,x,y,1<<18,"",need);m.end=true;m.reach=170;limit=x+90;
        }
        void Lock(float x,float y,int need,string hint) => gates.Add(new Wall(x,y,need,hint));
        void Lift(float x,float w,float top,float bottom,int need=0) => winds.Add(new Zone(x,w,top,bottom,need));
        void D(Feature kind,float x,float y,float scale=1,int bit=0) => props.Add(new Prop(kind,x,y,scale,bit));
        void Pages(float ax,float ay,float bx,float by){letters[0]=(ax,ay);letters[1]=(bx,by);}
        void Motif(float startX,float y,int a,int b,int c,int first,Sign kind)
        {
            firstNote=first;countNotes=3;sequence=first*7;
            M(kind,startX,y,first,"",0,a);
            M(kind,startX+270,y,first*2,"",0,b);
            M(kind,startX+540,y,first*4,"",0,c);
        }
        public Mark Exit => marks[marks.Count-1];
        public Ledge Floor(float x,float y,float tolerance=12)
        {
            Ledge pick=null;float best=tolerance;
            foreach(var p in ledges) if(p.Solid&&p.Contains(x,4)) {
                float d=Abs(p.Top(x)-y);if(d<=best){best=d;pick=p;}
            }
            return pick;
        }
        public int Count(int flags)
        {
            int n=0;foreach(var m in marks)if(!m.end&&m.On(flags))n++;return n;
        }
        public Mark NextNote(int flags)
        {
            int ord=1;
            foreach(var m in marks)if(m.order!=0&&m.On(flags))ord++;
            foreach(var m in marks)if(m.order==ord)return m;
            return null;
        }
        public Mark NextMark(int flags)
        {
            foreach(var m in marks) {
                if(m.On(flags)||!m.Ready(flags))continue;
                return m.order==0?m:NextNote(flags);
            }
            return null;
        }
    }
}
