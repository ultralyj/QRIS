using System;
using System.IO;
using static System.MathF;
using static Qris.Q;

namespace Qris
{
    partial class Player
    {
        // The same in-memory album as --playtest. Enter each chapter through
        // the real title menu and open the bridge illustration with E.
        void DetailChecks()
        {
            if(!off||!memoryOnly)throw new InvalidOperationException("Offscreen session required");
            string empty=ReadSave();
            var brush=new Painter(c);
            Directory.CreateDirectory(".work/details");
            for(int chapter=0;chapter<9;chapter++) {
                WriteSave(empty);
                var g=new Game(this);
                void Tap(Key key,int frames=18) {
                    for(int j=0;j<frames;j++)
                        g.Advance(new Controls{held=j==0?key:0,tap=j==0?key:0},1f/60);
                }
                Tap(0,105);Tap(Key.Book);
                if(g.screen!=Page.Book||g.book.unlocked!=9||g.book.started||g.book.pages!=0)
                    throw new Exception("Playtest album is not independent");
                for(int j=0;j<=chapter;j++)Tap(Key.Down);
                if(g.chapter!=chapter)throw new Exception("Chapter navigation");
                if(chapter==2) {
                    brush.Draw(g);Draw(".work/details/book.png");
                    Tap(Key.Sing,30);
                    if(g.screen!=Page.Gallery)throw new Exception("Gallery navigation");
                    BridgeChecks(g,brush);
                    Tap(Key.Back,90);
                }
                Tap(Key.Accept);Tap(Key.Accept,102);
                if(g.screen!=Page.Walk||g.walk.index!=chapter||!g.walk.replay||g.walk.floor==null)
                    throw new Exception($"Could not visit {chapter}");
                g.Preserve();
                var b=Album.Read(ReadSave());
                if(b.stage!=0||b.started||b.pages!=0)throw new Exception("Visit changed main journey");
            }
            Console.WriteLine("PASS · title, album, illustration and nine playable visits with an independent bookmark");
            StepChecks(brush);
        }

        int FirstInk(int image)
        {
            for(int i=0;i<c.nBatch;i++)if(c.batches[i].image==image&&c.batches[i].count>0)
                return c.indices[c.batches[i].start];
            throw new Exception("Missing "+Art.Names[image]);
        }

        void BridgeChecks(Game g,Painter brush)
        {
            int car=Art.Id("InkEastbound"),bridge=Art.Id("InkCauseway");
            float gap=0,slip=0,oldAxle=0,oldDeck=0,oldAngle=0;
            for(int j=0;j<600;j++) {
                g.Advance(default,1f/60);
                brush.Draw(g,true);c.Finish();
                var v=c.vertices;
                int deck=FirstInk(bridge),body=FirstInk(car);
                float road=Lerp(v[deck].p.y,v[deck+2].p.y,43f/313);
                float span=v[deck+1].p.x-v[deck].p.x-1.14f;
                float size=(v[body+1].p.x-v[body].p.x)/1774;
                float ground=v[body].p.y+size*874;
                gap=Max(gap,Abs(ground-road));
                // The first triangle of each hub starts at its centre.
                V axle=v[body+4].p,spoke=v[body+5].p-axle;
                float angle=Atan2(spoke.y,spoke.x);
                float x=v[deck].p.x;
                if(j>0) {
                    float dx=x-oldDeck;
                    dx-=Round(dx/span)*span;
                    float roll=Wrap(angle-oldAngle+PI,Turn)-PI;
                    slip=Max(slip,Abs(roll*160*size-(axle.x-oldAxle-dx)));
                }
                if(j==60||j==223||j==372||j==502)Draw($".work/details/bridge-{j}.png");
                oldAngle=angle;oldAxle=axle.x;oldDeck=x;
            }
            if(gap>1.1f||slip>.01f)throw new Exception($"Car contact {gap}, roll error {slip}");
            Console.WriteLine($"PASS · 600 bridge frames, tyre contact within {gap:F3} px, wheel travel within {slip:F4} px/frame");
        }

        // Locate the painted lips by their actual UVs, independent of the
        // game camera. Check the full surface as soon as it becomes solid.
        void StepChecks(Painter brush)
        {
            int paths=Art.Id("InkLightPaths"),steps=Art.Id("InkWindSteps");
            int surfaces=0,points=0;
            float worst=0;
            foreach(int chapter in new[]{0,1,3,6,8}) {
                var p=new Passage(chapter,new Album(),this,true);
                p.flags=p.level.all;
                foreach(var g in p.level.ledges) {
                    bool path=g.kind==Land.Beam||g.kind==Land.Mist;
                    if(!path&&g.kind!=Land.Lantern&&!(g.kind==Land.Lift&&g.move==MoveKind.Float))continue;
                    surfaces++;
                    float row=path?(chapter==8?661:chapter==0?108:384):
                        chapter==3?103:chapter==6&&(g.need!=0||g.move==MoveKind.Float)?652:387;
                    int image=path?paths:steps;
                    for(int i=0;i<16;i++) {
                        p.time=6.4f*i/16;
                        foreach(var ledge in p.level.ledges)ledge.Update(p.time,0,p.flags,0,true);
                        if(i==0&&g.need!=0) {
                            g.Update(0,0,0,0,true);
                            for(int t=0;t<60&&!g.Solid;t++)g.Update(0,1f/60,p.flags,0);
                        }
                        if(!g.Solid)throw new Exception("Inaccessible step");
                        p.zoom=i%2==0?1:2.25f;p.camX=p.x=g.X+g.w*.5f;
                        p.camY=p.y=g.Top(p.x);p.floor=g;
                        c.Begin(p.time);brush.Scene(p);c.Finish();
                        for(int j=0;j<=4;j++) {
                            float x=g.X+g.w*j/4;
                            var mark=p.ToView(x,g.Top(x));
                            float error=NearestLip(image,row/887,mark);
                            if(!(error<.01f))throw new Exception($"Step {chapter} at {x} lost contact ({error})");
                            points++;worst=Max(worst,error);
                        }
                    }
                }
            }
            Console.WriteLine($"PASS · {surfaces} painted steps, {points} surface probes within {worst:F5} px");
        }

        float NearestLip(int image,float v,V mark)
        {
            float closest=float.PositiveInfinity;
            for(int k=0;k<c.nBatch;k++) {
                Batch b=c.batches[k];
                if(b.image!=image)continue;
                for(int j=b.start;j+5<b.start+b.count;j+=3) {
                    if(c.indices[j]!=c.indices[j+5]||c.indices[j+2]!=c.indices[j+3])continue;
                    var a=c.vertices[c.indices[j]];
                    var right=c.vertices[c.indices[j+1]];
                    var bottom=c.vertices[c.indices[j+4]];
                    if(a.uv.x<0||a.uv.y>v||bottom.uv.y<v||right.p.x<=a.p.x)continue;
                    V at=a.p+(right.p-a.p)*Sat((mark.x-a.p.x)/(right.p.x-a.p.x))+
                        (bottom.p-a.p)*((v-a.uv.y)/(bottom.uv.y-a.uv.y));
                    closest=Min(closest,(at-mark).Length);
                }
            }
            return closest;
        }
    }
}
