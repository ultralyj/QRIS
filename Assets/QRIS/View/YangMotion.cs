using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        static readonly Cel[] PupListen=YangSheet("Listen",
            (216,448,.103f),(203,448,.103f),(193,448,.103f),(184,448,.103f),
            (183,393,.111f),(179,392,.112f),(184,390,.112f),(189,388,.112f));
        static readonly Cel[] PupRun=YangSheet("Pup",
            (206,363,.137f),(206,358,.136f),(211,360,.136f),(214,355,.132f),
            (204,365,.129f),(191,350,.135f),(187,356,.137f),(179,365,.137f));
        static readonly float[] PawStrike={0,16,4,-5,-3,-18};

        // Distance locks the contacts through bursts of acceleration and the
        // little jumps between hilltops. Sitting has its own independent clock.
        void PaintPup(float x,float y,int dir,float speed,float sit,bool holding=false)
        {
            float motion=Sat(Max(speed,1-sit));
            float clock=Wrap(t+.61f,6.4f);
            bool gallop=motion>.38f&&!holding;
            int k;
            if(holding)k=7;
            else if(gallop) k=Frame(Fract((dir*x+33)/108));
            else if(motion>.02f)k=motion<.12f?4:motion<.25f?5:6;
            else if(p!=null&&p.index==7&&x<2900&&p.level.marks[1].lit>.99f&&Abs(x-p.x)<173) {
                // Only play-bow after the two tails are safely aloft.
                float play=Bump(.22f,.92f,1.54f,2.32f,Wrap(t,3.9f));
                k=play<.1f?3:play<.3f?4:play<.5f?5:play<.8f?6:7;
            }
            else k=clock<.42f?2:clock<1.24f?3:clock<2.06f?2:
                clock<3.77f?0:clock<4.54f?1:clock<4.93f?0:clock<5.31f?1:0;
            var key=gallop?PupRun[k]:PupListen[k];
            d.Push(x,y,dir,1);
            if(gallop) {
                if(k>=1&&k<PawStrike.Length)Sole(p,x,y,dir,PawStrike[k],8);
            } else {
                Sole(p,x,y,dir,k>=5?-14:-6,k>=5?8:12);
                Sole(p,x,y,dir,9,k==7?13:8,.88f);
            }
            float bob=gallop?0:Sin(t*4.7f)*.014f+Sin(t*9.4f)*.004f;
            d.Push(0,0,1,1+bob,bob*.7f);
            if(gallop&&k>=6)YangWideStep(key,36);
            else PaintCel(key,Ink.White);
            d.Pop();d.Pop();
        }

        // The two longest strides share an off-centre gutter. Move the UV
        // boundary into the clear gap so both complete shoes or paws survive.
        void YangWideStep(Cel key,int extra)
        {
            float l=key.slot==6?0:-extra,r=key.slot==6?CellW-extra:CellW;
            d.Image(key.image,(l-key.x)*key.size,-key.y*key.size,
                (r-l)*key.size,CellH*key.size,(key.slot%4+l/CellW)*.25f,.5f,
                (key.slot%4+r/CellW)*.25f,1,Ink.White);
        }

        static readonly float[] ShelterSoles={-18,13,4,-14,-18,12,0,-16},
            WalkSoles={29,22,14,9,5,-4,-11,-19,26,22,6,9,-1,-4,30,-18},
            FastSoles={27,16,-2,-7,-32},YangPivotSoles={30,1,-6,0,0,5,-8,-29};

        // The pair can be several steps apart as they join. Sample the deck
        // at his own world position before either portrait is transformed.
        void ContactShadow(Passage a,float x,float y,float facing,float motion,float phase,float opacity)
        {
            if(a.floor==null||opacity<=0)return;
            d.Push(x,y,facing,1,0,opacity);
            if(motion<=0)Sole(a,x,y,facing,0,16);
            else if(motion<=.68f)YangContact(a,x,y,facing,YangStride(motion,phase));
            else {
                int k=Frame(Fract(phase/Turn+.0625f));
                Sole(a,x,y,facing,ShelterSoles[k],15);
                if(k%4==0)Sole(a,x,y,facing,k==0?19:23,10,.62f);
            }
            d.Pop();
        }

        void YangContact(Passage a,float x,float y,float side,Cel key)
        {
            int k=key.slot;
            if(key.image==YangWalk[0].image||key.image==YangWalk[1].image) {
                int step=k*2+(key.image==YangWalk[0].image?0:1);
                Sole(a,x,y,side,WalkSoles[step],16);
                if(step%8<2)Sole(a,x,y,side,step%8==0?-24:-20,10,.68f);
                if(step%8==7)Sole(a,x,y,side,29,13,.8f);
            } else if(key.image==YangRun[0].image||key.image==YangRun[1].image) {
                int step=k%4*2+(key.image==YangRun[0].image?0:1);
                if(step<FastSoles.Length)Sole(a,x,y,side,FastSoles[step],15);
            } else if(key.image==YangTurn[0].image) {
                Sole(a,x,y,side,YangPivotSoles[k],15);
            } else if(key.image==YangOffer[0].image&&k>0) {
                Sole(a,x,y,side,k<3?-5:-14,13);
                Sole(a,x,y,side,k<3?14:21,15,.77f);
            } else if(key.image==YangSupper[0].image) {
                Sole(a,x,y,side,4,16,Smooth(.72f,.43f,a.ending));
            } else Sole(a,x,y,side,4,17);
        }

        // The clock never restarts on a change of direction. Half a stride
        // separates the pair of feet and a few beats separate the two runners.
        static Cel YangStride(float run,float phase)
        {
            var cycle=run>.68f?YangRun:YangWalk;
            return cycle[Frame(Fract(phase/Turn+.5f/cycle.Length),cycle.Length)];
        }
        // The far hand in the front and three-quarter drawings hangs outside
        // the trouser silhouette. Keep the painted shirt, bag and free arm,
        // leaving that sleeve available for the hand holding hers.
        void RainYangPivot(bool front)
        {
            var cel=YangRest[front?7:6];
            float u=cel.slot%4*.25f;
            void Slice(float a,float b,float ra,float rb){
                V tl=cel.Point(0,a);
                int first=d.nVert;
                d.Image(cel.image,tl.x,tl.y,ra*cel.size,(b-a)*cel.size,u,.5f+a/(2*CellH),
                    u+ra/(4*CellW),.5f+b/(2*CellH),Ink.White);
                var v=d.vertices[first+2];
                d.vertices[first+2]=new Vertex(d.Project(cel.Point(rb,b)),
                    (u+rb/(4*CellW),.5f+b/(2*CellH)),v.tint);
            }
            if(front){
                Slice(0,171,CellW,CellW);
                Slice(171,241,249,253);
                Slice(241,265,253,249);
                Slice(265,282,249,251);
                Slice(282,CellH,CellW,CellW);
            }else{
                Slice(0,219,CellW,CellW);
                Slice(219,245,248,247);
                Slice(245,285,247,248);
                Slice(285,CellH,CellW,CellW);
            }
        }

        Cel YangWait(float x)
        {
            if(p!=null&&!p.together&&p.ending==0&&Abs(x-p.x)<408) {
                float wave=Wrap(t+.1f,9.3f);
                if(wave<1.55f) {
                    float start=Min(Smooth(408,287,Abs(x-p.x)),Bump(0,.5f,1.04f,1.55f,wave));
                    int q=Frame(start,6);
                    if(q==5&&wave>.49f&&wave<1.11f)
                        q=wave<.67f?5:wave<.81f?6:wave<.93f?7:wave<1.05f?6:5;
                    return YangGreeting[q];
                }
            }
            return YangRest[0];
        }

        void PaintYang(float x,float y,int face,float run,float phase,float opacity,float seconds,int chapter)
        {
            bool ending=seconds>0&&chapter>=0&&chapter!=7;
            bool approaching=ending&&(chapter==1||chapter==2||chapter==5||chapter==8);
            float progress=approaching?YangApproach(chapter,seconds):0;
            bool moving=approaching?progress>.025f&&progress<.972f:!ending&&run>.095f;
            int side=face;
            Cel key;
            if(approaching&&moving) {
                side=-1;
                key=YangStride(.5f,Turn*(progress*.91f+.75f));
            } else if(ending)key=YangScene(chapter,seconds,ref side);
            else if(moving)key=YangStride(run,phase);
            else key=YangWait(x);
            if(chapter==4&&!ending&&p!=null&&p.together&&p.floor!=null&&p.drape.turning) {
                // Share the direction clock with her umbrella, even when the
                // player releases a key or reverses mid-turn.
                side=(int)p.drape.turnFrom;
                int frame=Frame(p.drape.crossing);
                if(p.drape.turnSpeed>7.25f)frame=System.Math.Max(2,frame);
                if(Abs(p.vx)<43&&p.run<.28f)frame=System.Math.Min(5,frame);
                key=YangTurn[frame];
            } else if(chapter<0&&p!=null&&p.index==7&&p.ending>0) {
                float pass=Lerp(-90,p.x-s.Exit.x-90,Smooth(0,.48f,p.ending));
                if(pass>-67&&pass<137) {
                    side=-1;
                    key=pass<-25?YangRest[6]:YangTurn[pass<22?3:pass<82?4:pass<111?5:6];
                }
            }
            float wet=d.wet;d.wet=.34f;
            d.Push(x,y,side,1,0,opacity);
            if(p!=null&&!(chapter==4&&p.together&&p.floor==null))YangContact(p,x,y,side,key);
            if(s!=null&&s.Dark)d.Glow(0,-55,72,129,((Ink)0xffdc99).Alpha(.16f));
            float sway=Sin(t*1.79f+.42f)+.27f*Sin(t*3.29f+.6f);
            float breath=moving?0:ending?.25f:1;
            float lean=chapter==1?.0056f*Smooth(1.86f,2.2f,seconds):
                chapter==2?-.03f*side*Bump(2.02f,2.37f,2.74f,3.07f,seconds):0;
            d.Push(0,0,1,1+sway*.0044f*breath,sway*.0071f*breath+lean);
            if(key.image==YangTurn[0].image&&key.slot>=6)YangWideStep(key,59);
            else PaintCel(key,Ink.White);
            if(key.image==YangRest[0].image&&key.slot==0)YangBlink(key);
            if(key.image==YangSupper[0].image)YangSoup(key,false);
            if(key.image==YangOffer[0].image&&key.slot>=6)YangRing(key,seconds);
            if(key.image==YangThermos[0].image&&key.slot>=4)YangWarmth(key);
            d.Pop();d.Pop();d.wet=wet;
        }

        // One steady painting carries long waits. Only a fine upper lid and a
        // little reflected light from the silver watch move over its surface.
        void YangBlink(Cel key)
        {
            float shut=Bump(.01f,.085f,.14f,.213f,Wrap(t+1.38f,4.05f));
            if(shut>0) {
                V eye=key.Point(235,51);
                d.At(eye.x,eye.y,1,0,shut);
                d.Oval(0,0,1.1f,.65f,0xf2c4a4,12);
                d.Brush((-.93f,0),(-.46f,.45f),(.36f,.43f),(.94f,-.12f),
                    .12f,.44f,.11f,0x644038,0x764638,9);
                d.Pop();
            }
            float pulse=Bump(.1f,.36f,.41f,.96f,Wrap(t+.33f,7.39f));
            if(pulse>0) {
                V watch=key.Point(215,246);
                d.Glow(watch.x,watch.y,6,Cream.Alpha(.52f*pulse));
                Star(watch.x,watch.y,2.45f*pulse,Porcelain);
            }
        }
    }
}
