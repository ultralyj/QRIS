using System;
using static System.MathF;
using static Qris.Q;

namespace Qris
{
    partial class Player
    {
        int rainFrames,claspFrames,bracedFrames,wetStrokes,canopyHits;
        float largestClaspGap,largestBraceGap,largestGripGap;

        void RainProof(bool film)
        {
            rainFrames=claspFrames=bracedFrames=wetStrokes=canopyHits=0;
            largestClaspGap=largestBraceGap=largestGripGap=0;
            var pen=new Painter(c);
            const string dir=".work/title/";
            Passage Pose(bool couple){
                var p=new Passage(4,new Album{pages=(1<<18)-1},this,true);
                p.time=4;p.umbrella=1;p.open=p.storm=true;
                p.x=couple?10700:1470;p.y=p.level.startY;
                p.flags=couple?7:1;p.camX=p.x+66;p.camY=p.y-224;p.zoom=1.15f;
                p.colour=1;
                foreach(var m in p.level.marks)m.lit=m.On(p.flags)?1:0;
                foreach(var g in p.level.ledges)g.Update(p.time,0,p.flags,0,true);
                p.floor=p.level.Floor(p.x,p.y);p.FindMark();
                if(p.floor==null)throw new Exception("Missing platform");
                p.drape.Settle(p);
                return p;
            }
            if(!film){
                for(int type=0;type<10;type++){
                    c.Begin(0);
                    c.Gradient(0,0,1600,900,0x35516f,0x879fa9);
                    for(int j=0;j<8;j++){
                        bool pair=type==2||type==5||type>=7;
                        var p=Pose(pair);
                        if(type==0){
                            p.time=j*.62f;
                            if(j>=4){p.floor=null;p.vy=-630+390*(j-4);}
                        } else {
                            p.stride=Turn*j/8;
                            p.run=.63f;p.vx=224;
                        }
                        if(type==3)p.umbrella=(j+1)/8f;
                        if(type==5||type==6){
                            p.face=-1;p.vx=-224;p.drape.Settle(p);
                        }
                        if(type==4||type==7||type==8){
                            p.face=type==8?-1:1;p.drape.Settle(p);
                            p.drape.direction=p.face*(1-(j+.5f)*.25f);
                        }
                        if(type==9){
                            p.ending=.012f+j*.18f;p.run=p.vx=0;
                        }
                        c.At(200+400*(j%4),393+450*(j/4),2.01f);
                        c.Push(-p.x-(pair?21*p.drape.direction:0),-p.y);
                        pen.Lead(p);c.Pop();c.Pop();
                    }
                    Draw(dir+"rain"+type+".png");
                }
            }
            if(!film){
                // Both finishes of a reversal, all eight stride exposures and
                // the four lifted poses use the same wind and hand constraints.
                foreach(int face in new[]{-1,1}){
                    foreach(bool storm in new[]{false,true}){
                        var run=Pose(true);run.face=face;run.storm=storm;
                        run.run=.69f;run.vx=244*face;run.drape.Settle(run);
                        for(int tick=0;tick<64;tick++){
                            run.stride=Turn*tick/64;
                            InspectRainFrame(run,pen);
                            if(storm&&(tick==0||tick==16||tick==32||tick==48)){
                                run.zoom=2.25f;run.camX=run.x+face*23;run.camY=run.y-101;
                                c.Begin(run.time);pen.Scene(run);
                                Draw(dir+"brace-"+(face<0?"left":"right")+"-"+tick+".png");
                            }
                        }
                    }
                    for(int j=0;j<16;j++){
                        var state=Pose(true);state.face=face;state.run=.69f;state.vx=244*face;
                        state.stride=Turn*j/16;state.drape.Settle(state);
                        InspectRainFrame(state,pen);
                        state.drape.direction=face*(1-(j+.5f)/8);
                        InspectRainFrame(state,pen);
                        state.floor=null;state.drape.direction=face;state.vy=-745+100*j;
                        InspectRainFrame(state,pen);
                    }
                }
                // Verify the first real E at the exit, then hold on its final pose.
                var level=new Stage(4);
                WriteSave(new Album{started=true,stage=4,unlocked=4,bells=level.all,
                    x=level.Exit.x-136,y=level.Exit.y,pages=(1<<18)-1}.Encode());
                var game=new Game(this);
                for(int i=0;i<250;i++)
                    game.Advance(new Controls{tap=i==120?Key.Accept:0},1/60f);
                var p=game.walk;
                if(game.screen!=Page.Walk||p?.near?.kind!=Sign.Hand)
                    throw new Exception("Missing E hand prompt at the resumed exit");
                for(int j=0;j<=236;j++){
                    if(j>0)game.Advance(new Controls{tap=j==1?Key.Sing:0},1/60f);
                    if(j==1&&p.ending<=0)throw new Exception("E did not start the hand ending");
                    InspectRainFrame(p,pen);
                    if(j==0||j==1||j==29||j==58||j==236){
                        pen.Draw(game);Draw(dir+"hand-e-"+j+".png");
                    }
                }

                p=Pose(false);p.x=10240-128;p.y=p.level.startY;p.flags=3;
                p.umbrella=0;p.open=false;p.floor=p.level.Floor(p.x,p.y);p.FindMark();
                for(int j=0;j<=63;j++){
                    if(j>0)p.Step(new Controls{held=Key.Umbrella},1/60f);
                    if(j==1&&!p.together)throw new Exception("Umbrella rendezvous");
                    if(j==0||j==1||j==19||j==63){
                        p.zoom=1.5f;p.camX=p.x+80;p.camY=p.y-170;
                        c.Begin(p.time);pen.Scene(p);Draw(dir+"join-"+j+".png");
                    }
                    if(j==63)InspectRainFrame(p,pen);
                }
                // Backtrack after the rendezvous. Closing the umbrella in the
                // carriage must not switch the pair to two independent runs.
                p=new Passage(4,new Album{started=true,stage=4,unlocked=4,bells=7,
                    x=10420,y=Stage.RailPlatformY,pages=(1<<18)-1},this,true,true);
                int cabin=0;
                bool trainAtSpeed=false,back=false;
                for(int j=0;j<3000;j++){
                    p.Step(new Controls{held=Key.Left},Game.Tick);
                    if(!p.together)throw new Exception("Lost partner on return trip");
                    if(p.inTransit&&p.umbrella<=.02f){
                        if(p.open)throw new Exception("Umbrella still open in carriage");
                        c.Begin(p.time);pen.Lead(p);c.Finish();MeasureClasp();
                        cabin++;
                        if(cabin==1||!trainAtSpeed&&p.boarded>=2.5f){
                            trainAtSpeed=cabin>1;
                            c.Begin(p.time);pen.Scene(p);Draw(dir+(trainAtSpeed?"train-wait":"train-pair")+".png");
                        }
                    }
                    if(cabin>0&&!p.inTransit&&!p.riding&&p.umbrella>.99f) {
                        InspectRainFrame(p,pen);
                        c.Begin(p.time);pen.Scene(p);Draw(dir+"west-pair.png");
                        back=true;break;
                    }
                }
                if(!back||cabin<900)throw new Exception("Did not return and reopen the umbrella together");
                Console.WriteLine($"PASS · {cabin} shared hand contacts with umbrella closed on the train, reopened at west station");
            }
            for(int take=0;take<2;take++){
                var p=Pose(take==1);
                p.umbrella=take;
                p.open=take==1;
                for(int j=0;j<300;j++) {
                    Key go=j<59?0:j<196?Key.Right:j<252?Key.Left:0;
                    if(take==1&&j>=254&&j<281)go=j>=261&&j<268?Key.Left:Key.Right;
                    if(j>=21&&j<245)go|=Key.Umbrella;
                    if(take==0&&j>=99&&j<131)go|=Key.Jump;
                    var keys=new Controls{held=go,tap=take==0&&j==99?Key.Jump:0};
                    p.Step(keys,Game.Tick);
                    if(!film&&p.umbrella>.024f)InspectRainFrame(p,pen);
                    keys.tap=0;p.Step(keys,Game.Tick);
                    if(!film&&p.umbrella>.024f)InspectRainFrame(p,pen);
                    if(!film&&j!=28&&j!=47&&j!=83&&j!=121&&j!=183&&j!=224&&j!=255)continue;
                    c.Begin(p.time);
                    if(film){
                        p.zoom=1.85f;p.camX=p.x+36;p.camY=p.y-137;
                    }
                    pen.Scene(p);
                    Draw(film?"-":dir+"rain"+take+"-"+j+".png");
                }
            }
            if(!film) {
                if(canopyHits<25)throw new Exception("Insufficient visible rain on canopy");
                if(bracedFrames<256)throw new Exception("Missing forearm support during stride");
                Console.WriteLine($"PASS · {rainFrames} umbrella frames, {claspFrames} clasp frames, maximum landmark gap {largestClaspGap:F2} world pixels, E hand ending");
                Console.WriteLine($"PASS · {bracedFrames} supported strides, maximum forearm/palm separation {largestBraceGap:F2} world pixels");
                Console.WriteLine($"PASS · upper grip within {largestGripGap:F2} world pixels of the shaft");
                Console.WriteLine($"PASS · {wetStrokes} falling strokes, {canopyHits} intercepted at the canopy");
            }
        }

        void InspectRainFrame(Passage p,Painter pen)
        {
            c.Begin(p.time);pen.Lead(p);c.Finish();
            Ink wood=0x5f3224;
            for(int j=0;j<c.nVert-3;j++){
                if((c.vertices[j].tint.rgba&0xffffff)!=(wood.rgba&0xffffff))continue;
                V v=c.vertices[j+1].p-c.vertices[j].p;
                if(v.x<=0||v.y>=0||Abs(v.x/-v.y-(p.storm?.63f:.37f))>.003f)
                    throw new Exception($"Umbrella at {p.x:F1}: {v}");
                rainFrames++;
                V crown=(c.vertices[j+1].p+c.vertices[j+2].p)*.5f;
                if(p.together) {
                    MeasureClasp();
                    if(Landmark(WalkArt,GripPalm,out V hand,out int pose)) {
                        V axis=v.Unit;
                        float gap=Abs((hand.x-crown.x)*axis.y-(hand.y-crown.y)*axis.x);
                        largestGripGap=Max(largestGripGap,gap);
                        if(gap>1.4f)throw new Exception($"Umbrella grip gap {gap:F2} in {pose}");
                    }
                }
                if(rainFrames%4==0&&p.umbrella>.99f)InspectRainStrokes(p,pen,crown);
                return;
            }
            throw new Exception("Missing umbrella shaft");
        }

        // Compare the actual end of each rendered streak to the outside ribs
        // of the fully open parasol, including when the player turns around.
        void InspectRainStrokes(Passage p,Painter pen,V tip)
        {
            c.Begin(p.time);pen.Scene(p);c.Finish();
            Ink rain=0xfff6df;
            V crown=p.ToView(tip.x,tip.y);
            float feet=p.ToView(p.x,p.y).y;
            float slope=p.storm?.63f:.37f,norm=Sqrt(1+slope*slope);
            float rib=(p.together?83:55)*p.zoom;
            var vv=c.vertices;
            for(int j=0;j+3<c.nVert;j++) {
                uint color=vv[j].tint.rgba;
                if((color&0xffffff)!=(rain.rgba&0xffffff)||vv[j+1].tint.rgba!=color||
                    vv[j+2].tint.rgba!=color||vv[j+3].tint.rgba!=color)continue;
                V a=(vv[j].p+vv[j+3].p)*.5f,b=(vv[j+1].p+vv[j+2].p)*.5f;
                V delta=b-a;
                if(a.y>feet+p.zoom||delta.y<1||Abs(delta.x+slope*delta.y)>.002f)continue;
                wetStrokes++;
                V v=b-crown;
                float u=Abs(v.x+v.y*slope)/(norm*rib*Sin(1.21f));
                if(u>=.9999f)continue;
                float depth=(v.y-v.x*slope)/norm;
                float edge=rib*Cos(1.21f)*u*(.41f+.59f*u);
                if(depth>edge+.01f)throw new Exception($"Rain through canopy at {p.x:F2} by {depth-edge:F2} px");
                if(Abs(depth-edge)<.01f)canopyHits++;
            }
        }

        // Independent landmarks read from the watercolours, in cell pixels.
        static readonly V[] WalkPalm={(309,167),(303,173),(292,168),(285,166),
            (314,158),(307,161),(298,157),(291,156)};
        static readonly V[] GripPalm={(307,141),(300,146),(291,141),(283,137),
            (312,129),(304,134),(296,128),(289,129)};
        static readonly V[] GustPalm={(292,168),(280,167),(270,168),(262,168),
            (311,170),(301,171),(294,171),(288,171)};
        static readonly V[] PivotPalm={(305,154),(270,156),(244,155),(210,155),
            (211,153),(145,149),(119,151),(93,157)};

        static readonly V[] Cuff={(266,201),(257,205),(244,203),(235,200),
            (266,190),(257,193),(247,200),(236,189)};
        static readonly V[] HeldPalm={(180,196),(179,194),(170,202),(148,204),
            (122,187),(123,182),(125,163),(119,164)};
        static readonly V[] SupportPalm={(183,192)},ElbowPalm={(107,205)};
        static readonly int WalkArt=Art.Id("InkRainWalk"),TurnArt=Art.Id("InkRainTurn"),
            StrideArt=Art.Id("InkYangShelter"),StandArt=Art.Id("InkYangSteady");

        void MeasureClasp()
        {
            CheckRainCells();
            bool walking=Landmark(WalkArt,WalkPalm,out V hers,out int slot);
            if(!walking&&!Landmark(Art.Gust,GustPalm,out hers,out slot)&&
                !Landmark(TurnArt,PivotPalm,out hers,out slot))
                throw new Exception("Missing painted umbrella holder palm");
            bool supporting=Landmark(StrideArt,SupportPalm,out V his,out int pose);
            if(!supporting&&!Landmark(StandArt,HeldPalm,out his,out pose)){
                // Only the centre of the turn uses a separately painted arm.
                Ink skin=0xd29a75;
                for(int i=0;i<c.nVert-13;i++){
                    if(c.vertices[i].tint.rgba!=skin.rgba)continue;
                    V radius=c.vertices[i+1].p-c.vertices[i].p;
                    if(Abs(radius.x-2.2f)<.005f&&Abs(radius.y)<.005f){his=c.vertices[i].p;break;}
                }
                if(his.x==0)throw new Exception("Missing painted partner palm");
            }
            float gap=(hers-his).Length;
            largestClaspGap=Max(largestClaspGap,gap);claspFrames++;
            if(gap>2)throw new Exception($"Hand gap {gap:F2} in poses {slot}/{pose}");
            if(!walking)return;
            if(!supporting||!Landmark(StrideArt,ElbowPalm,out V palm,out _)||
                !Landmark(WalkArt,Cuff,out V sleeve,out _))
                throw new Exception("Running partner must support her elbow");
            float brace=(palm-sleeve).Length;
            largestBraceGap=Max(largestBraceGap,brace);bracedFrames++;
            if(brace>3)throw new Exception($"Forearm misses palm by {brace:F2} in poses {slot}/{pose}");
        }

        // A clasp can be aligned even if the adjoining cuff folds over or
        // samples a neighbouring pose. Check the whole submitted sleeve.
        void CheckRainCells()
        {
            for(int i=0;i<c.nBatch;i++){
                var b=c.batches[i];
                if(b.image!=WalkArt&&b.image!=TurnArt&&b.image!=Art.Gust)continue;
                var origin=c.vertices[c.indices[b.start]].uv;
                int facing=0;
                for(int k=b.start;k<b.start+b.count;k+=3){
                    var a=c.vertices[c.indices[k]];
                    var d=c.vertices[c.indices[k+1]];var e=c.vertices[c.indices[k+2]];
                    if(a.uv.x<0)continue;
                    V x=d.p-a.p,y=e.p-a.p;
                    int sign=Sign(x.x*y.y-x.y*y.x);
                    if(facing==0)facing=sign;
                    if(sign==0||sign!=facing||!Inside(a.uv)||!Inside(d.uv)||!Inside(e.uv))
                        throw new Exception($"Folded or clipped cuff in {Art.Names[b.image]} at {origin}");
                }
                bool Inside(V uv)=>uv.x>=origin.x-.00001f&&uv.x<=origin.x+.25001f&&
                    uv.y>=origin.y-.00001f&&uv.y<=origin.y+.50001f;
            }
        }

        // Reconstruct a point from the submitted triangles, including the
        // animated sleeve, without relying on the drawing code's anchors.
        bool Landmark(int image,V[] marks,out V point,out int slot)
        {
            point=default;slot=-1;
            for(int b=0;b<c.nBatch;b++){
                var batch=c.batches[b];
                if(batch.image!=image)continue;
                var corner=c.vertices[c.indices[batch.start]].uv;
                int col=(int)Round(corner.x*4),row=(int)Round(corner.y*2);
                if(Abs(corner.x*4-col)>.005f||Abs(corner.y*2-row)>.005f)continue;
                slot=row*4+col;
                V tip=marks.Length==1?marks[0]:marks[slot];
                V sample=(col*.25f+tip.x/1672,row*.5f+tip.y/941);
                for(int k=batch.start;k<batch.start+batch.count;k+=3){
                    var a=c.vertices[c.indices[k]];
                    var d=c.vertices[c.indices[k+1]];var e=c.vertices[c.indices[k+2]];
                    if(a.uv.x<0)continue;
                    V x=d.uv-a.uv,y=e.uv-a.uv,delta=sample-a.uv;
                    float area=Cross(x,y);
                    if(Abs(area)<1e-10f)continue;
                    float u=Cross(delta,y)/area,v=Cross(x,delta)/area;
                    if(u<-.0001f||v<-.0001f||u+v>1.0001f)continue;
                    point=a.p+(d.p-a.p)*u+(e.p-a.p)*v;
                    return true;
                }
            }
            return false;
            static float Cross(V a,V b)=>a.x*b.y-a.y*b.x;
        }
    }
}
