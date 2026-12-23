using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace Qris
{
    [DisallowMultipleComponent]
    public sealed class QRISPlayer : MonoBehaviour, IPort, IPostcard
    {
        [SerializeField] RawImage page;
        public RawImage PageSurface {get=>page;set=>page=value;}
        TravelerInput input;
        Canvas2D canvas;
        Painter brush;
        PaperRenderer paper;
        Soundstage sound;
        Game game;
        Bookmark file;
        float cursorAge;
        bool suspended,failed,closing;
        int windowWidth=1280,windowHeight=720;
        public Game Journey => game;

        void Awake()
        {
            page.GetComponent<AspectRatioFitter>().aspectRatio=16f/9;
            // A guest can start at the coast without opening the owner's
            // journal, its backup or the temporary file used for recovery.
            bool guest=Array.Exists(Environment.GetCommandLineArgs(),arg=>arg=="-qrisGuest");
            if(!guest)file=new Bookmark(Path.Combine(Application.persistentDataPath,Application.isEditor?"studio.dat":"journey.dat"));
            Application.targetFrameRate=60;
            input=new TravelerInput();
            canvas=new Canvas2D(ReadGlyphs());
            brush=new Painter(canvas);
            paper=new PaperRenderer(page);
            sound=new Soundstage(transform);
            game=new Game(this);
            if(file!=null&&(file.Recovered||failed))game.ReportSave(file.Recovered);
            Draw();
        }
        void Draw()
        {
            brush.Draw(game);
            paper.Present(canvas);
            paper.TurnPage(game,canvas);
        }
        void Update()
        {
            if(suspended||closing)return;
            float dt=Mathf.Min(Time.unscaledDeltaTime,.1f);
            Controls ctl=input.Read();
            if(ctl.pointer||ctl.Hit(Key.Click))cursorAge=0;
            else cursorAge+=dt;
            if(!Application.isEditor) {
                bool show=cursorAge<(game.screen==Page.Walk?1.6f:4.4f);
                if(Cursor.visible!=show)Cursor.visible=show;
            }
            game.Advance(ctl,dt);
            sound.Tick(game,dt);
            Draw();
        }
        void OnApplicationFocus(bool focus)
        {
            if(Application.isBatchMode||game==null||closing||suspended==!focus)return;
            suspended=!focus;input.Clear();
            if(focus)game.Wake();else {game.Blur();Draw();}
        }
        void OnApplicationQuit()
        {
            closing=true;game?.Preserve();
        }
        void OnDestroy()
        {
            if(!closing)game?.Preserve();
            input?.Dispose();paper?.Dispose();
            if(!Application.isEditor)Cursor.visible=true;
        }
        public string ReadGlyphs() => Resources.Load<TextAsset>("Glyphs").text;
        public string ReadSave()
        {
            try{return file?.Read()??"";}
            catch(Exception e){Report(e);return "";}
        }
        void Report(Exception e)
        {
            if(failed)return;
            failed=true;game?.ReportSave(false);
            Debug.LogWarning("QRIS could not access the local journal. "+e.Message);
        }
        public void WriteSave(string data)
        {
            try {
                file?.Put(data);
                failed=false;
            }catch(Exception e){Report(e);}
        }
        public bool SavePicture(Game frame)
        {
            if(frame.lens==null)return false;
            string temp=null;
            try {
                string path=Lens.NewPath(frame,Application.isEditor);
                brush.Draw(frame,true);
                var data=paper.Photograph(canvas);
                temp=path+".new";
                File.WriteAllBytes(temp,data);
                File.Move(temp,path);
                return true;
            }catch(Exception e) {
                Debug.LogWarning("QRIS could not save this picture. "+e.Message);
                if(temp!=null)try{File.Delete(temp);}catch(Exception){}
                return false;
            }
        }
        public void Music(string track,float gain,float seconds,bool loop) => sound.Music(track,gain,seconds,loop);
        public void Sound(string effect,float gain,float pan,float pitch) => sound.Sound(effect,gain,pan,pitch);
        public void Mix(float music,float effects) => sound.Mix(music,effects);
        public void Fullscreen()
        {
            if(Application.isEditor)return;
            if(Screen.fullScreen)Screen.SetResolution(windowWidth,windowHeight,FullScreenMode.Windowed);
            else {
                windowWidth=Screen.width;windowHeight=Screen.height;
                Screen.SetResolution(Display.main.systemWidth,Display.main.systemHeight,FullScreenMode.FullScreenWindow);
            }
        }
        public void Quit()
        {
            game.Preserve();
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
            #else
            Application.Quit();
            #endif
        }
    }
}
