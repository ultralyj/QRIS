using System;
using static System.MathF;

namespace Qris
{
    // Run the whole game, including the transitions and credits. Only menus
    // and gameplay buttons are used from the first frame to the last.
    sealed partial class TestRoute
    {
        void Frame(Key key=Key.None)
        {
            var ctl=new Controls {held=key,tap=key&~held};
            game.Advance(ctl,Dt);held=key;
            OnFrame?.Invoke(game,ctl);
        }
        void Rest(float seconds)
        {
            int count=(int)Round(seconds/Dt);
            for(int i=0;i<count;i++)Frame();
        }
        void Screen(Page page)
        {
            int end=(int)(20/Dt);
            while(game.screen!=page&&end-->0)Frame();
            if(game.screen!=page)throw new Exception($"Wanted {page}, have {game.screen}");
        }
        void Tap(Key k) {Frame(k);Rest(.28f);}

        public void Journey(int rate=60,bool assist=false,bool guide=true)
        {
            PlayJourney(rate,assist,guide,true);
            Console.WriteLine($"PASS · title → nine chapters → 18 letters → table → three destinations → title · {rate} Hz · {game.elapsed:0.0} s");
        }

        void PlayJourney(int rate,bool assist,bool guide,bool collectLetters)
        {
            Dt=1f/rate;
            game=new Game(this);
            Rest(3);
            if(assist||!guide) {
                Tap(Key.Down);Tap(Key.Down);Tap(Key.Accept);
                Tap(Key.Down);Tap(Key.Down);
                if(assist)Tap(Key.Right);
                if(!guide){Tap(Key.Down);Tap(Key.Right);}
                Tap(Key.Back);Tap(Key.Up);Tap(Key.Up);
            }
            Assert(game.book.assist==assist&&game.book.guide==guide,"settings");
            Frame(Key.Accept);
            for(int i=0;i<9;i++) {
                Screen(Page.Walk);
                RunOne(i,assist,collectLetters);
                Screen(Page.Still);
                var b=Album.Read(saved);
                int pages=collectLetters?(1<<(2*i+2))-1:0;
                Check(b.unlocked==i+1&&b.stage==i+1&&b.pages==pages,"chapter save");
                if(b.stage<9) {
                    var first=new Stage(b.stage).Floor(b.x,b.y);
                    Check(first!=null&&first.Stable&&first.Top(b.x)==b.y,"bookmark between chapters must be on the next floor");
                }
            }
            Screen(Page.Table);Screen(Page.Map);Rest(3);
            for(int j=0;j<3;j++) {
                if(j==0)Tap(Key.Left);
                else if(j==2)Tap(Key.Right);
                Tap(Key.Accept);Screen(Page.Home);
                Check(game.chosen==j,$"expected destination {j}, visited {game.chosen}");
                Rest(4.8f);
                if(j==2)break;
                Tap(Key.Right);Tap(Key.Accept);Screen(Page.Map);Rest(1.5f);
            }
            Tap(Key.Accept);Screen(Page.Title);Rest(3);
            Album result=Album.Read(saved);
            Check(result.endings==7&&result.finished&&result.stage==9&&result.unlocked==9&&
                  result.Count==(collectLetters?18:0),"ending lost");
        }

        public static int Trip(string[] args)
        {
            if(args.Length>1&&args[1]=="matrix")return NarrativeMatrix();
            var route=new TestRoute {verbose=Array.IndexOf(args,"trace")>=0};
            route.Journey(args.Length<2?60:int.Parse(args[1]),Array.IndexOf(args,"easy")>=0);
            return 0;
        }
    }
}
