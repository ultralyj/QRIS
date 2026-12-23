using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Runtime.InteropServices;
using System.Collections.Generic;

namespace Qris
{
    sealed partial class Player : IPort, IPostcard
    {
        const string Lib="Paper";
        [DllImport(Lib)] static extern int qr_start(string path,byte[] noise,int width,int height);
        [DllImport(Lib)] static extern int qr_texture(int id,string name);
        [DllImport(Lib)] static extern unsafe void qr_draw(Vertex* v,int vc,int* i,int ic,Batch* b,int count,float* look,string save);
        [DllImport(Lib)] static extern int qr_poll(out Pad pad);
        [DllImport(Lib)] static extern void qr_fullscreen();
        [DllImport(Lib)] static extern void qr_close();
        [DllImport(Lib)] static extern void qr_sound(string name,float gain,float pan,float pitch);
        [DllImport(Lib)] static extern void qr_music(string name,float gain,float seconds,int loop);
        [DllImport(Lib)] static extern void qr_audio(float dt,int pause);
        [DllImport(Lib)] static extern void qr_mix(float music,float fx);
        [StructLayout(LayoutKind.Sequential)]
        struct Pad
        {
            public int held,tap,active,pad,pointer;
            public float x,y;
            public Controls Controls => new Controls { held=(Key)held,tap=(Key)tap,mouse=(x,y),pad=pad!=0,pointer=pointer!=0 };
        }
        readonly string res, savePath;
        readonly bool off,memoryOnly;
        bool quit;
        string sandboxSave="";
        readonly bool[] loaded=new bool[Art.Names.Length];
        internal readonly Canvas2D c;

        // Keep the two-argument entry point used by offscreen art probes.
        public Player(int width,int height):this(width,height,false) { }

        public Player(int width,int height,bool playtest)
        {
            string root=AppContext.BaseDirectory;
            res=Environment.GetEnvironmentVariable("QRIS_RESOURCES")??Path.GetFullPath(Path.Combine(root,"../Resources"));
            savePath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Library","Application Support","QRIS","journey.dat");
            off=width>0;
            memoryOnly=off||playtest;
            // Let a playtester revisit any chapter without borrowing a real
            // bookmark, changing the player's settings or collecting letters.
            if(playtest)sandboxSave=new Album{unlocked=9}.Encode();
            if (qr_start(res,Pigment.Bake(),width,height)==0) throw new Exception("The drawing surface was not created.");
            c=new Canvas2D(ReadGlyphs());
            Load(0);Load(1);
        }
        void Load(int id)
        {
            if (loaded[id])return;
            if(qr_texture(id,Art.Names[id])==0)throw new InvalidDataException(Art.Names[id]);
            loaded[id]=true;
        }
        unsafe void Draw(string path=null)
        {
            c.Finish();
            for(int j=0;j<c.nBatch;j++) if(c.batches[j].count>0) Load(c.batches[j].image);
            float* p=stackalloc float[16]{c.time,c.colour,c.light,c.vignette,
                c.waterInk.R/255f,c.waterInk.G/255f,c.waterInk.B/255f,c.water,
                c.centre.x,c.centre.y,c.dissolve,c.travel,c.source.x,c.source.y,c.ripple,c.strength};
            fixed(Vertex* v=c.vertices) fixed(Batch* b=c.batches) fixed(int* i=c.indices)
                qr_draw(v,c.nVert,i,c.nIndex,b,c.nBatch,p,path);
        }
        public string ReadSave()
        {
            if(memoryOnly) return sandboxSave;
            try { return File.Exists(savePath)?File.ReadAllText(savePath):""; }
            catch(IOException) { return ""; }
        }
        public void WriteSave(string data)
        {
            if(memoryOnly) {sandboxSave=data;return;}
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(savePath));
                File.WriteAllText(savePath+".tmp",data);
                File.Move(savePath+".tmp",savePath,true);
            } catch(Exception e) {Console.Error.WriteLine("QRIS: "+e.Message);}
        }
        public bool SavePicture(Game frame)
        {
            try {
                string path=Lens.NewPath(frame,off);
                new Painter(c).Draw(frame,true);
                Draw(path);
                return File.Exists(path)&&new FileInfo(path).Length>128;
            }catch(Exception e){Console.Error.WriteLine(e.Message);return false;}
        }
        public void Fullscreen() { if(!off)qr_fullscreen(); }
        public void Quit() { quit=true; }
        public void Music(string track,float gain,float seconds,bool loop) { if(!off)qr_music(track,gain,seconds,loop?1:0); }
        public void Mix(float music,float fx) { if(!off)qr_mix(music,fx); }
        public void Sound(string effect,float gain,float pan,float pitch) { if(!off)qr_sound(effect,gain,pan,pitch); }
        public string ReadGlyphs() => File.ReadAllText(Path.Combine(res,"Glyphs.txt"));
        static int Main(string[] args)
        {
            try {
                bool playtest=args.Length>0&&args[0]=="--playtest";
                if(!playtest&&args.Length>0&&args[0].StartsWith("--"))return Review(args);
                var p=new Player(0,0,playtest);
                return p.Loop();
            }catch(Exception e) {Console.Error.WriteLine(e);return 1;}
        }
    }
}
