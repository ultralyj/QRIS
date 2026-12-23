using System;

namespace Qris
{
    sealed partial class TestRoute
    {
        // The lines observed on the verified route, in playback order for each chapter.
        static readonly string[][] ExpectedCaptions={
            new[]{
                "那天想痛快地笑一场，我从临港赶去听脱口秀。",
                "单车留在临港，接下来换乘地铁。",
                "后来才知道，他从嘉定赶来，看的也是这一场。",
                "两趟车，开往同一个小剧场。"
            },
            new[]{
                "上次散场没聊完，这回约在苏州河边。",
                "他一停，我就知道该我接了。",
                "走到阳台，他忽然安静了。"
            },
            new[]{
                "我先睁了眼，他的手还合着。",
                "后来，车开上了东海大桥。",
                "我趴在车窗边，开始数风车。",
                "他往窗外一指，海面上全是金光。"
            },
            new[]{
                "二〇二四年六月，我们搬进了罗山路的小公寓。",
                "以前见面要约个地方。现在，回家就行。",
                "嘘，窗台上来了只圆滚滚的小鸟。",
                "我去答辩的时候，他送的花也在路上。",
                "窗子里亮着灯。今晚吃什么呢？"
            },
            new[]{
                "搬离罗山路，我回杭州上班，他留在上海读博。",
                "这个周末换我去上海。",
                "他来杭州时，也坐过这趟反方向的车。",
                "往里站一点。你的肩膀都湿了。"
            },
            new[]{
                "到泉州，我也想试试簪花。",
                "又添了一朵。好不好看？",
                "他举起了相机，我才想起来还没照镜子。",
                "好了，我转过来给他看看。"
            },
            new[]{
                "六月，我们飞到大阪，又去了京都。",
                "听出来了，是天安千树那三个音。",
                "走着走着，我开始想象以后的事。",
                "要是把未来也画进旅册，下一页会是什么？"
            },
            new[]{
                "要是有只小狗，春天就带它出来放风筝。",
                "把燕尾当玩具啦？小爪子，松一松。",
                "这次我拿线轴，你来托着它。",
                "它一头扎进蒲公英里。看，风来了！"
            },
            new[]{
                "等极光的时候，我想先下海看看。",
                "我在水下，捡到了一颗星星。",
                "游近了才发现，身后也亮了起来。",
                "这颗也捡到了。该上去找他了。",
                "等上了岸，就把这一路的星光指给他看。"
            }
        };

        void CheckNarrative(int rate,bool assist,bool guide,bool collectLetters)
        {
            var seen=new int[ExpectedCaptions.Length];
            string previous=null;
            OnFrame=(g,input)=>{
                if(!collectLetters&&g.book.pages!=0)
                    throw new Exception($"unexpected letter at {g.elapsed:0.00}s");

                var walk=g.walk;
                if(g.screen!=Page.Walk||walk.ending>0||walk.captionTime<=0) {
                    previous=null;
                    return;
                }
                string line=walk.caption;
                if(string.IsNullOrEmpty(line)||line==previous)return;
                previous=line;
                int chapter=walk.index;
                int index=seen[chapter];
                var expected=ExpectedCaptions[chapter];
                if(index>=expected.Length||line!=expected[index])
                    throw new Exception($"chapter {chapter+1}, line {index+1}: expected '{(index<expected.Length?expected[index]:"<end>")}', got '{line}'");
                seen[chapter]++;
            };
            PlayJourney(rate,assist,guide,collectLetters);
            for(int i=0;i<seen.Length;i++)
                Assert(seen[i]==ExpectedCaptions[i].Length,$"chapter {i+1}: heard {seen[i]}/{ExpectedCaptions[i].Length} captions");
        }

        public static int NarrativeMatrix()
        {
            int total=0,passed=0;
            var settings=new[]{false,true};
            foreach(int rate in new[]{24,30,45,60,75,90,120,144})
            foreach(bool assist in settings)
            foreach(bool guide in settings)
            foreach(bool collectLetters in settings) {
                total++;
                string label=$"{rate} Hz · assist={assist} · guide={guide} · letters={(collectLetters?18:0)}";
                try {
                    var route=new TestRoute {reportChapters=false};
                    route.CheckNarrative(rate,assist,guide,collectLetters);
                    passed++;
                    Console.WriteLine($"PASS · {label} · 37 captions · 3 endings · {route.game.elapsed:0.0} s");
                } catch(Exception ex) {
                    Console.WriteLine($"FAIL · {label} · {ex.Message}");
                }
            }
            Console.WriteLine($"Narrative journeys: {passed}/{total} passed");
            return total-passed;
        }
    }
}
