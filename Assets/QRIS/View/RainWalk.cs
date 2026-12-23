using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        readonly struct RainPose
        {
            public readonly Cel picture;
            public readonly V grip,hand;
            public RainPose(int image,int frame,float x,float y,float scale,V upper,V lower)
            {
                picture=new Cel(image,frame,x,y,scale);
                grip=picture.Point(upper.x,upper.y);
                hand=picture.Point(lower.x,lower.y);
            }
        }

        static readonly RainPose[] InTheWind={
            new RainPose(Art.Gust,0,224,442,.276f,(278,132),(292,168)),
            new RainPose(Art.Gust,1,212,443,.276f,(265,132),(280,166)),
            new RainPose(Art.Gust,2,202,443,.276f,(257,132),(272,168)),
            new RainPose(Art.Gust,3,191,443,.276f,(246,132),(262,168)),
            new RainPose(Art.Gust,4,221,429,.282f,(302,137),(309,170)),
            new RainPose(Art.Gust,5,210,427,.282f,(295,137),(300,170)),
            new RainPose(Art.Gust,6,201,431,.282f,(292,137),(294,170)),
            new RainPose(Art.Gust,7,190,448,.272f,(281,135),(288,170))
        };

        static readonly int RainSheet=Art.Id("InkRainWalk");
        static readonly RainPose[] UnderTheRain={
            new RainPose(RainSheet,0,221,424,.292f,(307,140),(309,167)),
            new RainPose(RainSheet,1,212,428,.292f,(301,145),(304,173)),
            new RainPose(RainSheet,2,199,430,.286f,(290,140),(293,168)),
            new RainPose(RainSheet,3,189,429,.284f,(283,137),(285,165)),
            new RainPose(RainSheet,4,221,417,.286f,(312,129),(314,157)),
            new RainPose(RainSheet,5,211,420,.286f,(305,133),(309,161)),
            new RainPose(RainSheet,6,199,422,.281f,(296,128),(299,156)),
            new RainPose(RainSheet,7,189,420,.281f,(289,128),(293,156))
        };
        static readonly int RainPivot=Art.Id("InkRainTurn");
        static readonly RainPose[] TurningInRain={
            new RainPose(RainPivot,0,219,447,.254f,(305,119),(305,154)),
            new RainPose(RainPivot,1,212,453,.251f,(269,121),(271,156)),
            new RainPose(RainPivot,2,201,453,.250f,(242,121),(244,156)),
            new RainPose(RainPivot,3,207,452,.250f,(208,121),(210,156)),
            new RainPose(RainPivot,4,210,452,.246f,(210,117),(211,153)),
            new RainPose(RainPivot,5,200,453,.246f,(145,111),(145,149)),
            new RainPose(RainPivot,6,193,454,.248f,(120,116),(119,151)),
            new RainPose(RainPivot,7,187,451,.252f,(93,122),(93,157))
        };

        // As she puts her front foot down he has already brought his back
        // foot underneath his hip. Hold the passing pose for both halves of
        // her footfall. The clock is distance, so the timing survives a stop.
        static (int hers,int his) JoinedStep(float stride)
        {
            int tick=Frame(Fract(stride/Turn+1.5f/32),32);
            int i=tick%16,side=tick/16*4;
            int hers=i<3?0:i<8?1:i<13?2:3;
            int his=i<3?6:i<6?7:i<10?0:i<13?1:2;
            return (hers+side,(his+side)%8);
        }

        static RainPose RainDrawing(Passage a,out float side)
        {
            bool turn=a.drape.turning && a.floor!=null;
            side=turn?a.drape.turnFrom:a.face;
            if(turn)return TurningInRain[Frame(a.drape.crossing)];
            if(a.floor==null)return InTheWind[4+Frame((a.vy+790)/1570,4)];
            if(a.ending<=0&&(a.run>.105f||Abs(a.vx)>19))
                return UnderTheRain[a.together?JoinedStep(a.stride).hers:Frame(Fract(a.stride/Turn+.0625f))];
            float clock=a.book.quiet?0:a.time;
            float gust=.49f+.18f*Sin(clock*1.89f)+.053f*Sin(clock*3.14f)+(a.storm?.12f:0);
            return InTheWind[Frame(gust,4)];
        }

        static V Reflected(V pt,float side)=>(pt.x*side,pt.y);

        static float RainSlope(Passage a)=>a.storm?.63f:.37f;
        static float ShelterJoin(Passage a)=>!a.together?0:
            a.lastMark?.kind==Sign.Together?Smooth(2.8f,2.18f,a.vibe):1;
        // Pass the shaft between their faces. When walking into the wind
        // she reaches forward. In the other direction she tucks her wrist in.
        static V RainGrip(Passage a,RainPose pose,float side,float pair)
        {
            if(pair<=0||pose.picture.image!=RainSheet)return pose.grip;
            float y=pose.grip.y-(side<0?1.3f:.4f);
            float reach=27.2f-side*RainSlope(a)*(98+y);
            float x=pose.grip.x+Clamp(reach-pose.grip.x,-3.1f,6.8f);
            // On a return trip the umbrella closes in the carriage. Her
            // free hand can settle against his upper arm without losing him.
            V goal=Mix((pose.grip.x+7,pose.grip.y+2),(x,y),Smooth(.02f,.74f,a.umbrella));
            return Mix(pose.grip,goal,pair);
        }
        static V RainStaff(Passage a,float pair)
        {
            // Wind is in the world frame. Only the painted hand reflects in a turn.
            // The low rim is on the right. Raise the shaft through the turn
            // to leave clearance for the hair streaming out behind her.
            float left=Smooth(.25f,-1,a.drape.direction);
            float rise=Lerp(53+21*left,69+14*left,pair)+a.drape.billow*1.8f;
            float open=Smooth(.02f,.94f,a.umbrella);
            rise=Lerp(43,rise,open);
            return (RainSlope(a)*rise,-rise);
        }
        void RainParasol(Passage a,V grip,float pair)
        {
            if(a.umbrella<=.02f)return;
            ParasolAt(grip,grip+RainStaff(a,pair),a.umbrella,pair,a.storm?1:.64f,
                a.book.quiet?0:a.time);
        }

        void RainWalk(Passage a,float opacity)
        {
            var pose=RainDrawing(a,out float side);
            d.At(a.x,a.y,opacity:opacity);
            RainParasol(a,Reflected(pose.grip,side),0);
            d.Push(sx:side);
            if(pose.picture.image==Art.Gust&&pose.picture.slot>0&&pose.picture.slot<4)
                RainBreeze(a.book.quiet?0:a.time);
            PaintCel(pose.picture,Ink.White);
            d.Pop();d.Pop();
        }

        // Index the two performers by the same footfall. He looks back into
        // the wind and has one hand under her elbow, the other at her wrist.
        // All eight exposures are complete watercolours including his hands.
        static readonly Cel[] BesideHer=YangSheet("Shelter",
            (227,454,.263f),(227,454,.263f),(227,454,.263f),(227,452,.263f),
            (227,452,.263f),(227,454,.263f),(227,453,.263f),(227,453,.263f));
        static readonly Cel[] SteadyHer=YangSheet("Steady",
            (224,457,.262f),(224,457,.262f),(222,457,.262f),(221,458,.262f),
            (230,458,.262f),(226,458,.262f),(226,457,.262f),(222,458,.262f));
        // Local seat of the curled fingers on the watch hand. On the last
        // four poses both hands close around hers and lift together.
        static readonly V CatchPalm=(184,191);
        static readonly V[] RestPalm={
            (181,195),(179,195),(170,201),(149,204),
            (121,187),(123,181),(124,163),(120,163)
        };

        void RainPair(Passage a,float opacity)
        {
            var hers=RainDrawing(a,out float side);
            float join=ShelterJoin(a);
            float direction=a.drape.direction;
            bool turn=a.drape.turning&&a.floor!=null;
            bool stride=a.ending<=0&&!turn&&(a.run>.105f||Abs(a.vx)>19);
            bool step=stride||a.floor==null;
            float sign=turn?(direction<0?-1:1):side;
            int phase=a.floor==null?(a.vy<0?2:6):JoinedStep(a.stride).his;
            float end=a.ending;
            int posture=end<.12f?0:end<.28f?1:end<.43f?2:end<.62f?3:
                end<.89f?4:end<1.21f?5:end<1.92f?6:7;
            Cel his=step?BesideHer[phase]:SteadyHer[posture];
            V peg=step?CatchPalm:RestPalm[posture];
            V palm=his.Point(peg.x,peg.y);
            float clock=a.book.quiet?0:a.time;
            float breath=step?0:.0036f*Sin(clock*2.18f);
            // Keep the feet planted while her hands move from waist to chest.
            // He closes the last few inches as they come to a stop.
            float pause=40.3f+3.9f*Smooth(.07f,.99f,end);
            float apart=step?46.1f:Lerp(pause,43.2f,Smooth(0,.12f,a.run));
            float offset=turn?direction*Lerp(36,44,Smooth(.66f,1,Abs(direction))):apart*sign;
            float dx=Lerp(10272-a.x,offset,join);
            float dy=0;
            if(a.floor!=null&&a.floor.Contains(a.x+dx))
                dy=a.floor.Top(a.x+dx)-a.floor.Top(a.x);
            V here=(dx,dy);
            V hand=Reflected(hers.hand,side);
            bool pivot=turn&&Abs(direction)<.8f;
            float distance=Abs(10272-a.x-offset);
            bool approach=join<1&&distance*(1-join)>2.5f;
            float facing=dx>0?-1:1,arrival=distance*join*Turn/156;
            bool entering=approach&&join>=.04f&&distance*(1-join)>23;
            ContactShadow(a,a.x+dx,a.y+dy,entering?facing:sign,entering?.54f:stride?1:0,
                entering?arrival:phase*Turn/8,opacity);
            d.At(a.x,a.y,opacity:opacity);
            V grip=RainGrip(a,hers,side,join),lift=grip-hers.grip;
            RainParasol(a,Reflected(grip,side),join);
            if(approach) {
                // Walk in from the shelter facing her. Keep the free arm until
                // the gap is small enough that the painted hands can meet.
                d.Push(dx,dy,join<.04f||entering?facing:-facing);
                if(join<.04f)PaintCel(YangRest[0],Ink.White);
                else if(entering)PaintCel(YangStride(.54f,arrival),Ink.White);
                else PaintCel(SteadyHer[3],Ink.White);
                d.Pop();
                d.Push(sx:side);RainSleeve(hers,default,lift);d.Pop();
            } else if(pivot) {
                // During the exchange of sides their hands pass in front of
                // his shirt. Anchor the elbow to the open cuff, not the bag.
                bool front=Abs(direction)<.33f;
                float look=front?-a.drape.turnFrom:sign;
                d.Push(dx,dy,look);RainYangPivot(front);d.Pop();
                V sleeve=here+(V)(front?13*look:-5.9f*sign,-77.8f);
                V lower=new V(2.4f*direction,4.1f)*Smooth(.32f,.8f,Abs(direction));
                RainArm(sleeve,hand+lower,sign);
                d.Push(sx:side);RainSleeve(hers,Reflected(lower,side));d.Pop();
            } else {
                // The shoes stay on the deck. The cuff and fingers follow the
                // rise of his shoulders, independently of the umbrella grip.
                d.Push(dx,dy,sign,1+breath);
                if(step)Cradle(his);
                else PaintCel(his,Ink.White);
                d.Pop();
                V clasp=here+new V(sign*palm.x,palm.y*(1+breath));
                d.Push(sx:side);RainSleeve(hers,Reflected(clasp-hand,side),lift);d.Pop();

                // Her fingers slip between the thumb and the curled fingers.
                // Repaint only the nearer rim of the very same two palms.
                d.Push(dx,dy,sign,1+breath);
                FrontFingers(his,peg.x-18,peg.y+2,39,15);
                if(step) {
                    d.Push(CradleShift.x,CradleShift.y);
                    FrontFingers(his,81,202,39,19);
                    d.Pop();
                }
                d.Pop();
            }
            d.Pop();
        }

        // Keep the arm behind the sleeve until the fingertips turn upwards
        // around its lower edge. His watch hand stays at its painted position.
        static readonly V CradleShift=(1.7f,4.8f);
        static readonly float[] ArmAcross={0,122,164,CellW},ArmDown={0,135,189,224,272,CellH};
        void Cradle(Cel cel)
        {
            for(int j=0;j<ArmDown.Length-1;j++)
                for(int i=0;i<ArmAcross.Length-1;i++) {
                    float l=ArmAcross[i],r=ArmAcross[i+1],t=ArmDown[j],b=ArmDown[j+1];
                    var v=cel.Point(l,t);
                    int start=d.nVert;
                    d.Image(cel.image,v.x,v.y,(r-l)*cel.size,(b-t)*cel.size,
                        (cel.slot%4+l/CellW)*.25f,(cel.slot/4+t/CellH)*.5f,
                        (cel.slot%4+r/CellW)*.25f,(cel.slot/4+b/CellH)*.5f,Ink.White);
                    Lower(start,l,t);Lower(start+1,r,t);Lower(start+2,r,b);Lower(start+3,l,b);
                }
            void Lower(int i,float u,float v) {
                if(u>122||v<189||v>224)return;
                var p=d.vertices[i];
                d.vertices[i]=new Vertex(d.Project(cel.Point(u,v)+CradleShift),p.uv,p.tint);
            }
        }

        void FrontFingers(Cel cel,float x,float y,float w,float h)
        {
            V top=cel.Point(x,y);
            float u=(cel.slot%4+x/CellW)*.25f,v=(cel.slot/4+y/CellH)*.5f;
            d.Image(cel.image,top.x,top.y,w*cel.size,h*cel.size,
                u,v,u+w/(4*CellW),v+h/(2*CellH),Ink.White);
        }

        // Pin the two small cuffs separately, leaving the head, hair, hem
        // and feet fixed. The drawing has clear space above the high hand.
        static readonly float[] CuffColumns={-29,-20,-11,-5,0,5,11,20,29};
        void RainSleeve(RainPose pose,V offset,V lift=default)
        {
            if(offset.Length+lift.Length<.01f){PaintCel(pose.picture,Ink.White);return;}
            Cel cel=pose.picture;
            V palm=pose.hand,grip=pose.grip;
            V top=cel.Point(0,0),bottom=cel.Point(CellW,CellH);
            float u=cel.slot%4*.25f,v=cel.slot/4*.5f;
            // In the first and last turn drawings the hand is closer to the
            // edge than the sleeve is wide. End on the original cell border.
            int lo=0,hi=CuffColumns.Length+1;
            while(lo<CuffColumns.Length&&palm.x+CuffColumns[lo]<=top.x)lo++;
            while(hi>1&&palm.x+CuffColumns[hi-2]>=bottom.x)hi--;
            float X(int i)=>i==lo?top.x:i==hi?bottom.x:palm.x+CuffColumns[i-1];
            System.ReadOnlySpan<float> rows=stackalloc float[]{top.y,grip.y-6,grip.y-3,
                grip.y,grip.y+2.5f,palm.y-2.5f,palm.y,palm.y+3,palm.y+9,palm.y+17,palm.y+26,bottom.y};
            for(int j=0;j<rows.Length-1;j++){
                float y=rows[j],b=rows[j+1];
                for(int i=lo;i<hi;i++){
                    float x=X(i),r=X(i+1);
                    int first=d.nVert;
                    d.Image(cel.image,x,y,r-x,b-y,u+(x/cel.size+cel.x)/(4*CellW),
                        v+(y/cel.size+cel.y)/(2*CellH),u+(r/cel.size+cel.x)/(4*CellW),
                        v+(b/cel.size+cel.y)/(2*CellH),Ink.White);
                    Pin(first,x,y);Pin(first+1,r,y);Pin(first+2,r,b);Pin(first+3,x,b);
                }
            }
            void Pin(int i,float x,float y){
                if(x==top.x||x==bottom.x)return;
                float blend=Smooth(grip.y+2.5f,palm.y-2.5f,y);
                V move=Mix(lift*Smooth(grip.x-10,grip.x-3,x),offset,blend);
                float strength=Smooth(29,5,Abs(x-palm.x))*Smooth(grip.y-6,grip.y-3,y)*
                    Smooth(palm.y+26,palm.y+3,y);
                var vertex=d.vertices[i];
                d.vertices[i]=new Vertex(d.Project(new V(x,y)+move*strength),vertex.uv,vertex.tint);
            }
        }

        void RainArm(V cuff,V palm,float side)
        {
            V span=palm-cuff;
            float length=Max(.01f,span.Length);
            V axis=span/length;
            // The short sleeve hides the first part of his upper arm.
            float upper=9,fore=17;
            float along=Clamp((upper*upper-fore*fore+length*length)/(2*length),-upper,upper);
            float bend=Sqrt(Max(0,upper*upper-along*along));
            V elbow=cuff+axis*along-axis.Perp*(side*bend);
            V wrist=Mix(elbow,palm,.83f);
            Ink skin=0xd29a75,shade=0xb78060,light=0xe5af87;
            d.Brush(cuff,Mix(cuff,elbow,.35f),elbow,elbow,5.5f,5.25f,4.5f,
                skin,shade,8);
            d.Dot(elbow.x,elbow.y,2.2f,shade,12);
            d.Brush(elbow,Mix(elbow,wrist,.27f),wrist,palm,4.6f,4.5f,2.8f,shade,skin,10);
            V glint=(0,-.48f);
            d.Brush(elbow+glint,Mix(elbow,wrist,.28f)+glint,wrist+glint,palm,
                2.7f,3.0f,1.9f,skin,light,10);
            // Carry the ink wash from his painted bare arm through the bend.
            // A strip inside the far sleeve has no shirt, bag or background.
            ArmWash(cuff,elbow,5.1f,4.2f,253,265,180,253,266,203);
            ArmWash(elbow,wrist,4.2f,2.7f,255,267,206,256,266,242);
            d.Dot(palm.x,palm.y,2.2f,skin,13);
        }

        void ArmWash(V a,V b,float wa,float wb,int left,int right,int y,int lowerLeft,int lowerRight,int lowerY)
        {
            V span=b-a;
            float height=span.Length;
            if(height<.1f)return;
            d.At(a.x,a.y,1,Atan2(-span.x,span.y));
            int first=d.nVert;
            float v=.5f+lowerY/(2*CellH);
            d.Image(YangRest[7].image,-wa*.5f,0,wa,height,.75f+left/(4*CellW),
                .5f+y/(2*CellH),.75f+right/(4*CellW),v,Ink.White);
            var tint=d.vertices[first].tint;
            d.vertices[first+2]=new Vertex(d.Project((wb*.5f,height)),(.75f+lowerRight/(4*CellW),v),tint);
            d.vertices[first+3]=new Vertex(d.Project((-wb*.5f,height)),(.75f+lowerLeft/(4*CellW),v),tint);
            d.Pop();
        }

        void RainBreeze(float clock)
        {
            float flow=Sin(clock*2.3f),tip=Sin(clock*3.1f-.6f);
            d.Brush((-3,-95),(-13,-77),(-29,-84+4*flow),(-47+5*flow,-67+6*tip),
                .47f,5.1f,.21f,Hair,Hair.Alpha(.36f),19);
            d.Brush((-5,-89),(-16,-66),(-33,-78-4*flow),(-52,-68+7*tip),
                .44f,2.54f,.04f,Shadow.Alpha(.7f),Shadow.Alpha(.41f),18);
            d.Brush((-4,-64),(-18,-62),(-29,-69-2*flow),(-39,-58+5*tip),
                1.18f,1.42f,.2f,Vermilion,Vermilion.Alpha(.66f),15);
        }
    }
}
