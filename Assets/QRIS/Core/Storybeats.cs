namespace Qris
{
    public sealed partial class Passage
    {
        // Optional letters add particulars. The journey itself has to make
        // sense even when the player follows only the light. A beat belongs
        // to a stretch of road, not a frame count or an invisible cutscene.
        readonly struct Beat
        {
            public readonly int at,until,need;
            public readonly string text;
            public Beat(int x,int last,string line,int mask=0)
            {at=x;until=last;text=line;need=mask;}
        }
        static readonly Beat[][] Voice={
            new[]{
                new Beat(2070,3040,"单车留在临港，接下来换乘地铁。",1),
                new Beat(5990,7290,"两趟车，开往同一个小剧场。",3)
            },
            new[]{
                new Beat(536,2120,"上次散场没聊完，这回约在苏州河边。"),
                new Beat(7670,8760,"走到阳台，他忽然安静了。",7)
            },
            new[]{new Beat(4760,6360,"我趴在车窗边，开始数风车。",3)},
            new[]{new Beat(476,1910,"二〇二四年六月，我们搬进了罗山路的小公寓。"),
                new Beat(7820,9170,"窗子里亮着灯。今晚吃什么呢？",7)},
            new[]{new Beat(5490,6920,"他来杭州时，也坐过这趟反方向的车。",3)},
            new[]{new Beat(5290,6620,"他举起了相机，我才想起来还没照镜子。",3)},
            new[]{
                new Beat(528,2280,"六月，我们飞到大阪，又去了京都。"),
                new Beat(8250,int.MaxValue,"要是把未来也画进旅册，下一页会是什么？",15)
            },
            new[]{new Beat(585,2004,"要是有只小狗，春天就带它出来放风筝。")},
            new[]{new Beat(8230,9340,"等上了岸，就把这一路的星光指给他看。",15)}
        };
        int told;
        string nextLine;
        public bool futureThought=>index==6&&caption==Voice[index][^1].text;
        void Speak(Mark m)
        {
            // The two deeper stars can be collected in either order.
            if(m.kind==Sign.Star&&flags==level.all) {
                Say("这颗也捡到了。该上去找他了。");
                return;
            }
            // A quick turn back to the spool can take less than a second.
            if(m.kind==Sign.Kite&&captionTime>0&&caption==level.marks[0].line) {
                nextLine=m.line;captionTime=System.Math.Min(captionTime,1.35f);
                return;
            }
            Say(m.line);
        }
        void StartStory()
        {
            var beats=Voice[index];
            for(int i=0;i<beats.Length;i++)if(x>beats[i].until)told|=1<<i;
            if(index==6&&x>=beats[^1].at)StoryStep();
        }
        void StoryStep()
        {
            if(ending>0||captionTime>0||respawn>0)return;
            if(nextLine!=null){Say(nextLine);nextLine=null;return;}
            if(wishTime>=1.12f&&wishTime<2.8f&&(told&256)==0) {
                told|=256;Say(lastMark.line);return;
            }
            var beats=Voice[index];
            for(int j=0;j<beats.Length;j++) {
                var b=beats[j];
                if((told&(1<<j))!=0||x<b.at||x>b.until||(b.need&flags)!=b.need)continue;
                told|=1<<j;Say(b.text,3.49f);return;
            }
        }
    }
}
