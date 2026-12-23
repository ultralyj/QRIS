using System;
using System.IO;
using static System.MathF;
using static Qris.Q;

namespace Qris
{
    // A crop of the visible page, in paper coordinates. This never writes to
    // the character or follow camera and works on painted interludes as well.
    public sealed class Lens
    {
        static readonly float[] Focal={1,1.35f,1.75f,2.25f};
        static readonly string[] Words={"1.00","1.35","1.75","2.25"};
        static readonly V Centre=(800,450);
        readonly V subject;
        public V centre {get;private set;}=Centre;
        public float zoom {get;private set;}=1;
        public V Offset=>Centre-centre*zoom;
        public string Factor=>Words[index];
        public bool hidden;
        public float flash;
        int index;
        V target,pointer;
        bool dragging,panning;
        Key ignored;
        public Lens(Game game,Controls ctl)
        {
            var walk=game.walk;
            subject=game.screen==Page.Walk?walk.ToView(walk.x,walk.y-65):game.screen==Page.Letter?(1146,432):Centre;
            target=subject;
            // Holding a direction during a jump must not move the frame.
            ignored=ctl.held;
        }
        static V Bound(V v,float size)
        {
            V margin=Centre/size;
            return (Clamp(v.x,margin.x,1600-margin.x),Clamp(v.y,margin.y,900-margin.y));
        }
        public static int Button(V point)
        {
            if(Abs(point.y-62)>38)return -1;
            if(Abs(point.x-113)<100)return 0;
            if(Abs(point.x-511)<149)return 1;
            if(Abs(point.x-1107)<108)return 2;
            if(Abs(point.x-1424)<151)return 3;
            return -1;
        }
        public static string NewPath(Game game,bool preview)
        {
            string root;
            if(preview)root=Path.GetFullPath(".work/tests/photos");
            else {
                string photos=Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                if(string.IsNullOrEmpty(photos)) {
                    string home=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                    if(string.IsNullOrEmpty(home))throw new DirectoryNotFoundException("No home folder");
                    photos=Path.Combine(home,"Pictures");
                }
                root=Path.Combine(photos,"QRIS");
            }
            int chapter=game.screen==Page.Walk?game.walk.index:
                game.screen==Page.Home||game.screen==Page.Table?9:game.chapter;
            Directory.CreateDirectory(root);
            string subject=game.screen==Page.Letter?Story.Letters[game.letter].title:Story.Names[chapter];
            string name=$"QRIS-{subject}-{DateTime.Now:yyyyMMdd-HHmmss-fff}";
            string file=Path.Combine(root,name+".png");
            int next=1;
            while(File.Exists(file))file=Path.Combine(root,name+"-"+next++ +".png");
            return file;
        }
        public bool Step(Controls input,int button,float dt,bool still)
        {
            ignored&=input.held;
            flash=Max(0,flash-dt);
            if(input.Hit(Key.Book)||button==2)hidden=!hidden;
            int before=index;
            if(input.Hit(Key.Jump|Key.Next)||button==1)index=(index+1)%Focal.Length;
            if(input.Hit(Key.Previous))index=(index+Focal.Length-1)%Focal.Length;
            if(input.Hit(Key.Reset)||index==0&&before!=0) {
                index=0;target=subject;panning=dragging=false;
            }
            if(input.Hit(Key.Click)&&button<0) {
                if(hidden){hidden=false;return false;}
                dragging=true;pointer=input.mouse;
            }
            dragging&=input.Has(Key.Click);
            Key movement=(input.held&~ignored)|input.tap;
            int dx=((movement&Key.Right)!=0?1:0)-((movement&Key.Left)!=0?1:0);
            int dy=((movement&Key.Down)!=0?1:0)-((movement&Key.Up)!=0?1:0);
            V pan=new V(dx,dy).Unit*(dt*420);
            if(dragging) {
                pan+=pointer-input.mouse;
                pointer=input.mouse;
            }
            if(pan.Length>0) {
                if(index==0)index=1;
                if(!panning) {panning=true;target=Bound(subject,Focal[index]);}
                target=Bound(target+pan/Focal[index],Focal[index]);
            }
            float approach=still||dragging?1:1-Exp(-14*dt);
            zoom=Lerp(zoom,Focal[index],approach);
            if(Abs(zoom-Focal[index])<.0001f)zoom=Focal[index];
            V end=Bound(target,Focal[index]);
            centre=Bound(Mix(centre,end,approach),zoom);
            if(zoom==Focal[index]&&(centre-end).Length<.04f)centre=end;
            return index!=before;
        }
    }
}
