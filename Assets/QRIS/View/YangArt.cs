using System.Collections.Generic;
using static Qris.Q;

namespace Qris
{
    public static partial class Art
    {
        static partial void AddYang(List<string> names)
        {
            names.AddRange(new[] {
                "InkYangRest", "InkYangGreeting", "InkYangTurn",
                "InkYangWalk", "InkYangStep", "InkYangRun", "InkYangBetween",
                "InkYangPup", "InkYangListen",
                "InkYangBow", "InkYangSupper", "InkYangRain", "InkYangOffer", "InkYangThermos",
                "InkYangLianTouch", "InkYangLianSky", "InkYangLianSupper",
                "InkYangLianFlowers", "InkYangLianReply",
                "InkYangFlat", "InkYangDining", "InkYangSparrow",
                "InkYangCamp", "InkYangPines", "InkYangSwallow", "InkYangTufts",
                "InkYangReelReach", "InkYangReelRest", "InkYangReelPivot", "InkYangReelLift",
                "InkYangReelGlide", "InkYangReelRun", "InkYangReelPass",
                "InkYangIce", "InkYangFloe", "InkYangWhale", "InkYangShoal", "InkYangGarden"
            });
        }
    }

    public sealed partial class Painter
    {
        // Ankle or seat registration in the same 418 by 470.5 units as LLQ.
        // Each exposure includes the complete body, clothes, hair and props.
        static Cel[] YangSheet(string name,params (int x,int y,float scale)[] anchors)
        {
            int image=Art.Id("InkYang"+name);
            var sheet=new Cel[anchors.Length];
            for(int i=0;i<anchors.Length;i++) {
                var a=anchors[i];
                sheet[i]=new Cel(image,i,a.x,a.y,a.scale);
            }
            return sheet;
        }

        static readonly Cel[] YangRest=YangSheet("Rest",
            (206,449,.275f),(206,449,.275f),(205,449,.275f),(204,449,.275f),
            (207,450,.274f),(206,450,.274f),(205,450,.273f),(213,450,.273f));
        static readonly Cel[] YangGreeting=YangSheet("Greeting",
            (207,454,.269f),(207,454,.269f),(207,454,.269f),(207,454,.269f),
            (207,454,.269f),(207,454,.269f),(207,454,.269f),(207,454,.269f));
        static readonly Cel[] YangTurn=YangSheet("Turn",
            (221,457,.269f),(211,455,.269f),(189,457,.269f),(192,456,.269f),
            (219,457,.267f),(211,457,.268f),(179,456,.27f),(146,456,.271f));
        static Cel[] YangCycle(Cel[] contact,Cel[] passing)
        {
            var cycle=new Cel[16];
            for(int j=0;j<8;j++) {
                cycle[2*j]=contact[j];cycle[2*j+1]=passing[j];
            }
            return cycle;
        }
        static readonly Cel[] YangWalk=YangCycle(YangSheet("Walk",
            (208,457,.274f),(201,453,.277f),(192,454,.279f),(185,454,.279f),
            (207,452,.278f),(202,451,.277f),(193,452,.279f),(186,451,.282f)),
            YangSheet("Step",
            (207,443,.274f),(203,444,.272f),(201,444,.276f),(200,444,.277f),
            (207,445,.274f),(203,445,.272f),(201,446,.276f),(200,446,.277f)));
        static readonly Cel[] YangRunKeys=YangSheet("Run",
            (197,438,.274f),(195,438,.272f),(195,440,.277f),(198,441,.277f),
            (201,438,.274f),(196,440,.269f),(198,441,.274f),(199,444,.277f));
        static readonly Cel[] YangRun=YangCycle(YangRunKeys,
            YangSheet("Between",
            (193,445,.263f),(193,445,.261f),(193,451,.268f),(192,448,.269f),
            (193,450,.26f),(194,450,.259f),(195,455,.265f),(196,452,.267f)));
        static readonly Cel[] YangBow=YangSheet("Bow",
            (204,451,.271f),(201,451,.271f),(194,451,.271f),(187,451,.271f),
            (189,453,.272f),(183,453,.272f),(176,454,.272f),(168,454,.272f));
        static readonly Cel[] YangRain=YangSheet("Rain",
            (184,447,.395f),(179,447,.395f),(167,447,.395f),(161,447,.395f),
            (184,440,.385f),(177,440,.385f),(167,440,.385f),(160,440,.385f));
        static readonly Cel[] YangSupper=YangSheet("Supper",
            (195,460,.259f),(168,459,.256f),(145,459,.253f),(156,459,.261f),
            (159,455,.248f),(147,455,.248f),(142,455,.248f),(139,455,.248f));
        static readonly Cel[] YangOffer=YangSheet("Offer",
            (206,459,.267f),(187,459,.267f),(177,459,.268f),(167,459,.269f),
            (218,452,.263f),(205,452,.263f),(189,452,.263f),(180,452,.263f));
        static readonly Cel[] YangThermos=YangSheet("Thermos",
            (203,452,.270f),(204,452,.270f),(203,452,.270f),(202,452,.270f),
            (197,453,.269f),(200,453,.269f),(199,453,.269f),(199,453,.269f));

        static readonly Cel[] LianTouch=YangSheet("LianTouch",
            (205,447,.273f),(193,447,.273f),(184,447,.273f),(172,448,.273f),
            (192,451,.271f),(182,451,.271f),(170,450,.271f),(161,451,.271f));
        static readonly Cel[] LianSky=YangSheet("LianSky",
            (207,459,.248f),(203,459,.248f),(208,461,.247f),(207,461,.247f),
            (206,463,.248f),(205,464,.248f),(204,464,.248f),(203,464,.248f));
        static readonly Cel[] LianSupper=YangSheet("LianSupper",
            (202,466,.241f),(175,466,.241f),(143,466,.241f),(149,466,.232f),
            (155,454,.228f),(151,454,.228f),(148,454,.228f),(148,454,.228f));
        static readonly Cel[] LianFlowers=YangSheet("LianFlowers",
            (203,458,.25f),(201,458,.25f),(199,458,.25f),(196,458,.25f),
            (206,459,.25f),(203,460,.25f),(199,459,.25f),(198,460,.25f));
        static readonly Cel[] LianReply=YangSheet("LianReply",
            (209,456,.255f),(204,456,.255f),(198,456,.255f),(200,456,.255f),
            (208,457,.255f),(183,457,.255f),(165,457,.255f),(164,457,.255f));

        // The actor reaches his mark before the first hand prop comes out.
        static float YangApproach(int chapter,float seconds)
        {
            float arrive=chapter==6?.58f:chapter==8?.97f:chapter==5?.98f:chapter==2?1.26f:1.39f;
            return Smooth(.045f,arrive,seconds);
        }
    }
}
