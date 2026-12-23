using System;
using System.Collections.Generic;
using System.IO;

namespace Qris
{
    // Use integer frame numbers for sound and picture alike. Frames start
    // at zero on entry to each screen. Traversal does not depend on recording.
    sealed class Performance : IDisposable
    {
        public const int Rate=60;
        public const string Folder=".work/film";
        readonly StreamWriter events,poses;
        readonly List<string> sounds=new List<string>();
        public Action<string,int,Game> Capture {get;set;}
        string shot="";
        int number;
        bool finished;
        public Performance()
        {
            Directory.CreateDirectory(Folder);
            events=File.CreateText(Folder+"/events.tsv");
            poses=File.CreateText(Folder+"/positions.tsv");
            events.WriteLine("screen\tframe\tsound\tgain\tpan\tpitch");
            poses.WriteLine("screen\tframe\tx\ty\tflags\tended\tjump\twater\twind\topen\ttrain\tstorm\tinput");
        }
        void Sound(string name,float gain,float pan,float pitch)
        {
            sounds.Add(FormattableString.Invariant($"{name}\t{gain:F4}\t{pan:F4}\t{pitch:F4}"));
        }
        void Present(Game game,Controls ctl)
        {
            if(finished)return;
            if(game.screen==Page.Map){finished=true;return;}
            string tag=game.screen==Page.Walk?"W"+game.walk.index:
                       game.screen==Page.Still?"S"+game.chapter:game.screen.ToString();
            if(shot!=tag) {shot=tag;number=0;}
            string prefix=tag+"\t"+number+"\t";
            foreach(string s in sounds)events.WriteLine(prefix+s);
            sounds.Clear();
            var p=game.walk;
            if(number%15==0&&game.screen==Page.Walk) {
                poses.WriteLine(prefix+FormattableString.Invariant(
                    $"{p.x:F1}\t{p.y:F1}\t{p.flags}\t{p.ending:F3}\t{p.air:F2}\t{p.wet:F2}\t{p.wind:F2}\t{p.umbrella:F2}\t{p.train:F2}\t{(p.storm?1:0)}\t{(int)ctl.held}"));
            }
            Capture?.Invoke(tag,number,game);
            number++;
        }
        public void Play()
        {
            var route=new TestRoute {OnSound=Sound,OnFrame=Present};
            route.Journey(Rate);
        }
        public void Dispose(){events.Dispose();poses.Dispose();}
    }
}
