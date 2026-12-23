using System;
using System.Globalization;

namespace Qris
{
    public sealed class Album
    {
        // Current bookmark is independent from the unlocked chapters and letters.
        // A visit from the album never overwrites the main journey.
        public int stage, unlocked, bells, pages, endings;
        public float x=250,y=670;
        public bool started, finished, mute, assist, guide=true, quiet;
        public int music=8, fx=8;
        public bool HasPage(int n) => (pages&(1<<n))!=0;
        public int Count
        {
            get { int k=0; for(int j=0;j<18;j++) if(HasPage(j))k++; return k; }
        }
        public string Encode() => string.Join("|","Q3",stage,unlocked,bells,pages,endings,(int)x,(int)y,
            started?1:0,finished?1:0,mute?1:0,assist?1:0,guide?1:0,quiet?1:0,music,fx);
        public static Album Read(string data) => TryRead(data,out var book)?book:new Album();
        public static bool TryRead(string data,out Album book)
        {
            book=null;
            if(string.IsNullOrEmpty(data))return false;
            var s=data.Trim().Split('|');
            if(s.Length!=16||s[0]!="Q3")return false;
            int[] v=new int[16];
            for(int i=1;i<16;i++) if(!int.TryParse(s[i],NumberStyles.Integer,CultureInfo.InvariantCulture,out v[i]))return false;
            if(v[1]<0||v[1]>9||v[2]<v[1]||v[2]>9||v[3]<0||v[3]>=1<<20||v[4]<0||v[4]>=1<<18||
               v[5]<0||v[5]>7||v[6]<0||v[6]>30000||v[7]<-2000||v[7]>2500)return false;
            for(int i=8;i<14;i++)if(v[i]<0||v[i]>1)return false;
            book=new Album {stage=v[1],unlocked=v[2],bells=v[3],pages=v[4],endings=v[5],x=v[6],y=v[7],
                started=v[8]==1,finished=v[9]==1,mute=v[10]==1,assist=v[11]==1,guide=v[12]==1,quiet=v[13]==1,
                music=Math.Max(0,Math.Min(10,v[14])),fx=Math.Max(0,Math.Min(10,v[15]))};
            return true;
        }
    }

    public readonly struct Entry
    {
        public readonly string title, first, second, third;
        public Entry(string title,string a,string b,string c=null) {this.title=title;first=a;second=b;third=c;}
    }
    // This data contains the printed text only. Nothing in it changes during play.
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class Story
    {
        public static readonly string[] Numbers={"一","二","三","四","五","六","七","八","九","终"};
        public static readonly string[] Names={"潮声","同频","风起","栖居","两城","花信","灯夜","纸鸢","别的海","下一站"};
        public static readonly string[] Places={"临港 · 嘉定","苏州河 · 天安千树","龙华寺 · 东海大桥","罗山路","杭州东 · 上海虹桥","泉州","关西 · 花见小路","想象中的春天","极光下的海","八十岁的餐桌"};
        public static readonly string[] Dates={"多年以前","后来","在一起以后","2024.06 — 2025.08","2025.08 —","一场雨里","2026.06","未来","未来","很久以后"};
        public static readonly string[] Tracks={"Tide","Answer","WestWind","Window","Rail","Corolla","Lantern","Swallow","North","Table"};
        // The addresses are written on the backs of the eighteen cards.
        public static readonly string[] Addresses={
            "临港","小剧场","天安千树","上海","龙华寺","扬州","罗山路","罗山路",
            "杭州 · 上海","杭州东 · 上海虹桥","泉州","雨里","大阪","花见小路",
            "未来的客厅","想象中的春天","极光下的海","未来的餐桌"
        };
        public static readonly string[] Clues={
            "蓝色票根前，踩上石阶，再往左上方跳。",
            "剧场前有个车站，从站旁的石阶往右上跳。",
            "三只铃前，树旁有两级石阶，信在左上方。",
            "横移石阶到了对岸，再向右上方跳两级。",
            "许愿后，走进第一道上升的风，按住跳向右移。",
            "回应第二架风车，进右边那道风，按住跳升高。",
            "第一扇窗亮后，踩上移动石阶，向高处折回。",
            "到屋顶那扇窗，向左上方的小石阶跳。",
            "过第一阵逆风，从雨棚左边向右上跳两级。",
            "下了车，先在雨棚旁往右上方跳两级。",
            "第一棵花树上，向左上方跳，空中再跳一次。",
            "第三朵花前，跳上右边石阶，再往左上跳。",
            "点亮三盏灯，从右边的高灯笼往左上跳。",
            "最后一排灯亮后，踩上移动灯笼，往右上跳。",
            "风筝升空后，上第一块高地，踩着叶子往左上跳。",
            "小狗扑进蒲公英后，借两道风上高地，再向上跳。",
            "在第一片海，过了水下星光，再往右下潜。",
            "水下星光都亮后，上岸借风，再向高处跳一次。"
        };
        public static readonly Entry[] Letters={
            new Entry("浅蓝单车","好多年前，我在临港骑着浅蓝的单车。","那天想听人讲点好笑的，就把车停在站旁。","他从嘉定出门，也去听那场脱口秀。"),
            new Entry("散场","他回嘉定，我回临港，车要往两头开。","我还有件好笑的事想讲给他听。","为这个，多坐一回车也好。"),
            new Entry("阳台","天安千树的阳台很宽。","我们俩偏偏只占了小小一块。","我记得那个吻，再近一点就要碰到眼镜了。"),
            new Entry("出门","We will go on.","出门前看见他在等，我就想，","两个字也行。走吧。"),
            new Entry("先睁眼的人","龙华寺檐下，我们合上眼。","我许好愿，悄悄看了他一眼。","他还合着手。我又把眼睛闭上了。"),
            new Entry("桥下的灯","后来在扬州，夜里去看瘦西湖。","我跟他停在桥上，看水里的那盏灯。","风一过，碎了。等一会儿，又圆了。"),
            new Entry("三块钱一个","罗山路公寓门口的烧饼，三块钱一个。","两个人的早上，六块钱。","这笔我到今天都还算得出来。"),
            new Entry("窗台","三月，窗台上来了一只圆滚滚的小鸟。","我在屋里，脚步都轻了。","它偏着头，把我也看了一会儿。"),
            new Entry("天气播报员","人在杭州，先看看上海晴不晴。","报给他听，还要他出门添衣。","听我播报的，就这么一个人。"),
            new Entry("两个车站","他在上海读博，我回杭州上班。","他来的票上，杭州东在后面。","我去的票上，它就跑到前面去了。"),
            new Entry("簪花","我在泉州簪了一圈花。","我一动，花也跟着我动。","这么好看，偏偏我得找面镜子。"),
            new Entry("伞沿","他把伞往花那边斜了斜。","我看看他，半个身子都在雨里。","这把伞，我得往回推一点。"),
            new Entry("飞往大阪","六月，我们坐飞机去大阪。","从机窗往下看，海好小。","东海大桥那回，怎么开都是海。"),
            new Entry("合照","花见小路的灯也照进了镜头。","我们俩照相，头会朝中间靠。","每回翻到合照，我就先看这里。"),
            new Entry("沙发","要是家里多只小狗，沙发可得留给人。","它要是也看中那个位子呢？","我猜当天晚上，我俩就坐在地毯上了。"),
            new Entry("风筝尾巴","要是松了手，纸燕还在脚边，","我就先看看它的尾巴。","小狗的爪子不松，再好的风也得等。"),
            new Entry("保温瓶","要是去等极光，他拿保温瓶，我带毯子。","一角压到他身下，一角压到我身下。","这回风可拿不走了吧。"),
            new Entry("歪星","等我们八十岁，我还想在桌上摊开地图。","手上那点辣油要是落进海里，","就请他在旁边画颗星，下次好找。")
        };
        public static readonly string[] EndA={
            "台上说到那一句，我俩同时笑出了声。",
            "在天安千树的阳台上，他说想和我在一起。",
            "车开上东海大桥，我数着窗外的风车。",
            "在罗山路，热气一上来，我的眼镜就白了。",
            "出站的时候，我一眼就认出了他。",
            "我抬头，头上的花先碰到了伞。",
            "如果有一天，他问我愿不愿意嫁给他。",
            "说好我拉线，他托着风筝。",
            "要是极光亮了，他还在拧瓶盖呢？"
        };
        public static readonly string[] EndB={
            "散了场，还没聊够。那就再约一次吧。",
            "我靠过去的时候，他也靠过来了。",
            "数到哪架来着？光看落日去了。",
            "不用找，辣油已经在我手边。",
            "我们各走了一段路，又挤进了同一把伞。",
            "他也抬了抬手，我又能看见他了。",
            "我想，我会先看见八十岁的我们。",
            "我一跑，身后就多了六只脚。",
            "离得这么近，我拿额头碰他一下就好。"
        };
    }
}
