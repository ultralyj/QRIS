using System;

namespace Qris
{
    [Flags]
    public enum Key
    {
        None=0, Left=1, Right=2, Up=4, Down=8, Jump=16, Sing=32, Umbrella=64,
        Accept=128, Back=256, Book=512, Mute=1024, Full=2048, Click=4096, Reset=8192,
        Previous=16384, Next=32768, Pause=65536, Photo=131072
    }

    public struct Controls
    {
        public Key held, tap;
        public bool pad, pointer;
        public V mouse;
        public bool Has(Key k) => (held&k)!=0;
        public bool Hit(Key k) => (tap&k)!=0;
        public int Axis => (Has(Key.Right)?1:0)-(Has(Key.Left)?1:0);
        public void Consume() { tap=0; pointer=false; }
    }

    // Both front ends receive the same ordered geometry and cue events.
    public interface IPort
    {
        string ReadSave();
        void WriteSave(string data);
        void Fullscreen();
        void Quit();
        void Music(string track, float gain, float seconds, bool loop);
        void Sound(string effect, float gain, float pan, float pitch);
        void Mix(float music, float fx);
        string ReadGlyphs();
    }
    public interface IPostcard
    {
        // Only an explicit shutter press can initiate an export.
        bool SavePicture(Game frame);
    }
}
