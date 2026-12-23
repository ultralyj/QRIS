using System;
using System.Collections.Generic;
using System.IO;

namespace Qris
{
    // TestRoute is an in-memory IPort. Its input helpers drive Passage.Step
    // at Game.Tick, including the approach to each non-bookmarkable floor.
    sealed partial class TestRoute
    {
        internal static int Footsteps()=>new TestRoute().FootfallChecks();

        int FootfallChecks()
        {
            var rows=new List<string>{"scene\tseconds\tsound\tgain\tpitch"};
            int clips=0,jumps=0;
            void Take(string scene,Land surface,string shoe,float duration=1.55f,Key key=Key.Right,bool hop=false)
            {
                void Walk(float seconds){for(int i=0;i<(int)(seconds/Dt);i++)Step(key);}
                Check(p.floor?.kind==surface,scene+" start");
                int begin=ticks,steps=0,impacts=0;
                bool airborne=false;
                float touchdown=-1;
                string heard=null,previousShoe=null;
                OnSound=(name,gain,pan,pitch)=>{
                    if(name.TrimEnd('R') is not ("wood" or "step" or "land" or "lightstep" or "grass" or "snow" or "slush"))return;
                    Check(heard==null&&gain>0&&pitch>0,scene+" invalid or doubled footfall");
                    heard=name;
                    rows.Add(FormattableString.Invariant($"{scene}\t{(ticks+1-begin)*Dt:F6}\t{name}\t{gain:R}\t{pitch:R}"));
                };
                OnStep=(walk,input,tick)=>{
                    if(walk.floor==null)Check(hop&&heard==null,scene+" lost footing or sounded in midair");
                    else {
                        Check(walk.floor.kind==surface,scene+" changed surface");
                        if(airborne){
                            Check(heard==(shoe=="step"?"land":shoe),scene+" missing or incorrect landing");
                            touchdown=walk.time;impacts++;
                        } else if(heard!=null){
                            Check(heard==shoe||heard==shoe+"R",scene+" expected "+shoe+", got "+heard);
                            Check(heard!=previousShoe,scene+" didn't alternate shoes");
                            previousShoe=heard;
                            Check(walk.vx!=0&&walk.time-touchdown>=.08f,scene+" stationary or repeated landing");
                            steps++;
                        }
                    }
                    airborne=walk.floor==null;heard=null;
                };
                if(hop){
                    // Take off just short of a stride mark. Continuing to run
                    // would cross it within 80 ms of landing without a guard.
                    Walk(.317f);Step(key|Key.Jump);
                    Check(airborne,scene+" failed to jump");
                    for(int j=0;j<180&&airborne;j++)Step(key);
                    Check(impacts==1,scene+" landing count");
                    jumps++;
                }
                Walk(duration);
                Wait(.15f);
                Check(p.vx==0&&steps>=(duration>=1?3:1),scene+" incomplete steps or stop");
                // A petal drops away shortly after landing. Stay still on
                // fixed surfaces and on the moving train for a full stride.
                if(surface!=Land.Petal)Wait(.45f);
                OnSound=null;OnStep=null;clips++;
            }

            From(0,0,250,670);Take("wood_pier",Land.Pier,"wood");
            From(0,1,1030,670);Take("light_bridge",Land.Beam,"lightstep",1.16f);
            From(2,0,250,670);Take("temple",Land.Causeway,"step");
            From(4,1,1310,626);Take("rain_station",Land.Rail,"slush",1.8f,Key.Right|Key.Umbrella);
            From(4,3,4680,626);Go(4960);Wait(1.15f);
            Check(p.inTransit&&p.train>0,"train did not depart");
            Take("train_cabin",Land.Train,"wood",1.08f);
            From(7,0,250,670);Take("meadow",Land.Lawn,"grass");
            From(8,0,250,646);Take("snow",Land.Ice,"snow");

            From(0,3,8260,670);Take("theatre",Land.Room,"wood",.74f);
            From(1,0,250,670);Take("garden",Land.Garden,"grass",.74f);
            From(3,0,250,670);Take("dry_station",Land.Rail,"step",.74f);
            From(0,1,3260,540);Take("lift",Land.Lift,"lightstep",.46f);
            From(3,3,5800,458);Take("leaf",Land.Leaf,"lightstep",.47f);
            From(4,1,2480,626);Jump(2500,2545,514);Take("rain_stair",Land.Lift,"slush",.43f);
            From(5,1,2590,221);Jump(2620,2910,353);Take("petal",Land.Petal,"lightstep",.46f);
            From(6,7,4300,263);Take("lantern",Land.Lantern,"lightstep",.47f);
            From(8,15,8920,233);Take("aurora",Land.Mist,"lightstep",.78f);

            From(0,0,250,670);Take("pier_jump",Land.Pier,"wood",.76f,hop:true);
            From(0,1,1030,670);Take("bridge_jump",Land.Beam,"lightstep",.39f,hop:true);
            From(2,0,250,670);Take("temple_jump",Land.Causeway,"step",.76f,hop:true);
            From(4,0,250,626);Take("rain_jump",Land.Rail,"slush",.76f,hop:true);
            From(7,0,250,670);Take("meadow_jump",Land.Lawn,"grass",.76f,hop:true);
            From(8,0,250,646);Take("snow_jump",Land.Ice,"snow",.76f,hop:true);

            Directory.CreateDirectory(".work/tests");
            File.WriteAllLines(".work/tests/steps.tsv",rows);
            Console.WriteLine($"PASS · {clips} footfall clips, {jumps} jumps, silent air and stops, no repeat within 80 ms · {rows.Count-1} events in .work/tests/steps.tsv");
            return 0;
        }
    }
}
