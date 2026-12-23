using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int SwallowInk=Art.Id("InkYangSwallow");
        static readonly Cel[] ReelReach=YangSheet("ReelReach",
            (204,460,.243f),(181,460,.243f),(162,460,.243f),(153,459,.243f),
            (176,460,.243f),(181,461,.243f),(181,460,.243f),(193,460,.243f));
        static readonly Cel[] ReelRest=YangSheet("ReelRest",
            (207,455,.262f),(207,455,.262f),(207,455,.261f),(207,455,.26f),
            (207,456,.26f),(207,456,.26f),(207,456,.26f),(207,456,.26f));
        static readonly Cel[] ReelPivot=YangSheet("ReelPivot",
            (219,444,.259f),(212,450,.258f),(201,454,.255f),(207,453,.255f),
            (210,452,.254f),(200,453,.254f),(193,453,.254f),(187,452,.255f));
        static readonly Cel[] ReelLift=YangSheet("ReelLift",
            (218,412,.296f),(203,416,.296f),(189,423,.294f),(183,420,.295f),
            (213,406,.295f),(204,408,.294f),(193,408,.293f),(185,410,.287f));
        static readonly Cel[] ReelGlide=YangSheet("ReelGlide",
            (229,434,.292f),(224,434,.292f),(209,433,.292f),(204,433,.292f),
            (229,422,.292f),(224,422,.292f),(209,422,.292f),(204,422,.292f));
        static readonly Cel[] ReelRun=YangSheet("ReelRun",
            (227,429,.292f),(227,429,.292f),(226,430,.292f),(228,431,.292f),
            (227,430,.292f),(226,430,.292f),(227,433,.292f),(226,433,.292f));
        static readonly Cel[] ReelPass=YangSheet("ReelPass",
            (215,425,.294f),(201,424,.294f),(191,424,.294f),(185,425,.293f),
            (215,422,.282f),(200,421,.282f),(191,422,.282f),(183,422,.282f));

        // Hand-painted wooden reels. The red thread starts on the actual winding,
        // including the two front-facing pivot drawings, never on a generic hand.
        static readonly V[] ReachKnots={
            (348,442),(325,442),(306,442),(297,441),(315,398),(305,304),(282,226),(286,163)};
        static readonly V[] RestKnots={
            (274,262),(282,198),(282,159),(306,140),(315,109),(310,87),(300,67),(301,35)};
        static readonly V[] PivotKnots={
            (322,115),(288,114),(245,131),(210,134),(213,134),(150,130),(99,115),(69,121)};
        static readonly V[] LiftKnots={
            (318,158),(308,114),(296,84),(301,84),(320,94),(309,116),(301,131),(291,160)};
        static readonly V[] GlideKnots={
            (345,107),(342,107),(328,106),(328,105),(346,96),(341,97),(326,99),(326,96)};
        static readonly V[] StepKnots={
            (353,118),(353,123),(353,118),(354,118),
            (354,122),(353,124),(352,122),(353,120)};
        static readonly int[] StepCrowns={67,75,67,60,66,74,67,61};

        // The passing sheet has a shorter outstretched arm, smaller reel and
        // paler hair. Keep one set of upper-body drawings throughout the run.
        // Follow the midpoint between the winding and the crown on each pass.
        static int ReelStep(Passage a)=>(int)Floor(Fract(a.stride/Turn)*16+.5f)%16;
        static Cel RunningReel(int step,out V pin)
        {
            int q=step/2;
            Cel key=ReelRun[q];
            pin=StepKnots[q];
            if((step&1)==0)return key;
            int next=(q+1)%ReelRun.Length;
            V Midpoint(int i)=>ReelRun[i].Point((267+StepKnots[i].x)*.5f,
                (StepCrowns[i]+StepKnots[i].y)*.5f);
            V delta=Midpoint(next)-Midpoint(q);
            return new Cel(key.image,q,key.x-delta.x/(2*key.size),key.y-delta.y/(2*key.size),key.size);
        }

        // Matching rows of pleats below the sash. Register the skirt at the
        // waist and the sole independently, preserving all sixteen footfalls.
        static readonly (int upper,int lower,int left,int otherLeft)[] Pleats={
            (243,248,166,166),(247,239,155,156),(241,248,79,65),(242,251,107,82),
            (242,241,152,156),(247,229,159,156),(241,229,130,103),(242,236,149,116)
        };
        void ReelPassing(Cel upper)
        {
            int q=upper.slot;
            Cel pass=ReelPass[q];
            var seam=Pleats[q];
            float u=q%4*.25f,v=q/4*.5f;
            V waist=upper.Point(seam.left,seam.upper);
            float start=waist.x-seam.otherLeft*pass.size;
            float end=-pass.x*pass.size;
            float w=CellW*pass.size;
            float h=-waist.y*(CellH-seam.lower)/(pass.y-seam.lower);
            int first=d.nVert;
            d.Image(pass.image,start,waist.y,w,h,u,v+seam.lower/(CellH*2),u+.25f,v+.5f,0xfdfbfa);
            // Shift the lower edge so the painted sole meets the ankle peg.
            float shift=(end-start)*(CellH-seam.lower)/(pass.y-seam.lower);
            for(int k=2;k<4;k++) {
                var vert=d.vertices[first+k];
                V at=(start+shift+(k==2?w:0),waist.y+h);
                d.vertices[first+k]=new Vertex(d.Project(at),vert.uv,vert.tint);
            }
            V top=upper.Point(0,0);
            d.Image(upper.image,top.x,top.y,CellW*upper.size,waist.y-top.y,
                u,v,u+.25f,v+seam.upper/(CellH*2),Ink.White);
        }

        // Read the existing exponential mark envelope so reloading a bookmark
        // leaves the kite already aloft. Drawing never advances a second clock.
        static float MeadowAge(Mark mark)=>-Log(Max(.00001f,1-mark.lit))/3.5f;
        const float ReachStep=.094f;
        static float SpoolReach(Passage a)=>Smooth(0,3*ReachStep,MeadowAge(a.level.marks[0]));
        static bool Reaching(Passage a)
        {
            float age=MeadowAge(a.level.marks[0]);
            return (a.flags&3)==1&&age<8*ReachStep&&a.floor!=null&&Abs(a.vx)<15
                &&a.run<.13f&&!a.drape.turning&&a.drape.stopped>=age-.064f;
        }

        static V ReelPose(Passage a,out Cel pose,out float side,out float lean)
        {
            var motion=a.drape;
            side=a.face;lean=0;
            V pin;
            if(Reaching(a)) {
                int q=YangExposure(0,ReachStep,MeadowAge(a.level.marks[0]));
                pose=ReelReach[q];pin=ReachKnots[q];
            } else if(motion.turning&&a.floor!=null&&a.ending<=0) {
                side=motion.turnFrom;
                float f=motion.crossing;
                int q=Frame(f);
                if(f<.5f&&motion.turnSpeed>7.25f)q=System.Math.Max(2,q);
                if(f>=.5f&&Abs(a.vx)<43&&a.run<.28f)q=System.Math.Min(5,q);
                pose=ReelPivot[q];pin=PivotKnots[q];
            } else if(a.floor==null||motion.afterLanding<.076f) {
                int q=a.floor!=null?7:FlightCel(a).slot;
                bool glide=a.floor==null&&a.glide>.51f;
                pose=(glide?ReelGlide:ReelLift)[q];
                pin=(glide?GlideKnots:LiftKnots)[q];
            } else if(a.run>.12f||Abs(a.vx)>22) {
                pose=RunningReel(ReelStep(a),out pin);
            } else {
                float sec=MeadowAge(a.level.marks[1]);
                int q=(a.flags&2)==0?YangExposure(.42f,.135f,MeadowAge(a.level.marks[0]),2):
                    sec<1.2f?2+YangExposure(.02f,.113f,sec,5):sec<1.48f?6:5;
                pose=ReelRest[q];pin=RestKnots[q];
                lean=side*(.009f*Sin(a.time*2.07f)+.0035f*Sin(a.time*3.66f+.31f));
            }
            V pt=pose.Point(pin.x,pin.y);
            return (V)(a.x,a.y)+Rotate((pt.x*side,pt.y),lean);
        }

        bool KiteDrawing(Passage a,float opacity)
        {
            if((a.flags&1)==0||SpoolReach(a)<1&&!Reaching(a))return false;
            ReelPose(a,out var pose,out float side,out float lean);
            d.Push(a.x,a.y,side,1,lean,opacity);
            bool rest=pose.image==ReelRest[0].image;
            float now=a.book.quiet?0:a.time;
            float breeze=.53f+.21f*Sin(now*1.72f)+.13f*Sin(now*3.04f);
            if(rest) {
                // Use the same loose hair and trailing skirt strokes as LLQ's
                // usual idle. Keep them behind the painted sleeve and spool.
                d.Push(-pose.x*pose.size,-pose.y*pose.size,pose.size,pose.size);
                IdleHem(now,breeze);
                IdleWaves(now,breeze,false);
                d.Pop();
            }
            if(pose.image==ReelRun[0].image&&(ReelStep(a)&1)!=0)ReelPassing(pose);
            else PaintCel(pose,Ink.White);
            d.Pop();
            return true;
        }

        const float FoldedAngle=-.292f;
        static readonly V RestingBird=(1980,576),RestingSpool=(2450,570);
        static readonly Ink Scarlet=0xc83526,Coral=0xf16d42;
        void MeadowMarker(Mark a)
        {
            if(a.kind!=Sign.Kite&&(a.kind!=Sign.Dog||a.bit!=1))return;
            d.At(-a.x,-a.y);
            if(a.kind==Sign.Kite) {
                if(!a.On(p.flags))DrawSwallow(0);
            } else {
                float u=SpoolReach(p);
                if(u<1) {
                    V spool=SpoolPoint(u);
                    d.Wash(2450,576,19,2.1f,Shadow.Alpha(.53f*(1-u)),12);
                    d.At(spool.x,spool.y,1,-.52f*Bell(u));
                    YangProp(SwallowInk,0,627,627,1254,286,937,0,0,Lerp(.04f,.032f,u),Ink.White);
                    d.Pop();
                }
            }
            d.Pop();
        }
        V SpoolPoint(float u)
        {
            if(u<=0)return RestingSpool;
            V hand=ReelPose(p,out _,out _,out _);
            if(u>=1)return hand;
            if(Reaching(p))return Mix(RestingSpool,hand,u)+(V)(0,-2.1f*Bell(u));
            return Mix(RestingSpool,hand,u)+(V)(0,-26*Bell(u));
        }

        void FlySwallow()
        {
            float launch=Smooth(.035f,1.27f,MeadowAge(s.marks[1]));
            DrawSwallow(launch);
        }
        void DrawSwallow(float launch)
        {
            float run=Clamp(p.vx/Passage.RunSpeed,-1,1);
            float home=Smooth(0,1.52f,p.ending);
            float sway=Cos(1.46f*t+.18f*Sin(t*3.07f));
            float wind=Sin(t*2.14f);
            V held=SpoolPoint(SpoolReach(p));
            V flight=(p.x+Lerp(152,-141,home)-51*run+56*sway,
                p.y-276+26*wind-43*p.glide-25*Clamp(p.vy/600,-1,1));
            V bird=Mix(RestingBird,flight,launch)+(V)(73*Bell(launch),-57*Bell(launch));
            float tilt=Lerp(-1.05f,-.56f+.16f*sway+.079f*wind,launch);
            V port=bird;
            float span=port.x-held.x;
            float lift=Smooth(.04f,.59f,launch);
            bool tied=(p.flags&1)==0;
            if(tied) {
                d.Brush(port,(2081,598),(2104,582),(2184,573),1.32f,1.61f,1.43f,Scarlet,Coral,19);
                d.Brush((2184,573),(2280,570),(2360,576),held,1.43f,1.58f,1.19f,Coral,Scarlet,24);
            } else {
                float slack=1-lift;
                float wrist=Clamp((held.x-p.x)*2.8f,-46,46);
                V bow=(held.x+Lerp(span*.29f,wrist,lift),held.y+slack*Min(45,572-held.y)-69*lift);
                V pull=(port.x-.26f*span+lift*(9*wind-27),port.y+slack*Min(12,570-port.y)+lift*(103+23*sway));
                d.Brush(held,bow,pull,port,1.45f,1.19f,1.11f,Scarlet,Coral,42);
            }
            // Both painted views share the same bridle point. The two silk
            // tails remain tethered throughout the launch and the bank.
            float bank=Smooth(.01f,.47f,launch);
            for(int j=0;j<2;j++) {
                V folded=j==0?(1202,438):(1135,492);
                V raised=j==0?(399,551):(248,551);
                V ground=Rotate((folded-(V)(938,326))*.142f,FoldedAngle);
                V sky=Rotate((raised-(V)(325,283))*.142f,tilt);
                V root=bird+Mix(ground,sky,bank);
                float a=t*3.3f+j*1.83f;
                float pulse=Sin(a),b=Cos(.77f*a);
                float released=Smooth(.03f,.45f,MeadowAge(s.marks[0]));
                // One tail flutters by his nose, the other stays beneath the
                // forepaws until the first call. Both spring free together.
                V down=j==0?(2168,568+7*pulse):(2163,581);
                V high=bird+(V)(j==0?188+23*b:140+37*b,92+26*pulse+j*27-39*home);
                V tip=Mix(down+(V)(-9*released,(-23+7*pulse)*released),high,launch);
                V middle=Mix(root,tip,.54f)+(V)(7*bank,bank*14*b-5-(1-bank)*(6+5*pulse));
                V tangent=(29,bank*12*pulse-3);
                Ink ribbon=j==0?Scarlet:Coral;
                d.Brush(root,root+(V)(22,-3+28*bank),middle-tangent,middle,
                    2.41f,4.19f,3.08f,ribbon,Coral,18);
                d.Brush(middle,middle+tangent,tip+(V)(-32,pulse*12*released-3),tip,
                    3.08f,3.73f,.41f,Coral,ribbon.Alpha(.77f),19);
            }
            if(bank<1) {
                d.Wash(1986,603,47,5,Shadow.Alpha(.31f*(1-bank)),58);
                d.At(bird.x,bird.y,1,FoldedAngle,1-bank);
                YangProp(SwallowInk,627,0,1254,627,938,326,0,0,.142f,Ink.White);
                d.Pop();
            }
            if(bank>0) {
                d.At(bird.x,bird.y,1,tilt,bank);
                YangProp(SwallowInk,0,0,627,627,325,283,0,0,.142f,Ink.White);
                d.Pop();
            }
        }
    }
}
