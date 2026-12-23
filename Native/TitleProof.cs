using System;
using System.Collections.Generic;
using System.IO;

namespace Qris
{
    partial class Player
    {
        partial void TitleProof(string[] args)
        {
            var g=new Game(this);
            var brush=new Painter(c);
            const string dir=".work/title/";
            Directory.CreateDirectory(dir);
            if(args.Length>1&&args[1]=="rail"){
                RailProof(args.Length>2&&args[2]=="film");
                return;
            }
            if(args.Length>1&&args[1]=="rain"){
                RainProof(args.Length>2&&args[2]=="film");
                return;
            }
            g.fade=0;g.selectClock=1;
            void Paint(float tm,string file,bool clean=false)
            {
                g.elapsed=g.since=tm;
                brush.Draw(g,clean);
                Draw(file=="-"?file:dir+file+".png");
                if(file!="-")Console.Error.WriteLine($"{file} {c.nVert} vertices, {c.nBatch} batches");
            }
            if(args.Length>1&&args[1]=="audit"){
                AuditCoast(g,brush,false);
                AuditCoast(g,brush,true);
                return;
            }
            if(args.Length>1&&args[1]=="film"){
                int start=args.Length>2?int.Parse(args[2]):0;
                int count=args.Length>3?int.Parse(args[3]):720;
                for(int j=start;j<start+count;j++)Paint(2.35f+j/60f,"-");
                return;
            }
            foreach(int j in new[]{3,5,7,10,13,19})Paint(j,"title"+j);
            g.book.quiet=true;
            Paint(4,"still",true);Paint(83,"still83",true);
            g.book.mute=true;
            Paint(6,"mute");
        }

        static float Wedge(V a,V b)=>a.x*b.y-a.y*b.x;

        // Locate the actual pigment by UV and sample its drawn triangle. This
        // does not use the painter's attachment or deformation calculations.
        readonly struct PaintedLandmark
        {
            readonly int a,b,c;
            readonly float u,v;
            public PaintedLandmark(Canvas2D sheet,int indexCount,V pixel)
            {
                V uv=(pixel.x/1671,pixel.y/941);
                for(int i=0;i<indexCount;i+=3){
                    a=sheet.indices[i];b=sheet.indices[i+1];c=sheet.indices[i+2];
                    V origin=sheet.vertices[a].uv;
                    V ab=sheet.vertices[b].uv-origin,ac=sheet.vertices[c].uv-origin;
                    float area=Wedge(ab,ac);
                    u=Wedge(uv-origin,ac)/area;v=Wedge(ab,uv-origin)/area;
                    if(u>=-.00001f&&v>=-.00001f&&u+v<=1.00001f)return;
                }
                throw new Exception($"Title pigment missing at {pixel}");
            }
            public V At(Vertex[] vv)=>vv[a].p+(vv[b].p-vv[a].p)*u+(vv[c].p-vv[a].p)*v;
        }

        static V StrokeCentre(Vertex[] vv,int pair)=>(vv[pair].p+vv[pair+1].p)*.5f;

        void AuditCoast(Game g,Painter brush,bool quiet)
        {
            g.book.quiet=quiet;g.elapsed=3;
            brush.Draw(g,true);c.Finish();
            Vertex[] vv=c.vertices;
            int vertices=0,indices=0;
            while(vertices<c.nVert&&vv[vertices].uv.x>=0&&vv[vertices].uv.x<=1)vertices++;
            while(indices<c.nIndex&&c.indices[indices]<vertices)indices++;
            if(vertices<4||indices%3!=0)throw new Exception("Missing title sheet");
            var shared=new Dictionary<V,int>();
            var twins=new int[vertices];
            for(int i=0;i<vertices;i++){
                if(!shared.TryGetValue(vv[i].uv,out int first))shared[vv[i].uv]=first=i;
                twins[i]=first;
            }
            var triangleArea=new float[indices/3];
            double totalArea=0;
            for(int i=0;i<indices;i+=3){
                V a=vv[c.indices[i]].uv,b=vv[c.indices[i+1]].uv,d=vv[c.indices[i+2]].uv;
                triangleArea[i/3]=Wedge(b-a,d-a)*1600*900;
                totalArea+=triangleArea[i/3]*.5;
            }
            if(Math.Abs(totalArea-1600*900)>1)throw new Exception("Title sheet coverage");
            V[] marks={(1034.25f,554.2f),(1034,618.5f),(1041.4f,667), // grip, palm exit, sleeve contact
                (1150,413),(1160,550),(1248,683),(1067,724),(1575,762), // glasses, shoulder, back, sleeve, hem
                (820,795),(1245,191),(1091,577),(1518,553),(800,883)}; // bridge, sun, arm gap, sky, sea
            string[] names={"grip","palm","cuff contact","glasses","shoulder","back","sleeve","hem"};
            var landmarks=Array.ConvertAll(marks,p=>new PaintedLandmark(c,indices,p));
            var lo=new V[marks.Length];var hi=new V[marks.Length];
            for(int m=0;m<marks.Length;m++)lo[m]=hi[m]=landmarks[m].At(vv);

            Ink thread=0xad4329;
            bool Cord(int i)=>(vv[i].tint.rgba&0xffffff)==(thread.rgba&0xffffff);
            int firstCord=vertices;
            while(firstCord<c.nVert&&!Cord(firstCord))firstCord++;
            int lastCord=firstCord;
            while(lastCord<c.nVert&&Cord(lastCord))lastCord++;
            // The hidden segment across the palm separates the two visible strokes.
            int palm=firstCord+2;
            while(palm<lastCord&&(StrokeCentre(vv,palm)-StrokeCentre(vv,palm-2)).Length<35)palm+=2;
            if(palm>=lastCord)throw new Exception("Missing gap behind the hand");
            int[] ends={palm-2,palm,lastCord-2};
            float[] slip=new float[3];
            float seam=0,border=0,minArea=float.MaxValue,maxStep=0,left=1600,top=900,right=0,background=0;
            var prev=new V[c.nVert];
            const int frames=3600;
            for(int j=0;j<frames;j++){
                g.elapsed=3+j/60f;
                brush.Draw(g,true);c.Finish();
                for(int m=0;m<marks.Length;m++){
                    V p=landmarks[m].At(vv);
                    lo[m]=(Math.Min(lo[m].x,p.x),Math.Min(lo[m].y,p.y));
                    hi[m]=(Math.Max(hi[m].x,p.x),Math.Max(hi[m].y,p.y));
                    if(m<ends.Length)slip[m]=Math.Max(slip[m],(p-StrokeCentre(vv,ends[m])).Length);
                    if(m>=names.Length){
                        V rest=(marks[m].x*1600/1671,marks[m].y*900/941);
                        background=Math.Max(background,(p-rest).Length);
                    }
                }
                for(int i=0;i<vertices;i++){
                    Vertex v=vv[i];
                    seam=Math.Max(seam,(v.p-vv[twins[i]].p).Length);
                    if(v.uv.x==0||v.uv.x==1)border=Math.Max(border,Math.Abs(v.p.x-1600*v.uv.x));
                    if(v.uv.y==0||v.uv.y==1)border=Math.Max(border,Math.Abs(v.p.y-900*v.uv.y));
                }
                for(int i=0;i<indices;i+=3){
                    V a=vv[c.indices[i]].p,b=vv[c.indices[i+1]].p,d=vv[c.indices[i+2]].p;
                    minArea=Math.Min(minArea,Wedge(b-a,d-a)/triangleArea[i/3]);
                }
                for(int i=0;i<c.nVert;i++){
                    Vertex v=vv[i];
                    if(!float.IsFinite(v.p.x+v.p.y))throw new Exception("Invalid title vertex");
                    if(v.uv.x>=-10)continue;
                    V last=prev[i];prev[i]=v.p;
                    if(v.tint.A<12)continue;
                    if(v.tint.R>v.tint.G+66&&v.p.y<300){
                        left=Math.Min(left,v.p.x);top=Math.Min(top,v.p.y);right=Math.Max(right,v.p.x);
                    }
                    if(j>0&&v.p.x>1100&&v.p.y<666&&last.x!=0)
                        maxStep=Math.Max(maxStep,(v.p-last).Length);
                }
            }
            Console.WriteLine($"{(quiet?"Quiet":"Normal")} · {frames} frames at 60 Hz · ranges in 1600 × 900 pixels");
            for(int m=0;m<names.Length;m++){
                V range=hi[m]-lo[m];
                Console.WriteLine($"  {names[m],-12} Δx {range.x:F2}  Δy {range.y:F2}");
                if(quiet?range.Length>.001f:range.Length<2)throw new Exception(names[m]+" motion");
            }
            Console.WriteLine($"  cord centre error · grip {slip[0]:F5}, palm {slip[1]:F5}, cuff {slip[2]:F5} px");
            Console.WriteLine($"  background {background:F5} px, shared corners {seam:F5} px, paper border {border:F5} px, min triangle area/rest {minArea:F3}");
            Console.WriteLine($"  red paper x {left:F1}–{right:F1}, top {top:F1}, largest ink step {maxStep:F2} px");
            if(Array.Exists(slip,s=>s>.01f)||background>.01f||seam>.001f||border>.001f||minArea<.5f||
                right==0||left<710||top<7||maxStep>8)throw new Exception("Title motion");
        }
    }
}
