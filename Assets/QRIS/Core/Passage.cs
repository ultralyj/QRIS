using System;
using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public enum Fleck { Dust, Drop, Seed, Spark, Petal, Snow, Feather }
    public struct Mote
    {
        public float x,y,dx,dy,g,age,life,spin,r;
        public Fleck kind;
        public Ink ink;
    }

    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public sealed partial class Passage
    {
        public const float RunSpeed=354, Gravity=1850, Leap=786;
        public readonly Stage level;
        public readonly Album book;
        public readonly Drape drape=new Drape();
        readonly IPort host;
        public readonly bool replay;
        public int flags, missed, recently=-1;
        public float x,y,vx,vy,face=1,stride,run,air,fall,knee,glide,umbrella,wet,wind,time;
        public float camX,camY,zoom=1,pan,panY,colour=.42f;
        float previousSubject,previousFrameX;
        public float train,boarded,ending,respawn,echo,vibe,glitter,picked,breath,beside=60;
        public float flight;
        public Mark bearing;
        public V departure;
        public float wx,wy,pickX,pickY,bloomX,bloomY,echoX,echoY;
        public bool flying,open,swimming,flapped,soaring,storm;
        public bool complete => ending>=4.3f;
        public float wishTime => lastMark?.kind==Sign.Bell?2.8f-vibe:3;
        public bool riding => floor!=null&&floor.kind==Land.Train;
        public bool together => level.id==4&&(flags&4)!=0;
        public bool canGlide => level.id>2||level.id==2&&(flags&1)!=0;
        public bool canFlap => level.id>5||level.id==5&&(flags&1)!=0;
        public float captionTime,captionLength;
        public string caption="";
        public Mark near,lastMark;
        public Wall? wall;
        public Ledge floor;
        public Mote[] motes=new Mote[420];
        public int used;
        float safeX,safeY,coyote,buffer,grace,freeSong,step,lastSave,wait,active,headwind;
        float shoeDelay;
        readonly Ledge carriage;
        int railDirection,seed=8821;
        public bool inTransit => railDirection!=0;
        public int index => level.id;
        public float silence => wait;
        public float cameraLeft => camX-800/zoom;
        public float cameraTop => camY-450/zoom;
        public V ToView(float px,float py) => ((px-camX)*zoom+800,(py-camY)*zoom+450);
        public Passage(int stage,Album album,IPort port,bool visit,bool resume=false)
        {
            level=new Stage(stage);book=album;host=port;replay=visit;
            x=level.start;y=level.startY;
            if(resume&&book.started&&stage==book.stage) {
                x=book.x;y=book.y;flags=book.bells&level.all;
                // v0.1 sampled the bookmark one physics tick before WallClamp.
                // Recover only that small overrun and keep checking the floor.
                if(x>level.limit&&x<=level.limit+Ceiling(RunSpeed*Game.Tick))x=level.limit;
                if(stage==4) {
                    y=level.RestoreRailBookmark(x,y);
                    if(x>=7860)train=1;
                }
                // Bookmarks on the old stepped bridge retain their progress.
                if(stage==2)y=level.startY;
            }
            foreach(var p in level.ledges) {
                if(p.kind==Land.Train)carriage=p;
                p.Update(0,0,flags,train,true);
            }
            foreach(var m in level.marks)m.lit=m.On(flags)?1:0;
            floor=level.Floor(x,y);
            if(floor==null||!floor.Stable||x>level.limit) {
                x=level.start;y=level.startY;floor=level.Floor(x,y);train=0;
            }
            safeX=x;safeY=y;coyote=.135f;lastSave=x;grace=.2f;
            UpdateCamera(0,true);FindMark();
            colour=PigmentLevel();drape.Settle(this);
            StartStory();
        }
        float PigmentLevel()
        {
            float n=level.Count(flags)/(float)Max(1,level.marks.Count-1);
            float initial=index==0?.38f:(level.Dark?.77f:.66f);
            return Lerp(initial,1.08f,Sat(n*.75f+x/level.limit*.34f+ending*.35f));
        }
        void SaveSpot(bool force=false)
        {
            if(!replay) {
                book.started=true;book.stage=index;book.unlocked=Math.Max(book.unlocked,index);
                book.x=safeX;book.y=safeY;book.bells=flags;
            }
            if(force||Abs(lastSave-safeX)>840) {
                host.WriteSave(book.Encode());lastSave=safeX;
            }
        }
        public void Save() => SaveSpot(true);
        public void Say(string line,float duration=3.6f)
        {
            if(string.IsNullOrEmpty(line)) return;
            caption=line;captionTime=captionLength=duration;
        }
        void Sfx(string name,float gain=1,float pitch=1,float px=0)
            => host.Sound(name,gain,px==0?0:Clamp((px-camX)/960,-.84f,.84f),pitch);
        public void Burst(float px,float py,int count,Fleck type,Ink ink,float power=1)
        {
            for(int j=0;j<count&&used<motes.Length;j++) {
                int n=(++seed)*19;
                float a=Range(n,-PI-.38f,.38f);
                float speed=Range(n+1,36,278)*power;
                float gravity=type==Fleck.Drop?600:type==Fleck.Dust?22:type==Fleck.Spark?54:142;
                motes[used++]=new Mote {
                    x=px+Range(n+3,-15,15), y=py+Range(n+4,-8,6),dx=Cos(a)*speed,dy=Sin(a)*speed,
                    life=Range(n+5,.65f,1.9f)*(type==Fleck.Dust?.44f:1),r=Range(n+6,1.3f,4.9f),
                    ink=ink.To(Ink.Paper,Hash(n+2)*.67f),kind=type,g=gravity,spin=Range(n+8,-6,6)
                };
            }
        }
        void Particles(float dt)
        {
            for(int j=used-1;j>=0;j--) {
                ref Mote p=ref motes[j];p.age+=dt;
                if(p.age>p.life) { p=motes[--used];continue; }
                p.x+=p.dx*dt;p.y+=p.dy*dt;p.dx*=1-dt*.93f;
                p.dy+=dt*p.g;
            }
        }
        public void ResetToLand()
        {
            if(respawn>0||ending>0)return;
            Burst(x,Min(y,level.water),29,Fleck.Drop,Ink.Paper,.85f);
            Sfx(level.water>1050?"swoop":"splash",.54f);
            missed++;respawn=.95f;floor=null;
            vx=vy=0;swimming=flying=soaring=false;umbrella=glide=wet=wind=0;
        }
        void Restore()
        {
            x=safeX;y=safeY;vx=vy=0;face=1;pan=panY=0;
            if(carriage!=null){train=x<7850?0:1;boarded=0;railDirection=0;}
            foreach(var p in level.ledges){p.drop=-1;p.Update(time,0,flags,train,true);}
            floor=level.Floor(x,y);coyote=.135f;
            flapped=false;echo=flight=0;buffer=0;grace=.21f;
            UpdateCamera(0,true);drape.Settle(this);
            if(missed==3&&!book.assist&&book.guide)Say("可以在设置里开启「轻盈」，让跳跃更从容。",4.4f);
        }
        void UpdateCamera(float dt,bool snap=false)
        {
            // Spend distance on a change of direction. Letting go of a key
            // keeps the framing the player just chose, even halfway through a turn.
            float dx=x-previousSubject;
            previousSubject=x;
            if(snap)pan=0;
            else if(ending<=0&&dx!=0) {
                float look=dx<0?-146:72;
                float travel=Abs(dx);
                pan=Move(pan,ExpTo(pan,look,1f/216,travel),travel*.38f);
            }
            float hall=index==0?Smooth(7460,8150,x):0;
            float arrival=Smooth(level.limit-720,level.limit-205,x);
            float baseZoom=1.02f;
            if(index==2||index==7) baseZoom=.89f;
            if(index==5||index==6||index==8)baseZoom=.94f;
            if(index==4)baseZoom=Lerp(baseZoom,.865f,Bump(3850,4750,7850,8810,x));
            if(book.quiet)baseZoom=1;
            else {
                baseZoom+=.066f*Smooth(840,200,x);
                // The auditorium already has a push-in on sitting down.
                // Keep the aisle at one scale until that action is requested.
                float approach=index==0?0:.056f;
                baseZoom+=approach*arrival+(.116f-approach)*Smooth(0,2,ending);
                baseZoom+=(index==7?-.16f:index==3?.32f:index==1||index==6||index==8?.38f:index==5?.33f:.23f)*Ease(ending/3.1f);
            }
            float nextZoom=snap?baseZoom:ExpTo(zoom,baseZoom,ending>0?2.25f:6,dt);
            // Zoom about the level train floor. Zooming about the centre of
            // the screen moves the rails up and down through the dead zone.
            if(!snap&&index==4&&ending<=0&&zoom!=nextZoom)
                camY=Stage.RailPlatformY+(camY-Stage.RailPlatformY)*(zoom/nextZoom);
            zoom=nextZoom;
            float offset=Lerp(98+pan*(1-hall),-46,arrival);
            float targetX=Clamp(x+offset,575/zoom,level.limit-48);
            if(index==7&&ending>0)targetX=x-31-87*Smooth(.4f,3.8f,ending);
            if(ending>0&&index!=7) {
                float centre=level.Exit.x+(index==3?118:index==6?8:index==2?37:0);
                targetX=Lerp(targetX,centre,Smooth(.06f,2.2f,ending));
            }
            float targetY=y-202/zoom;
            if(index==2)targetY-=116*Smooth(2100,940,x)/zoom;
            if(swimming) targetY=Lerp(targetY,y+Clamp(vy*.32f,-100,100),wet);
            float bias=0;
            if(index==8) {
                foreach(var m in level.marks)if(!m.On(flags)&&m.y>800&&Abs(m.x-x)<720)
                    bias=Max(bias,120*Smooth(720,360,Abs(m.x-x))*(1-wet));
            }
            if(floor!=null) {
                if(y>620&&index!=8)targetY=Min(519,targetY);
                if(!snap&&Abs(camY-targetY)<18)targetY=camY;
            } else if(!swimming&&!soaring) {
                if(!snap)targetY=Clamp(camY,targetY-25,targetY+126);
            }
            panY=snap?bias:ExpTo(panY,bias,4,dt);
            // Carry most of this tick's travel directly. Only the residual
            // eases out, so the foreground settles with the last footfall.
            float carry=ending>0?0:book.quiet?.93f:Lerp(.78f,.94f,hall);
            camX=snap?targetX:ExpTo(camX+carry*(targetX-previousFrameX),targetX,ending>0?6.3f:8,dt);
            previousFrameX=targetX;
            camY=snap?targetY:ExpTo(camY,targetY+panY,soaring?6.7f:5.2f,dt);
            if(!swimming) camY=Clamp(camY,y-344/zoom,y+118/zoom);
        }
        public void Step(Controls input,float dt)
        {
            Integrate(input,dt);
            drape.Advance(this,dt);
        }
        void Integrate(Controls input,float dt)
        {
            time+=dt;captionTime=Max(0,captionTime-dt);freeSong-=dt;
            shoeDelay=Max(0,shoeDelay-dt);
            echo=Max(0,echo-dt);vibe=Max(0,vibe-dt);glitter=Max(0,glitter-dt);picked=Max(0,picked-dt);
            flight=Max(0,flight-dt);
            knee=Max(0,knee-dt*4.85f);grace=Max(0,grace-dt);
            Particles(dt);
            if(respawn>0) {
                float before=respawn;respawn=Max(0,respawn-dt);
                if(before>.49f&&respawn<=.49f)Restore();
                return;
            }
            if(ending>0) {
                ending+=dt;
                if(index==7) {
                    vx=ExpTo(vx,211,4.7f,dt);x+=vx*dt;stride+=vx*dt*Turn/169;
                    run=ExpTo(run,.88f,5,dt);
                    BurstGrass(dt);
                }else {
                    vx=0;run=ExpTo(run,0,10,dt);
                    x=ExpTo(x,level.Exit.x-28,3.8f,dt);
                    if(together)beside=ExpTo(beside,49,6,dt);
                }
                vy=0;
                if(index==0&&Cross(.72f))Sfx("applause",.45f);
                if(index==2&&Cross(2.46f))Sfx("shutter",.53f);
                if(index==3&&Cross(2.29f))Sfx("china",.71f);
                if(index==5&&Cross(.92f))Sfx("parasol",.46f);
                if(index==6&&Cross(2.05f))Sfx("bloom",.54f);
                if(index==8&&Cross(1.86f))Sfx("move",.52f,.78f);
                bool Cross(float a)=>ending>=a&&ending-dt<a;
                if(index==3||index==6)
                    for(int k=0;k<5;k++) {
                        float when=.49f+k*.57f;
                        if(Cross(when))Sfx("fire",.29f,Range(k*53,.83f,1.13f),x+Range(k*127,-582,619));
                    }
                level.Exit.lit=ExpTo(level.Exit.lit,1,4.3f,dt);glide=ExpTo(glide,0,9,dt);
                face=1;
                UpdateCamera(dt);colour=ExpTo(colour,1.07f,1,dt);return;
            }
            if(input.Hit(Key.Reset)){ResetToLand();return;}
            int axis=grace>0?0:input.Axis;
            bool jump=input.Hit(Key.Jump|Key.Up),holding=input.Has(Key.Jump|Key.Up);
            // A breath between closing and opening her eyes. A jump always
            // lets the player leave immediately.
            if(wishTime<1.13f&&floor!=null&&!jump)axis=0;
            if(swimming) { jump=input.Hit(Key.Jump);holding=input.Has(Key.Jump); }
            wait=Abs(vx)<4&&!jump&&!input.Has(Key.Sing)?wait+dt:0;
            // A train departs when the traveler walks into the car. Standing
            // at the arriving edge never sends her back automatically.
            if(riding&&!inTransit) {
                if(train==0&&x>4880&&axis>0)railDirection=1;
                if(train==1&&x<7910&&axis<0)railDirection=-1;
                if(inTransit){boarded=0;Sfx("train",.76f);}
            }
            bool carried=inTransit;
            if(inTransit) {
                boarded+=dt;train=Sat((boarded-1.05f)/7.8f);
                if(railDirection<0)train=1-train;
                if(boarded>=8.85f){railDirection=0;Sfx("arrival",.78f);}
            }
            foreach(var p in level.ledges)p.Update(time,dt,flags,train);
            if(floor!=null) {
                x+=floor.X-floor.lastX;y+=floor.Y-floor.lastY;
                if(!floor.Solid) {floor=null;coyote=.065f;}
            }else if(carried) {
                // Keep the velocity of the train through a jump in its cabin.
                x+=carriage.X-carriage.lastX;y+=carriage.Y-carriage.lastY;
            }
            storm=false;
            foreach(var z in level.rain) if(z.In(x,y,flags)){storm=true;break;}
            bool wasOpen=open;
            bool inside=carriage!=null&&carriage.Solid&&carriage.Contains(x,-38)&&y>carriage.Y-192;
            open=index==4&&(flags&1)!=0&&!riding&&!inTransit&&!inside&&
                (input.Has(Key.Down|Key.Umbrella)||together||book.assist&&storm);
            if(!wasOpen&&open&&umbrella<.2f)Sfx("parasol",.46f);
            umbrella=ExpTo(umbrella,open?1:0,14,dt);
            headwind=ExpTo(headwind,storm?1:0,9,dt);
            if(axis!=0) face=axis;
            if(together)beside=ExpTo(beside,face*59,6.7f,dt);
            if(jump)buffer=book.assist?.265f:.16f;else buffer-=dt;
            if(swimming) MoveInWater(input,axis,dt);
            else MoveOnLand(axis,holding,dt);
            if(respawn>0)return;
            WallClamp();
            air=ExpTo(air,floor==null?1:0,14,dt);
            fall=ExpTo(fall,Clamp(vy/750,-1,1),12,dt);
            run=ExpTo(run,Sat(Abs(vx)/RunSpeed),11,dt);
            glide=ExpTo(glide,flying?1:0,10,dt);wet=ExpTo(wet,swimming?1:0,6,dt);
            wind=ExpTo(wind,soaring?1:0,6,dt);
            colour=ExpTo(colour,PigmentLevel(),1.4f,dt);
            FindMark();
            CheckLetters();
            Resonance(input,dt);
            StoryStep();
            UpdateCamera(dt);
        }
        void BurstGrass(float dt)
        {
            step+=vx*dt;
            if(step<84)return;
            step=0;
            Burst(x-25,y-6,8,Fleck.Seed,level.glint,.48f);Sfx("grass",.19f,Range(seed,.92f,1.1f));
        }
        void MoveInWater(Controls input,int axis,float dt)
        {
            int vertical=(input.Has(Key.Down|Key.Umbrella)?1:0)-(input.Has(Key.Up|Key.Jump)?1:0);
            float up=vertical==0?-22:vertical*348;
            if(vertical!=0)breath=0;else breath+=dt;
            if(breath>1)up=-8;
            vx=ExpTo(vx,axis*345,5.7f,dt);vy=ExpTo(vy,up,5.8f,dt);
            x+=vx*dt;y=Clamp(y+vy*dt,level.water+34,1570);
            stride+=dt*(2+Abs(vx)*.01f);
            if((y<=level.water+51&&vertical<0)||(input.Hit(Key.Jump)&&y<level.water+131)) {
                swimming=false;vy=-950;flapped=false;buffer=0;breath=0;
                Burst(x,level.water,30,Fleck.Drop,Ink.Paper);Sfx("splash",.46f,1.2f);
            }
        }
        void MoveOnLand(int axis,bool holding,float dt)
        {
            if(floor!=null){coyote=book.assist?.235f:.14f;flapped=false;}
            else coyote-=dt;
            if(buffer>0&&coyote>0) Jump(false);
            else if(buffer>0&&canFlap&&!flapped&&floor==null&&active>.115f) Jump(true);
            active+=dt;
            bool inAir=floor==null;
            bool catchWind=holding||book.assist&&axis!=0&&vy>=0&&!OverLand();
            flying=canGlide&&inAir&&catchWind&&vy>=-60;
            soaring=false;
            float target=axis*RunSpeed;
            if(open&&floor!=null)target*=together?.69f:.63f;
            if(storm&&!open)target-=headwind*(402+46*Sin(time*4));
            if(inTransit) {
                float at=x-carriage.X;
                if((at>652&&target>0)||(at<192&&target<0))target=0;
            }
            
            vx=Move(vx,target,(inAir?(axis==0?1240:2180):axis==0?2880:2140)*dt);
            float oldY=y;
            x+=vx*dt;
            if(inTransit) x=Clamp(x,carriage.X+88,carriage.Right-88);
            if(floor!=null) {
                if(!floor.Contains(x,9)) {floor=null; inAir=true;}
                else {
                    y=floor.Top(x);
                    if(floor.Stable&&floor.Contains(x,-30)) {
                        float anchor=Min(level.limit,Clamp(x,floor.X+62,floor.Right-65));
                        if(x>222||floor.x>0){safeX=anchor;safeY=floor.Top(anchor);}
                        if(Abs(safeX-lastSave)>840){missed=0;SaveSpot();}
                    }
                    float dist=Abs(vx)*dt;
                    if(dist>.01f){
                        float cycle=open?145:202;
                        float beforeStep=Floor(stride/PI);
                        stride+=dist/cycle*Turn;
                        if(Floor(stride/PI)>beforeStep) {
                            step=0;
                            if(shoeDelay<=0) {
                                bool left=((int)beforeStep&1)==0;
                                Sfx(Shoe(floor,!left),left?.17f:.164f,Range(seed,.966f,1.043f));
                            }
                            Burst(x-8*face,y-4,3,index==4?Fleck.Drop:Fleck.Dust,level.glint,.31f);
                        }
                    }
                }
            }
            if(inAir) {
                float top=0;
                if(catchWind&&canGlide) {
                    foreach(var zone in level.winds) if(zone.In(x,y,flags)){
                        soaring=true;top=zone.ceiling;break;
                    }
                }
                if(soaring) {
                    if(wind<.012f)Sfx("wind",.7f);
                    flying=true;vy=Move(vy,-Min(512,105+(y-top)*2.5f),2920*dt);
                } else if(flying)vy=Min(vy+Gravity*.38f*dt,book.assist?122:142);
                else {
                    if(!holding&&vy<0&&!book.assist)vy=Min(0,vy+1120*dt);
                    vy=Min(vy+Gravity*dt,1040);
                }
                y+=vy*dt;
                if(vy>=0) {
                    float closest=float.PositiveInfinity; Ledge landing=null;
                    foreach(var p in level.ledges) {
                        if(!p.Solid||!p.Contains(x,book.assist?21:11)) continue;
                        float hit=p.Top(x);
                        float prev=hit+p.lastY-p.Y;
                        if(oldY<=prev+5&&y>=hit&&hit<closest){closest=hit;landing=p;}
                    }
                    if(landing!=null)LandOn(landing,closest);
                }
                if(index==8&&y>=level.water+54&&floor==null) {
                    swimming=true;flying=soaring=false;vy*=.28f;flapped=false;buffer=0;
                    Sfx("splash",.54f);Burst(x,level.water,28,Fleck.Drop,Ink.Paper,1.26f);
                } else if(y>Min(level.abyss,Min(level.water+74,camY+700/zoom)))ResetToLand();
            }
        }
        bool OverLand()
        {
            foreach(var p in level.ledges)if(p.Solid&&p.Contains(x,19)&&p.Top(x)>=y-5)return true;
            return false;
        }
        void Jump(bool second)
        {
            if(second)flapped=true;
            vy=-(second?749:Leap);
            if(riding&&(inTransit||carriage.Contains(x,-100)))vy=-Sqrt(2*Gravity*Stage.RailCabinHopHeight);
            buffer=0;coyote=0;floor=null;active=0;
            Sfx(second?"bloom":"lift",second?.56f:.34f,Range(seed,.94f,1.064f));
            Burst(x,y,second?24:9,second?Fleck.Petal:Fleck.Dust,second?0xef775d:level.glint,.76f);
            if(second){glitter=.63f;bloomX=x;bloomY=y;}
        }
        string Shoe(Ledge ground,bool right=false)
        {
            // The two stone stairs by each station get the same rain as the
            // platform. The carriage on the very same line stays dry.
            var surface=ground.kind;
            if(index==4&&(surface==Land.Rail||surface==Land.Pier||
                surface==Land.Lift&&ground.move==MoveKind.Still))return right?"slushR":"slush";
            switch(surface) {
                case Land.Pier: case Land.Train: case Land.Room: return right?"woodR":"wood";
                case Land.Lift: case Land.Beam: case Land.Mist: case Land.Lantern:
                case Land.Petal: case Land.Leaf: return right?"lightstepR":"lightstep";
                case Land.Lawn: case Land.Garden: return right?"grassR":"grass";
                case Land.Ice: return right?"snowR":"snow";
                default: return right?"stepR":"step";
            }
        }
        void LandOn(Ledge p,float at)
        {
            if(p.kind==Land.Petal&&p.drop<0&&!book.assist)p.drop=0;
            float force=Sat(vy/770);
            y=at;knee=force;floor=p;
            if(force>.08f) {
                string shoe=Shoe(p);
                Sfx(shoe=="step"?"land":shoe,.088f+force*.164f,Range(seed,.912f,.963f));
                // A landing can cross the next stride mark almost immediately.
                // Let that impact ring out without a duplicate shoe tap.
                shoeDelay=.09f;
                Burst(x,at-3,(int)(force*12+3),index==4?Fleck.Drop:Fleck.Dust,level.glint,force*.66f);
            }
            vy=0;flapped=false;soaring=flying=false;
        }
        void WallClamp()
        {
            wall=null;float left=66;
            if(index==4&&x>1450&&x<2760&&storm)left=1350;
            x=Clamp(x,left,level.limit);
            foreach(var w in level.gates) {
                if((flags&w.need)==w.need)continue;
                if(x>w.x-158)wall=w;
                if(x>w.x-21){x=w.x-21;vx=Min(vx,0);}
                break;
            }
        }
        void CheckLetters()
        {
            for(int j=0;j<2;j++) {
                int n=index*2+j;if(book.HasPage(n))continue;
                V page=level.letters[j];
                if(Abs(page.x-x)>66||Abs(page.y-y+57)>87)continue;
                book.pages|=1<<n;picked=4.6f;recently=n;pickX=page.x;pickY=page.y;
                Burst(page.x,page.y,42,Fleck.Feather,Ink.Gold,1.15f);
                Sfx("page",.81f);SaveSpot(true);
            }
        }
        public void FindMark()
        {
            near=null;float best=9999;
            Mark note=level.NextNote(flags);
            foreach(var m in level.marks) {
                if(m.On(flags)||!m.Ready(flags))continue;
                float d=m.Distance(x,y);if(d>m.reach)continue;
                if(m==note){near=m;return;}
                if(d>best)continue;
                near=m;best=d;
            }
        }
        void CallSwallow()
        {
            bearing=level.NextMark(flags);
            if(bearing==null||bearing.Distance(x,y)<110)return;
            departure=(x,y-78);
            flight=2.18f;
        }
        void Resonance(Controls input,float dt)
        {
            bool action=input.Hit(Key.Sing|Key.Accept);
            if(near!=null&&near.kind==Sign.Together&&open)action=true;
            if(action) {
                echo=1.28f;echoX=x;echoY=y-74;
                if(near==null||near.end&&floor==null) {
                    if(freeSong<=0){freeSong=.66f;Sfx("echo",.54f);CallSwallow();}
                } else if(near.kind==Sign.Together&&!open)Say("把伞撑开，往他那边斜一点。");
                else if(near.order>0&&near!=level.NextNote(flags)) {
                    Sfx("hush",.49f);CallSwallow();Say("再听一次，先去亮着的那边。",2.5f);
                } else Activate(near);
            }
            foreach(var m in level.marks) {
                m.charge=ExpTo(m.charge,m==near?1:0,9.4f,dt);
                m.lit=ExpTo(m.lit,m.On(flags)?1:0,3.5f,dt);
            }
        }
        void Activate(Mark m)
        {
            flags|=m.bit;lastMark=m;vibe=2.8f;flight=0;
            if(m.kind==Sign.Bell){echo=0;face=1;}
            wx=m.x;wy=m.y-88;
            Sfx(m.end?"resolve":m.order>0?"tone"+m.order:m.kind==Sign.Dog?"puppy":
                m.kind==Sign.Signal?"arrival":m.kind==Sign.Bell?"temple":m.kind==Sign.Bird?"bird":"chord",
                m.kind==Sign.Dog?.53f:.8f);
            Burst(wx,wy,m.end?48:index==7||m.kind==Sign.Bell?17:33,index==5?Fleck.Petal:Fleck.Spark,level.glint,1.17f);
            if(m.end) {ending=.001f;face=1;vx=0;return;}
            if(m.order==3) { Say(index==1?"他一停，我就知道该我接了。":"听出来了，是天安千树那三个音。"); Sfx("chord",.57f); }
            else if(m.kind!=Sign.Bell)Speak(m);
            SaveSpot(true);
        }
    }
}
