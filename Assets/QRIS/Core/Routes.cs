namespace Qris
{
    // The top of a platform is the same curve the player sees. Negative y is up.
    // Each passage is composed for the 1600 x 900 camera, including return routes.
    public sealed partial class Stage
    {
        void Tide()
        {
            Palette(0x162b3c,0x39637a,0x20878a,0xffac64,0x518297);
            water=798;
            P(-900,670,1920,Land.Pier);
            D(Feature.Beacon,-78,670,1.2f);D(Feature.Cycle,45,670);
            D(Feature.Arch,795,670,.95f,1);
            M(Sign.Chime,780,670,1,"那天想痛快地笑一场，我从临港赶去听脱口秀。");
            Lock(913,670,1,"去拱门下，取那张红色的票");
            P(1020,670,465,Land.Beam,0,1);P(1485,670,525,Land.Pier);
            P(2110,656,416,Land.Pier);P(2650,592,350,Land.Pier);
            P(3050,670,1040,Land.Pier);
            P(3250,540,182,Land.Lift);P(3030,422,158,Land.Lift);
            D(Feature.Crane,3660,670,.91f);
            M(Sign.Chime,3840,670,2,"后来才知道，他从嘉定赶来，看的也是这一场。");
            P(4090,630,325,Land.Beam,0,2);P(4520,565,300,Land.Beam,0,2);
            P(4950,545,330);P(5280,545,720,Land.Arch,125);
            D(Feature.Shelter,5640,607,.84f);
            P(6000,670,790,Land.Pier);
            D(Feature.TrainStop,6360,670,.85f);
            P(6260,548,185,Land.Lift);P(6520,436,196,Land.Lift);
            P(6930,624,270);P(7300,562,310);
            P(7610,562,560,Land.Arch,108);P(8170,670,1820,Land.Room);
            Pages(3110,348,6620,354);
            Lock(3980,670,2,"顺着吊钩，看看另一张票");
            End(Sign.Theatre,8880,670,3);
        }
        void Answer()
        {
            Palette(0x35283c,0x78526a,0xdf6264,0xf59c41,0xba797a);
            water=1400;
            P(-820,670,1820,Land.Garden);
            D(Feature.Maple,35,670,1.13f);
            P(1110,592,384,Land.Garden);
            P(1600,510,260,Land.Garden);
            P(1940,433,405,Land.Garden);
            P(2010,309,179,Land.Lift);P(1780,208,142,Land.Lift);
            D(Feature.Maple,2140,433,.72f);
            P(2460,515,320,Land.Garden);
            P(2850,615,1380,Land.Arch);
            Motif(3130,615,2,1,3,1,Sign.Note);
            D(Feature.Gate,3400,615,1,7);
            Lock(4100,615,7,"循着光点，依次回应三只铃");
            P(4230,615,470,Land.Beam,0,7);P(4700,615,410,Land.Garden);
            Slide(5190,560,242,0,-326,5.5f,Land.Lift);
            P(5530,287,630,Land.Garden);D(Feature.Maple,5670,287,.86f);
            Slide(6270,298,240,252,12,5.8f,Land.Lift,.5f);
            P(6840,300,510,Land.Garden);
            P(7040,175,176,Land.Lift);P(7290,65,171,Land.Lift);
            P(7450,380,332,Land.Garden);P(7880,450,380,Land.Garden);
            P(8360,524,2100,Land.Garden);
            D(Feature.Maple,8660,524,.92f); D(Feature.MoonDoor,9420,524,1);
            D(Feature.Maple,10140,524,1.3f);
            Pages(1850,132,7370,-13);
            End(Sign.Duet,9380,524,7);
        }
        void WestWind()
        {
            Palette(0x342439,0x904054,0xdd6745,0xffd18b,0xcf6551);
            water=835;
            // Wind can lift the two letters above the deck, but the whole
            // shoreline remains traversable on foot, including the main span.
            P(-1000,670,14200,Land.Causeway);
            M(Sign.Bell,764,670,1,"我先睁了眼，他的手还合着。");
            Lock(916,670,1,"在山门前，悄悄许个愿");
            Lift(2440,640,380,697,1);
            M(Sign.Mill,3220,670,2,"后来，车开上了东海大桥。");
            Lock(3380,670,2,"在风车下，听一听窗外的风");
            M(Sign.Mill,7500,670,4,"他往窗外一指，海面上全是金光。");
            Lock(7660,670,4,"让风把信托起来");
            Lift(8220,655,380,697,4);
            D(Feature.Camera,11560,670);
            Pages(2840,376,8620,376);
            End(Sign.Look,11650,670,7);
        }
        void Window()
        {
            Palette(0x253639,0x536450,0xd99b30,0xffb43e,0x84916d);
            water=1330;
            P(-1100,670,2530,Land.Rail);D(Feature.TrainStop,264,670);
            D(Feature.Cycle,657,670);
            P(1530,594,326,Land.Roof);P(1950,511,345,Land.Roof);
            P(2380,445,537,Land.Roof);
            D(Feature.Rooftop,2380,445,1,1);
            M(Sign.Lamp,2690,445,1,"以前见面要约个地方。现在，回家就行。");
            Lock(2840,445,1,"点亮第一扇窗");
            Slide(2980,468,255,375,-95,6.5f,Land.Lift,0,1);
            P(3690,393,700,Land.Roof);
            D(Feature.Maple,3960,393,.85f);
            P(3770,263,184,Land.Lift);P(3550,153,156,Land.Lift);
            P(4540,502,353,Land.Roof);
            P(4980,585,1160,Land.Garden);
            D(Feature.Maple,5100,585,1.2f);
            M(Sign.Bird,5600,585,2,"嘘，窗台上来了只圆滚滚的小鸟。");
            Lock(5750,585,2,"靠近树下的小鸟，轻轻回应");
            P(5790,458,200,Land.Leaf,0,2);
            P(5520,327,192,Land.Leaf,0,2);
            P(5750,215,230,Land.Leaf,0,2);
            P(6070,144,650,Land.Roof);
            D(Feature.Rooftop,6080,144,.92f,4);
            M(Sign.Lamp,6440,144,4,"我去答辩的时候，他送的花也在路上。");
            Lock(6590,144,4,"点亮屋顶的那扇窗");
            P(6270,20,200,Land.Lift);
            P(6660,327,260,Land.Leaf);
            P(6780,144,410,Land.Beam,55,4);
            P(7300,262,480,Land.Roof);
            P(7860,354,312,Land.Roof);P(8330,474,420,Land.Roof);
            P(8840,573,442,Land.Roof);
            P(9282,573,2240,Land.Room);
            D(Feature.Flat,10090,573,1); D(Feature.Maple,11000,573);
            Pages(3630,86,6365,-68);
            End(Sign.Dinner,9940,573,7);
        }
        void Rail()
        {
            Palette(0x112332,0x27506a,0x518c9e,0xffbc68,0x184059);
            const float floor=RailPlatformY,westDoor=4740,eastDoor=8070;
            water=805;
            // The station lips overlap the two open vestibules. Draw the car
            // behind both lips so the platform face meets the painted sill.
            RailCar=P(westDoor,floor,880,Land.Train,need:2);
            RailCar.move=MoveKind.Rail;RailCar.dx=eastDoor-westDoor-RailCar.w;
            D(Feature.Viaduct,(westDoor+eastDoor)/2,floor);

            P(-1000,floor,2900,Land.Rail);
            D(Feature.TrainStop,80,floor);D(Feature.Suitcase,481,floor);
            M(Sign.Umbrella,864,floor,1,"搬离罗山路，我回杭州上班，他留在上海读博。");
            Lock(1014,floor,1,"站台上还有一把伞");
            rain.Add(new Zone(1370,1090,-900,1300));
            P(1900,floor,930,Land.Rail);
            D(Feature.Shelter,2580,floor,1.02f);
            P(2530,floor-112,176,Land.Lift);P(2770,floor-227,155,Land.Lift);
            P(2830,floor,625,Land.Rail);
            rain.Add(new Zone(3060,660,-900,1300));
            P(3455,floor,westDoor+60-3455,Land.Rail);
            D(Feature.TrainStop,4310,floor,.88f,2);
            M(Sign.Signal,4470,floor,2,"这个周末换我去上海。");
            Lock(4620,floor,2,"在站台上呼唤列车");
            P(eastDoor-80,floor,9140-(eastDoor-80),Land.Rail);
            D(Feature.Shelter,8140,floor,.98f);
            D(Feature.TrainStop,9000,floor,.83f);
            P(8290,floor-135,172,Land.Lift);P(8540,floor-241,178,Land.Lift);
            P(9140,floor,700,Land.Rail);
            rain.Add(new Zone(8850,860,-900,1300));
            P(9840,floor,2280,Land.Rail);
            D(Feature.Shelter,10050,floor,1.13f);
            M(Sign.Together,10240,floor,4,"往里站一点。你的肩膀都湿了。");
            Lock(10390,floor,4,"在他身边撑开伞");
            rain.Add(new Zone(10600,945,-900,1300));
            P(12120,floor,1440,Land.Pier);
            D(Feature.Maple,12650,floor,1.2f);
            Pages(2850,floor-299,8620,floor-329);
            End(Sign.Hand,11970,floor,7);
        }
        void Corolla()
        {
            Palette(0x462f42,0x98525b,0xe45565,0xffa648,0xb98081);
            water=1330;
            P(-800,670,2310,Land.Arch);
            D(Feature.Blossoms,88,670,1.1f);D(Feature.Arch,685,670,1.1f,1);
            M(Sign.Flower,725,670,1,"到泉州，我也想试试簪花。");
            Lock(875,670,1,"拾起檐下的花");
            P(1640,435,440,Land.Garden);
            P(2240,221,450,Land.Arch);D(Feature.Blossoms,2350,221,.7f);
            P(2300,12,188,Land.Petal);
            P(2110,-152,180,Land.Lift);
            P(2880,353,320,Land.Petal);
            P(3480,391,880,Land.Arch);
            D(Feature.Arch,3970,391,1,2);
            M(Sign.Flower,3970,391,2,"又添了一朵。好不好看？");
            Lock(4120,391,2,"再簪一朵");
            P(4500,178,270,Land.Petal);P(4980,20,590,Land.Garden);
            D(Feature.Blossoms,5300,20,.95f);
            P(5780,163,270,Land.Petal);P(6240,370,500,Land.Arch);
            P(6620,163,195,Land.Lift);P(6320,-50,160,Land.Petal);
            P(6950,488,660,Land.Garden); D(Feature.Blossoms,7000,488,.78f);
            M(Sign.Flower,7350,488,4,"好了，我转过来给他看看。");
            Lock(7500,488,4,"第三朵就在花枝下");
            Slide(7730,350,242,129,-110,5,Land.Leaf,0,4);
            P(8210,285,261,Land.Petal);P(8810,370,280,Land.Petal);
            P(9470,530,2100,Land.Arch);
            D(Feature.MoonDoor,10270,530,1);D(Feature.Blossoms,10820,530,1.1f);
            Pages(2190,-226,6400,-125);
            End(Sign.Duet,10260,530,7);
        }
        void Lanterns()
        {
            Palette(0x1e1a35,0x4b3556,0xcd5d55,0xffbf64,0x5b507c);
            water=1270;
            P(-1030,670,2430,Land.Roof);
            D(Feature.Shrine,230,670,.88f);
            D(Feature.LanternString,990,670,.8f);
            P(1560,510,380,Land.Roof);
            Slide(2110,440,234,248,-99,5.8f,Land.Lantern);
            P(2700,380,1430,Land.Roof);
            Motif(3060,380,3,1,2,1,Sign.Lantern);
            D(Feature.Gate,3330,380,1,7);
            Lock(4030,380,7,"跟着亮起的灯，回应熟悉的三个音");
            P(3940,190,180,Land.Lantern);P(3650,-28,192,Land.Lantern);
            P(4290,263,200,Land.Lantern,0,7);
            Slide(4660,202,225,160,160,5.1f,Land.Lantern,.25f,7);
            P(5260,420,680,Land.Roof);
            D(Feature.LanternString,5500,420);
            P(6170,220,320,Land.Roof);D(Feature.Shrine,6320,220,.69f);
            M(Sign.Chime,6350,220,8,"走着走着，我开始想象以后的事。");
            Lock(6470,220,8,"让最后一排灯也亮起来");
            Slide(6640,200,206,265,-112,6.4f,Land.Lantern,.15f,8);
            P(7380,247,306,Land.Roof);
            P(7510,11,154,Land.Lantern);
            P(7750,-170,195,Land.Lantern);
            P(7920,397,360,Land.Roof);
            P(8620,540,2950,Land.Arch);
            D(Feature.LanternString,9050,540,1.25f);
            D(Feature.Tea,9520,540,.93f);
            D(Feature.Shrine,10400,540,.95f);
            Pages(3746,-104,7845,-242);
            End(Sign.Hand,9780,540,15);
        }
        void Swallow()
        {
            Palette(0x163c42,0x33796a,0x83bd5d,0xffb947,0x6fa798);
            water=1300;
            P(-1100,670,2620,Land.Lawn); D(Feature.Maple,66,670,1.28f);
            P(1520,670,660,Land.Lawn,-94);P(2180,576,710,Land.Lawn);
            D(Feature.Grass,1350,670);
            D(Feature.Dog,2150,583,1,1);
            M(Sign.Dog,2450,576,1,"把燕尾当玩具啦？小爪子，松一松。").reach=114;
            Lock(2574,576,1,"走到线轴旁，唤小狗过来");
            M(Sign.Kite,1980,605,2,"这次我拿线轴，你来托着它。",1);
            Lock(2860,576,2,"回头，拾起草地上的风筝");
            Lift(2970,437,100,975,2);
            P(3650,240,585,Land.Lawn);D(Feature.Grass,3980,240);
            P(3820,20,140,Land.Leaf);P(3560,-188,177,Land.Leaf);
            P(4570,450,961,Land.Lawn,110);D(Feature.Grass,4750,479);
            P(5531,560,732,Land.Lawn);
            M(Sign.Dog,5940,560,4,"它一头扎进蒲公英里。看，风来了！");
            D(Feature.Dog,5590,560,1,4);
            Lock(6090,560,4,"回头唤小狗去追蒲公英");
            Lift(6330,412,70,900,4);
            Lift(7010,390,-190,900,4);
            P(7560,-16,420,Land.Lawn);
            P(7750,-213,176,Land.Leaf);
            Lift(8200,335,-45,900,4);
            P(8850,262,357,Land.Lawn); D(Feature.Grass,8900,262);
            P(9800,576,2480,Land.Lawn);
            D(Feature.Maple,11350,576,1.36f); D(Feature.Grass,10400,576);
            Pages(3645,-261,7837,-295);
            End(Sign.Look,10570,576,7);
        }
        void North()
        {
            Palette(0x121f39,0x285578,0x65c4b5,0xffdc91,0x1e466c);
            water=696;abyss=1850;
            P(-930,startY,2280,Land.Ice);
            D(Feature.Pine,150,646,1.18f);
            M(Sign.Star,990,646,1,"等极光的时候，我想先下海看看。");
            Lock(1140,646,1,"在岸边呼唤星光");
            M(Sign.Star,2420,1180,2,"我在水下，捡到了一颗星星。").reach=188;
            D(Feature.Pine,3840,605,.74f);
            P(3470,605,980,Land.Ice);
            Lock(4380,605,2,"潜到第一片海的星光旁");
            M(Sign.Star,5170,928,4,"游近了才发现，身后也亮了起来。").reach=194;
            P(5720,558,541,Land.Ice);
            M(Sign.Star,6870,1280,8,"回头一看，刚才游过的地方还有一颗。").reach=198;
            Lock(7520,610,12,"还有星光留在水下");
            P(7690,614,590,Land.Ice);
            D(Feature.Pine,7780,614,.94f);
            Lift(8390,345,137,728,15);
            P(8900,233,356,Land.Mist,0,15);
            P(8950,2,196,Land.Mist,0,15);
            P(9730,598,2430,Land.Ice);
            D(Feature.Camp,10420,598);D(Feature.Pine,11330,598,1.25f);
            Pages(3160,1450,9050,-71);
            End(Sign.Look,10410,598,15);
        }
    }
}
