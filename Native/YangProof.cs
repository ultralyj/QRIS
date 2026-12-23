// Offscreen drawing boards. No Game, save, Unity scene or gameplay clock is used.
using System;
using static System.MathF;
using static Qris.Q;
namespace Qris
{
    partial class Player
    {
        const string YangDir=".work/lyj/";
        partial void YangProof(string[] args)
        {
            System.IO.Directory.CreateDirectory(YangDir);
            if(args.Length>1&&args[1]=="journey") { YangJourney(Array.IndexOf(args,"guide")>0);return; }
            if(args.Length>1 && args[1]=="blocking") {
                YangBlock(false);YangBlock(true);return;
            }
            var brush=new Painter(c);
            int[] chapters={1,2,3,5,6,8};
            Passage State(int ch,float sec) {
                var a=new Passage(ch,new Album(),this,true);
                a.flags=a.level.all;
                var end=a.level.Exit;
                a.x=ch==7?end.x+322:end.x-28;
                a.y=end.y;a.floor=a.level.Floor(a.x,a.y);
                a.time=10+sec;a.ending=sec;a.colour=1;
                foreach(var mark in a.level.marks)mark.lit=1;
                foreach(var land in a.level.ledges)land.Update(a.time,0,a.flags,1,true);
                a.zoom=ch==3?2.4f:ch==7?1.7f:2.9f;
                a.camX=ch==3?end.x+121:ch==7?a.x-110:end.x;
                a.camY=a.y-79;
                if(ch==4){a.umbrella=1;a.beside=49;}
                if(ch==7){a.vx=211;a.run=.9f;a.stride=sec*Turn*1.25f;}
                a.drape.Settle(a);return a;
            }
            if(args.Length>1&&args[1]=="trail") {
                void Plate(string name,int chapter,float x,float y,int flags,float speed=0,float age=4,
                    float focus=0,float zoom=1.86f,float ending=0,float glide=0) {
                    var a=State(chapter,ending);
                    a.flags=ending>0?flags|a.level.Exit.bit:flags;
                    a.x=x;a.y=y;a.vx=speed;a.run=Sat(Abs(speed)/Passage.RunSpeed);
                    a.face=speed<0?-1:1;
                    a.zoom=zoom;a.camX=focus==0?x:focus;a.camY=y-131;
                    a.stride=Turn*Fract(x/169);a.time=10+age;
                    foreach(var mark in a.level.marks)
                        mark.lit=mark.On(a.flags)?1-Exp(-3.5f*(mark==a.level.marks[flags<2?0:flags<4?1:2]?age:9)):0;
                    a.floor=a.level.Floor(x,y);a.glide=glide;
                    a.drape.Settle(a);a.drape.stopped=speed==0?age+.25f:0;
                    c.Begin(a.time);brush.Scene(a);Draw(YangDir+name+".png");
                }
                Plate("paw",7,2326,576,0,focus:2219);
                Plate("reach",7,2415,576,1,age:.31f,focus:2240);
                Plate("call",7,2452,576,1,age:.5f,focus:2225);
                Plate("return",7,2209,576,1,-315);
                Plate("rise",7,1980,605,3,age:.39f);
                Plate("fly",7,1980,605,3,age:1.45f);
                Plate("rush",7,2579,576,3,337);
                Plate("leave",7,2970,513,3,240);
                Plate("arrive",7,4170,240,3,320,focus:4460,zoom:1.22f);
                Plate("waiting",7,5940,560,3,focus:5980);
                Plate("pounce",7,5940,560,7,age:.82f,focus:6010);
                Plate("scatter",7,5940,560,7,age:1.29f,focus:6064);
                Plate("breeze",7,6016,560,7,focus:6164,zoom:1.29f);
                Plate("glide",7,6394,313,7,300,zoom:1.14f,glide:.99f);
                Plate("last",7,9717,507,7,296,glide:.89f);
                Plate("firstice",8,364,646,0,focus:492,zoom:1.19f);
                Plate("snow",8,3674,605,3,focus:3891,zoom:1.15f);
                Plate("aurora",8,10382,598,15,focus:10528,zoom:1.42f,ending:3.4f);
                return;
            }
            if(args.Length>1&&args[1]=="stages") {
                for(int ch=1;ch<=8;ch++) {
                    float sec=ch==8?1.89f:ch==3?3.1f:ch==6?3.46f:2.33f;
                    var a=State(ch,sec);c.Begin(a.time);brush.Scene(a);
                    Draw(YangDir+"scene"+ch+".png");
                }
                return;
            }
            if(args.Length>1&&args[1]=="motion") {
                foreach(float speed in new[]{.43f,1}) {
                    c.Begin(0);c.Cover(0xfff7e9);c.vignette=0;
                    for(int j=0;j<16;j++) {
                        float x=94+(j%8)*200,y=327+(j/8)*443;
                        c.At(x,y,2.05f);
                        brush.YangExposureTest(j,speed);c.Pop();
                    }
                    Draw(YangDir+(speed<1?"steps":"strides")+".png");
                }
                return;
            }
            if(args.Length>1&&args[1]=="follow") {
                var a=State(4,0);
                c.Begin(0);c.Cover(0xfff7e9);c.vignette=0;
                for(int j=0;j<8;j++) {
                    c.At(95+j*200,350,1.81f);
                    brush.YangFollow(a,j,false);c.Pop();
                    c.At(95+j*200-(j==7?21:0),789,1.81f);
                    brush.YangFollow(a,j,true);c.Pop();
                }
                Draw(YangDir+"follow.png");
                var chase=State(7,0);
                c.Begin(0);c.Cover(0xddeddf);c.vignette=0;
                for(int j=0;j<10;j++) {
                    float sec=.02f+j*.37f;
                    chase.ending=sec;chase.time=10+sec;
                    chase.vx=211*(1-Exp(-4.7f*sec));
                    chase.run=.88f*(1-Exp(-5*sec));
                    float travel=211*sec-chase.vx/4.7f;
                    chase.x=chase.level.Exit.x-167+travel;
                    chase.stride=travel*Turn/169;
                    c.At(400+800*(j%2),141+180*(j/2),1.03f);
                    c.At(-chase.x,-chase.y);
                    brush.YangRelay(chase);c.Pop();c.Pop();
                }
                Draw(YangDir+"relay.png");
                return;
            }
            if(args.Length>1&&args[1]=="reel") {
                var a=State(7,0);
                foreach(string name in new[]{"reeling","returning","reversing","reaching"}) {
                    c.Begin(0);c.Cover(0xfff7e9);c.vignette=0;
                    for(int j=0;j<16;j++) {
                        float x=98+(j%8)*200,y=359+(j/8)*441;
                        bool reach=name=="reaching",pivot=name=="reversing";
                        a.x=2415;a.y=576;a.floor=a.level.Floor(a.x,a.y);
                        a.run=reach?0:1;a.face=name=="returning"||pivot&&j<8?-1:1;
                        a.vx=Passage.RunSpeed*a.run*a.face;
                        a.stride=j*Turn/16;
                        a.flags=reach?1:3;
                        a.level.marks[0].lit=reach?1-Exp(-3.5f*(j+.5f)*.094f):1;
                        a.drape.Settle(a);a.drape.stopped=5;
                        if(pivot) {
                            a.drape.turnFrom=-a.face;
                            a.drape.direction=(1-2*(j%8+.5f)/8)*a.drape.turnFrom;
                            a.drape.turnSpeed=6.28f;
                        }
                        c.At(x,y,1.78f);
                        c.At(-a.x,-a.y);
                        brush.ReelBoard(a);
                        c.Pop();c.Pop();
                    }
                    Draw(YangDir+name+".png");
                }
                return;
            }
            if(args.Length>1&&args[1]=="scan") {
                int count=0;
                for(int ch=1;ch<=8;ch++) {
                    var a=State(ch,0);
                    for(int k=0;k<=258;k++) {
                        a.ending=k/60f;a.time=10+a.ending;
                        c.Begin(a.time);brush.YangBoard(a,false);c.Finish();
                        for(int i=0;i<c.nVert;i++) {
                            V pt=c.vertices[i].p;
                            if(!float.IsFinite(pt.x+pt.y))throw new InvalidOperationException("Bad vertex");
                        }
                        count++;
                    }
                }
                Console.WriteLine($"Passed {count} chapter exposures.");
                brush.MeadowProof(State(7,0));
                brush.ReelProof(State(7,0));
                return;
            }
            foreach(int frame in new[]{85,113,139,187,222}) {
                float sec=frame/60f;
                c.Begin(10+sec);c.Cover(0xf7f0e5);c.vignette=0;
                for(int n=0;n<6;n++) {
                    var a=State(chapters[n],sec);
                    float x=267+533*(n%3),y=411+450*(n/3);
                    float scale=a.index==3?1.39f:a.index==5?2.55f:3.16f;
                    if(a.index==3) y-=87;
                    if(n>=3)c.Fill(x-266,450,533,450,n==4?0x172b49:0x244357);
                    c.At(x,y,scale);brush.YangBoard(a,true);c.Pop();
                }
                Draw(YangDir+"pairs"+frame+".png");
            }
        }

        // The guide is only an exposure chart for repainting the in-betweens.
        // Its marks are not used in the game.
        void YangBlock(bool walk)
        {
            c.Begin(0);c.Cover(0xfffdf8);c.vignette=0;
            for(int j=0;j<8;j++) {
                float u=(j+.5f)/8f,w=Cos(Turn*u);
                c.At(210+j%4*400,414+j/4*450,3.12f);
                V root=(0,-(walk?59:55)+(walk?1.2f:2.1f)*Sin(u*Turn*2+.16f));
                V neck=root+(V)(walk?2:11,-39);
                V face=neck+(V)(walk?2:5,-10);
                V arm=neck+(V)(-1,5);
                for(int near=0;near<2;near++) {
                    float step=Fract(u+(near==1?0:.5f));
                    float side=near==0?-1:1;
                    Ink body=near==0?0x222739:0x404962;
                    Ink leg=near==0?0x292937:0x454555;
                    Ink skin=near==0?0xd69779:0xffc690;
                    float span=walk?23:29;
                    float pass=walk?.5f:.292f,gs=Sat(step/pass);
                    float air=Sat((step-pass)/(1-pass));
                    float forward=Sin(air*PI);
                    float x=step<pass?Lerp(span,-span,gs):Lerp(-span,span,Ease(air))-
                        forward*Cos(air*PI)*(walk?14:27);
                    float h=step<pass?0:forward*(walk?7:35)*(1.35f-air);
                    V shoe=(x,-4-h);
                    V line=shoe-root;
                    V knee=(shoe+root)*.5f-line.Perp.Unit*Sqrt(Max(0,Sq(28.3f)-Sq(line.Length*.5f)));
                    c.Taper(root,knee,14,11,leg,leg);
                    c.Dot(knee.x,knee.y,5.5f,leg);
                    c.Taper(knee,shoe,11,8.8f,leg,leg);
                    c.At(shoe.x,shoe.y,1,forward*(walk?.53f:1.3f)*(1.42f-air));
                    c.Oval(4,2,9,2.7f,0xf2e3db);
                    c.Line(-4,3,12,3,2,0xd8b7a4);c.Pop();
                    if(near==1) {
                        c.Taper(neck,root,17,22,0x384465,0x333956);
                        c.Dot(root.x,root.y-2,10,0x383d59);
                        c.Taper(neck,face,8,7,0xf7c087,0xffc293);
                        c.Oval(face.x,face.y,8,9,0xffc995);
                        c.Triangle(face+(V)(7,-2),face+(V)(10,2),face+(V)(7,2),0xf0b57d);
                        c.Dot(face.x+5,face.y,1.1f,0x202431);
                        c.Oval(face.x-2,face.y-5,10,6,0x1d202b);
                        c.Oval(face.x-6,face.y-2,5,7,0x1d202b);
                        c.Line(neck.x+5,neck.y+2,-13,root.y-4,2.4f,0xfff9eb);
                        c.Oval(-14,root.y-2,8,10,0xf2e0c7);
                    }
                    V elbow=arm+Polar(PI/2+side*w*(walk?.48f:1.01f)+.18f,20);
                    V hand=elbow+Polar(PI/2+side*w*(walk?.44f:1.0f)-(walk?.32f:1.25f),19);
                    c.Taper(arm,elbow,9,5,skin,skin);
                    c.Taper(arm,Q.Mix(arm,elbow,.61f),11,10,body,body);
                    c.Taper(elbow,hand,6,4,skin,skin);
                    c.Oval(hand.x,hand.y,3.32f,4,skin);
                    if(near==1) {
                        V wrist=Q.Mix(hand,elbow,.27f);
                        c.Dot(wrist.x,wrist.y,2.74f,0xfff1dd);
                    }
                }
                c.Pop();
            }
            Draw(YangDir+(walk?"walking":"running")+".png");
        }
    }

    public sealed partial class Painter
    {
        internal void YangFollow(Passage a,int j,bool pivot)
        {
            p=a;s=a.level;
            float[] ages={.05f,.143f,.195f,.267f,.34f,.52f,.74f,.85f};
            t=ages[j]-.1f;
            if(pivot) {
                p.flags|=4;
                p.vx=210;p.run=1;
                a.drape.turnFrom=1;a.drape.direction=1-2*(j+.5f)/8;
                a.drape.turnSpeed=6.28f;
            } else { p.flags=0;a.drape.direction=1; }
            d.At(-a.x,-a.y);
            Partner(a.x,a.y,1,pivot?1:0,0,1,0,4);
            d.Pop();
        }
        internal void YangRelay(Passage a)
        {
            p=a;s=a.level;t=a.time;
            left=a.x-400;right=a.x+400;
            Companions();
            Lead(a);
        }

        internal void ReelBoard(Passage a)
        {
            p=a;s=a.level;t=a.time;
            V hand=SpoolPoint(SpoolReach(a));
            d.Line(hand.x,hand.y,a.x+27,a.y-158,1.1f,Vermilion);
            if(SpoolReach(a)<1) {
                var anchor=a.level.marks[0];
                d.At(anchor.x,anchor.y);MeadowMarker(anchor);d.Pop();
            }
            if(!KiteDrawing(a,1))throw new InvalidOperationException("Missing reel pose");
        }

        internal void MeadowProof(Passage a)
        {
            int seen=0,steps=0;
            float gap=0;
            V foot=default;
            bool old=false;
            void Check() {
                bool now=MeadowTrack(a,out V next,out _,out float alpha,out _,out bool holding);
                if(now&&(a.flags&4)!=0&&holding)throw new InvalidOperationException("Dog pinned the line again");
                if(now&&!old&&steps>0&&alpha>.05f)
                    throw new InvalidOperationException($"Visible appearance at {a.x}");
                if(now&&old)gap=Max(gap,(next-foot).Length);
                if(now) {
                    if(a.level.Floor(next.x,next.y,33)==null)
                        throw new InvalidOperationException($"Missing paw support at {next}");
                    seen++;
                }
                old=now;foot=next;steps++;
            }
            a.x=2450;a.vx=0;a.flags=1;
            for(int i=0;i<120;i++) {
                a.level.marks[0].lit=1-Exp(-3.5f*i/60);Check();
            }
            a.flags=3;a.vx=Passage.RunSpeed;
            while(a.x<5940) {Check();a.x+=a.vx/60;}
            a.flags=7;a.vx=0;
            for(int i=0;i<120;i++) {
                a.level.marks[2].lit=1-Exp(-3.5f*i/60);Check();
            }
            a.vx=Passage.RunSpeed;
            while(a.x<11570) {Check();a.x+=a.vx/60;}
            // Test E at both extremes, including a turn or immediate takeoff.
            var call=a.level.marks[2];
            foreach(float x0 in new[]{call.x-call.reach,call.x+call.reach})
                foreach(int dir in new[]{-1,0,1}) {
                    a.x=x0;a.flags=3;a.vx=dir*Passage.RunSpeed;
                    steps=0;old=false;Check();
                    a.flags=7;
                    for(int i=0;i<=120;i++){
                        a.x=x0+a.vx*i/60;
                        call.lit=1-Exp(-3.5f*i/60);Check();
                        if(i==72&&foot.x<6120)throw new InvalidOperationException("Dog missed the puffballs");
                    }
                }
            if(gap>10)throw new InvalidOperationException($"Paw jump of {gap} units");
            Console.WriteLine($"Puppy path plus 6 call variants: {seen} visible, max step {gap:0.00} units.");
        }

        internal void ReelProof(Passage a)
        {
            p=a;s=a.level;
            a.x=2415;a.y=576;a.floor=s.Floor(a.x,a.y);
            a.flags=3;a.run=1;
            float maxHand=0,maxHead=0;
            foreach(int direction in new[]{-1,1}) {
                a.face=direction;a.vx=Passage.RunSpeed*direction;a.drape.Settle(a);
                V last=default,head=default;
                // Include the wrap from the last exposure to the first.
                for(int i=0;i<=16;i++) {
                    a.stride=Turn*i/16;
                    V hand=SpoolPoint(SpoolReach(a));
                    d.Begin(a.time);
                    if(!KiteDrawing(a,1))throw new InvalidOperationException("Reel missing on the run");
                    d.Finish();
                    int k=d.nVert-4,slot=i/2%8;
                    if(d.batches[d.nBatch-1].image!=ReelRun[0].image||d.nVert!=(i%2==0?4:8))
                        throw new InvalidOperationException($"Wrong running exposure {i}");
                    V P(float x,float y) {
                        V top=d.vertices[k].p;
                        V coord=d.vertices[k].uv;
                        V span=d.vertices[k+2].uv-coord;
                        V point=(slot%4*.25f+x/(CellW*4),slot/4*.5f+y/(CellH*2));
                        V delta=point-coord;
                        return top+(d.vertices[k+1].p-top)*(delta.x/span.x)
                            +(d.vertices[k+3].p-top)*(delta.y/span.y);
                    }
                    V pin=StepKnots[slot];
                    if((P(pin.x,pin.y)-hand).Length>.01f)
                        throw new InvalidOperationException($"Free-floating thread at stride {i}");
                    V crown=P(267,StepCrowns[slot]);
                    if(i>0){
                        maxHand=Max(maxHand,(hand-last).Length);
                        maxHead=Max(maxHead,(crown-head).Length);
                    }
                    head=crown;last=hand;
                }
            }
            if(maxHand>1.25f||maxHead>2.6f)throw new InvalidOperationException($"Reel jerk {maxHand}, head {maxHead}");
            Console.WriteLine($"16 steps both directions: max winding step {maxHand:0.00}, crown {maxHead:0.00} units.");
        }

        internal void YangBoard(Passage a,bool center)
        {
            p=a;s=a.level;t=a.time;
            left=a.x-880;right=a.x+880;
            if(center)d.Push(-s.Exit.x-(s.id==3?121:0),-s.Exit.y);
            Companions();
            if(a.index==7&&a.flags>=3)PaperFlight();
            Lead(a);
            if(center)d.Pop();
        }
        internal void YangExposureTest(int j,float speed)
        {
            t=j/16f;
            Partner(0,0,1,speed,t*Turn,1,0);
            float x=t*108-33;
            d.At(-x,43);
            Dog(x,0,1,speed>.5f?1:0,speed>.5f?0:1);
            d.Pop();
        }
    }
}
