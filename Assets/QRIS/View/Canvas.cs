using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using static System.MathF;
using static Qris.Q;
namespace Qris
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Vertex
    {
        public readonly V p;
        public readonly Ink tint;
        public readonly V uv;
        public Vertex(V p,V uv,Ink tint) { this.p=p; this.uv=uv; this.tint=tint; }
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct Batch
    {
        public int image, start, count;
    }
    public static partial class Art
    {
        public const int Title=1, Estuary=2, Terraces=3, Offshore=4, Windows=5, Rain=6,
            Flowers=7, Lanterns=8, Kites=9, Boreal=10, Table=11, Theatre=12, Dinner=13,
            Umbrella=14, Tomorrow=15, Map=16, Balcony=17, Zanhua=18, Meadow=19, Aurora=20,
            Soundings=21, Snowfall=22, Headland=23, Downstairs=24, Postcards=25,
            Breeze=34, Run=35, Pass=36, Rise=37, Rest=38, Takeoff=39, Glide=40, Swim=41, Pivot=42, Gust=43;
        public static readonly string[] Names=Catalogue();
        public static int Id(string name) {
            int k=Array.IndexOf(Names,name);
            if(k<0)throw new ArgumentException("Unregistered painting "+name);
            return k;
        }
        static partial void AddYang(List<string> names);
        static partial void AddShow(List<string> names);
        static partial void AddTitle(List<string> names);
        static partial void AddLuoshan(List<string> names);
        static partial void AddMeadow(List<string> names);
        static string[] Catalogue() {
            var names=new List<string>{ "Glyphs", "TitleAirLoose","Estuary","Terraces","Sundown",
            "Windows","Rain","Flowers","Lanterns","Kites","Boreal","Table","Theatre","Dinner",
            "Umbrella","Tomorrow","Map","Balcony","Zanhua","Meadow","Aurora","Soundings","Snowfall",
            "Headland","Downstairs","PostSeats","PostRiverside","PostBellAndLake","PostSesame",
            "PostPlatforms","PostPetals","PostFlightAndLens","PostLittleRule","PostThermosStar",
            "InkBreeze","InkRun","InkPass","InkRise","InkRest","InkTakeoff","InkGlide","InkSwim","InkTurn","InkGust" };
            names.AddRange(new[]{"Longhua","InkShanmen","InkCauseway","InkWish","InkRotor","InkSwivel"});
            names.AddRange(new[]{"InkPier","InkStationBase","InkArcade","InkInvitations","InkPlanter"});
            names.AddRange(new[]{"InkPetals","InkSteps","InkCoralCourt"});
            AddYang(names);AddShow(names);AddTitle(names);AddBund(names);AddMin(names);
            AddLuoshan(names);AddMeadow(names);
            names.Add("InkLightPaths");names.Add("InkEastbound");names.Add("InkWindSteps");
            names.Add("InkYangShelter");names.Add("InkYangSteady");
            return names.ToArray();
        }
    }

    // Y is down. Geometry in one virtual 1600 x 900 camera. All animated strokes
    // are tessellated in local coordinates before the parent transform is applied.
    public sealed class Canvas2D
    {
        struct Transform
        {
            public float a,b,c,d,x,y,alpha;
            public V Map(float u,float v) => new V(x+a*u+c*v,y+b*u+d*v);
            public V Map(V p) => Map(p.x,p.y);
            public float Scale => Sqrt(a*a + b*b);
        }
        Transform m;
        readonly Transform[] stack = new Transform[64];
        int depth;
        public Vertex[] vertices=new Vertex[65536];
        public int[] indices=new int[196608];
        public Batch[] batches=new Batch[128];
        public int nVert,nIndex,nBatch;
        public float water, time, colour, light, vignette;
        public Ink waterInk;
        public V centre,source;
        public float dissolve,travel,ripple,strength;
        // Negative U encodes solid (<-7), radial light, paper grain and wet ink.
        public float wet;
        V Solid => wet>0 ? new V(-12,wet) : new V(-9,0);
        public void Begin(float t)
        {
            depth=nVert=nIndex=nBatch=0;
            dissolve=travel=ripple=strength=wet=0;
            centre=source=(.5f,.5f);
            time=t; water=2; colour=1; light=1; vignette=.08f;
            waterInk=0x327383;
            m=new Transform { a=1,d=1,alpha=1 };
            Texture(0);
        }
        public void Finish()
        {
            if(depth!=0) throw new InvalidOperationException($"Canvas transforms not balanced: {depth}");
            batches[nBatch-1].count=nIndex-batches[nBatch-1].start;
        }
        void Room(int v,int i)
        {
            if(nVert+v>=vertices.Length) Array.Resize(ref vertices,Math.Max(nVert+v+16,vertices.Length*2));
            if(nIndex+i>=indices.Length) Array.Resize(ref indices,Math.Max(nIndex+i+16,indices.Length*2));
        }
        void Texture(int id)
        {
            if(nBatch>0) {
                if(batches[nBatch-1].image==id) return;
                if(batches[nBatch-1].start==nIndex) { batches[nBatch-1].image=id; return; }
                batches[nBatch-1].count=nIndex-batches[nBatch-1].start;
            }
            if(nBatch>=batches.Length) Array.Resize(ref batches,nBatch*2);
            batches[nBatch++]=new Batch { image=id,start=nIndex };
        }
        public void Push(float x=0,float y=0,float sx=1,float sy=1,float r=0,float opacity=1)
        {
            stack[depth++]=m;
            float c=Cos(r),s=Sin(r);
            V p=m.Map(x,y);
            m=new Transform {
                a=(m.a*c+m.c*s)*sx, b=(m.b*c+m.d*s)*sx,
                c=(m.c*c-m.a*s)*sy, d=(m.d*c-m.b*s)*sy,
                x=p.x,y=p.y,alpha=m.alpha*Sat(opacity)
            };
        }
        // Local x follows the walkable line. Local y stays parallel to
        // gravity, so columns, hanging roots and fence posts stay upright.
        public void Grade(float x,float y,float slope,float opacity)
        {
            Push(x,y,opacity:opacity);
            m.a+=m.c*slope;
            m.b+=m.d*slope;
        }
        public void At(float x,float y,float scale=1,float angle=0,float opacity=1) => Push(x,y,scale,scale,angle,opacity);
        public void Fade(float a) => Push(opacity:a);
        public void Pop() => m=stack[--depth];
        public V Project(V p) => m.Map(p);
        void Add(V p,V uv,Ink ink) => vertices[nVert++]=new Vertex(m.Map(p),uv,ink.Alpha(m.alpha));
        void Tri(int a,int b,int c)
        {
            indices[nIndex++]=a; indices[nIndex++]=b; indices[nIndex++]=c;
        }
        void Four(int j)
        {
            Tri(j,j+1,j+2); Tri(j+2,j+3,j);
        }
        public void Triangle(V a,V b,V c, Ink ink) => Triangle(a,b,c,ink,ink,ink);
        public void Triangle(V a,V b,V c,Ink i,Ink j,Ink k)
        {
            Room(3,3); Tri(nVert,nVert+1,nVert+2);
            Add(a,Solid,i); Add(b,Solid,j); Add(c,Solid,k);
        }
        public void Quad(V a,V b,V c,V d,Ink ink) => Quad(a,b,c,d,ink,ink,ink,ink);
        public void Quad(V a,V b,V c,V d,Ink i,Ink j,Ink k,Ink l)
        {
            Room(4,6); Four(nVert);
            Add(a,Solid,i); Add(b,Solid,j); Add(c,Solid,k); Add(d,Solid,l);
        }
        public void Fill(float x,float y,float w,float h,Ink i) => Gradient(x,y,w,h,i,i);
        public void Gradient(float x,float y,float w,float h,Ink i,Ink j)
            => Quad((x,y),(x+w,y),(x+w,y+h),(x,y+h),i,i,j,j);
        public void Cover(Ink ink) => Fill(-2,-2,1604,904,ink);
        public void Stamp(float x,float y,float w,float h,float u,float v,float u2,float v2,Ink i)
        {
            Room(4,6); Four(nVert);
            Add((x,y),(u,v),i); Add((x+w,y),(u2,v),i);
            Add((x+w,y+h),(u2,v2),i); Add((x,y+h),(u,v2),i);
        }
        public void Picture(int id,float x,float y,float w,float h,float opacity=1)
        {
            if(opacity<=0) return;
            Texture(id);
            Stamp(x,y,w,h,0,0,1,1,Ink.White.Alpha(opacity));
        }
        // Turn a circular part of a painting about its axle. The adjacent
        // corners stay on the stationary body of the original illustration.
        public void Wheel(int image,V hub,float radius,float angle,float width,float height)
        {
            const int slices=32;
            Texture(image);Room(slices+1,3*slices);
            int centreIndex=nVert;
            Add(hub,(hub.x/width,hub.y/height),Ink.White);
            for(int k=0;k<slices;k++) {
                float phase=k*Turn/slices;
                V src=hub+Polar(phase,radius);
                Add(hub+Polar(phase+angle,radius),(src.x/width,src.y/height),Ink.White);
                Tri(centreIndex,centreIndex+1+k,centreIndex+1+(k+1)%slices);
            }
        }
        public void Image(int id,float x,float y,float w,float h,float u,float v,float u2,float v2,Ink ink)
        {
            Texture(id);Stamp(x,y,w,h,u,v,u2,v2,ink);
        }
        public void WashImage(int id,float x,float y,float w,float h,float u,float v,float u2,float v2,Ink upper,Ink lower,
            float left=1,float right=1)
        {
            Texture(id);Room(4,6);Four(nVert);
            Add((x,y),(u,v),upper.Alpha(left));Add((x+w,y),(u2,v),upper.Alpha(right));
            Add((x+w,y+h),(u2,v2),lower.Alpha(right));Add((x,y+h),(u,v2),lower.Alpha(left));
        }
        // A wet brush stroke described by a series of left and right edges.
        public void Band(V a,V b,Ink left,Ink right,bool start)
        {
            Room(2,6);int i=nVert;
            Add(a,Solid,left);Add(b,Solid,right);
            if(!start){Tri(i-2,i-1,i+1);Tri(i+1,i,i-2);}
        }
        // One spread supplies two illustrated pages. Fade a narrow strip of
        // bare paper at the edges so it meets the paper underneath.
        static readonly float[] Knots={.003f,.027f,.059f,.94f,.975f,.997f};
        static readonly float[] Opacities={0,.58f,1,1,.58f,0};
        public void Inset(int page,float x,float y,float size)
        {
            Texture(Art.Postcards+page/2);
            int n=Knots.Length,first=nVert;
            Room(n*n,6*(n-1)*(n-1));
            for(int row=0;row<n;row++)for(int col=0;col<n;col++) {
                float u=Knots[col],v=Knots[row];
                int p=first+row*n+col;
                Add((x+u*size,y+v*size),((page%2+u)*.5f,v),Ink.White.Alpha(Opacities[col]*Opacities[row]));
                if(col>0&&row>0) {
                    Tri(p-n-1,p-n,p);Tri(p,p-1,p-n-1);
                }
            }
        }
        public void Glow(float x,float y,float rx,float ry,Ink ink) =>
            Stamp(x-rx,y-ry,2*rx,2*ry,-2,0,-1,1,ink);
        public void Glow(float x,float y,float r,Ink ink) => Glow(x,y,r,r,ink);
        public void Wash(float x,float y,float rx,float ry,Ink ink,int seed=0) =>
            Stamp(x-rx,y-ry,rx*2,ry*2,-4,seed,-3,seed+1,ink);
        public void Stain(float x,float y,float w,float h,Ink ink,int seed=0) =>
            Stamp(x,y,w,h,-6,seed,-5,seed+1,ink);
        public void Oval(float x,float y,float rx,float ry,Ink ink,int steps=0)
        {
            if(steps==0) steps=(int)Clamp((rx+ry)*.48f+7,8,64);
            Room(steps+1,steps*3);
            int start=nVert;
            Add((x,y),Solid,ink);
            float s=Sin(Turn/steps),c=Cos(Turn/steps),a=1,b=0;
            for(int i=0;i<steps;i++) {
                Add((x+rx*a,y+ry*b),Solid,ink);
                Tri(start,start+1+i,start+1+(i+1)%steps);
                float n=a*c-b*s; b=b*c+a*s; a=n;
            }
        }
        public void Dot(float x,float y,float r,Ink ink,int steps=0) => Oval(x,y,r,r,ink,steps);
        public void Gem(float x,float y,float rx,float ry,Ink ink)
            => Quad((x-rx,y),(x,y-ry),(x+rx,y),(x,y+ry),ink);
        public void Line(float x,float y,float u,float v,float width,Ink ink) => Line((x,y),(u,v),width,ink);
        public void Line(V a,V b,float w,Ink ink) => Taper(a,b,w,w,ink,ink);
        public void Taper(V a,V b,float wa,float wb,Ink ca,Ink cb)
        {
            V t=(b-a).Perp.Unit*.5f;
            Quad(a+t*wa,b+t*wb,b-t*wb,a-t*wa,ca,cb,cb,ca);
        }
        public void Ring(float x,float y,float rx,float ry,float w,Ink ink,int n=48)
            => Arc(x,y,rx,ry,0,Turn,w,ink,n);
        public void Ring(float x,float y,float r,float w,Ink ink,int n=48)
            => Ring(x,y,r,r,w,ink,n);
        public void Arc(float x,float y,float rx,float ry,float a,float b,float w,Ink ink,int n=32)
        {
            Room(2*n+2,n*6);
            float dif=(b-a)/n,s=Sin(dif),c=Cos(dif),u=Cos(a),v=Sin(a),r=w*.5f;
            for(int j=0;j<=n;j++) {
                int k=nVert;
                Add((x+(rx-r)*u,y+(ry-r)*v),Solid,ink);
                Add((x+(rx+r)*u,y+(ry+r)*v),Solid,ink);
                if(j>0) { Tri(k-2,k-1,k);Tri(k-1,k+1,k); }
                float f=u*c-v*s; v=v*c+u*s; u=f;
            }
        }
        public void Curve(V a,V b,V c,V d,float w,Ink ink,int n=16) => Brush(a,b,c,d,w,w,w,ink,ink,n);
        // A tapered cubic brush. The three width samples form a quadratic envelope.
        public void Brush(V a,V b,V c,V d,float first,float mid,float last,Ink ca,Ink cb,int n=16)
        {
            Room(2*n+2,n*6); V prev=(d-a).Perp.Unit;
            for(int j=0;j<=n;j++) {
                float t=j/(float)n,u=1-t;
                V p=Bezier(a,b,c,d,t),v=(b-a)*(u*u)+(c-b)*(2*t*u)+(d-c)*(t*t);
                if(Abs(v.x)+Abs(v.y)>.0001f) prev=v.Perp.Unit;
                V delta=prev*(.5f*(u*u*first+2*t*u*mid+t*t*last));
                Ink i=ca.rgba==cb.rgba?ca:ca.To(cb,t);
                int k=nVert;
                Add(p+delta,Solid,i); Add(p-delta,Solid,i);
                if(j>0) { Tri(k-2,k-1,k); Tri(k-1,k+1,k); }
            }
        }
        // Fill the area between two Bezier segments travelling in the same direction.
        public void Silk(V a,V b,V c,V d,V e,V f,V g,V h,Ink left,Ink right,int n=18)
        {
            Room(2*n+2,n*6);
            for(int j=0;j<=n;j++) {
                float t=j/(float)n;
                int k=nVert;
                Add(Bezier(a,b,c,d,t),Solid,left); Add(Bezier(e,f,g,h,t),Solid,right);
                if(j>0) { Tri(k-2,k-1,k); Tri(k-1,k+1,k); }
            }
        }

        readonly Dictionary<char,Glyph> glyphs=new Dictionary<char,Glyph>();
        readonly struct Glyph {
            public readonly float u,v,w,h,dx,dy,advance;
            public Glyph(string[] data) {
                u=int.Parse(data[1]); v=int.Parse(data[2]); w=int.Parse(data[3]); h=int.Parse(data[4]);
                dx=int.Parse(data[5]); dy=int.Parse(data[6]); advance=int.Parse(data[7])/64f;
            }
        }
        float texW,texH,em;
        public Canvas2D(string font)
        {
            foreach(string s in font.Split('\n')) {
                if(s.Length<2) continue;
                string[] d=s.Split(' ');
                if(d[0]=="atlas") { texW=int.Parse(d[1]);texH=int.Parse(d[2]);em=int.Parse(d[3]); }
                else glyphs[(char)int.Parse(d[0])]=new Glyph(d);
            }
        }
        public float Width(string text,float size,float spacing=0)
        {
            if(string.IsNullOrEmpty(text)) return 0;
            float w=-spacing;
            foreach(char c in text) {
                if(glyphs.TryGetValue(c,out var g)) w+=size*g.advance/em+spacing;
                else w+=size+spacing;
            }
            return w;
        }
        public void Text(string text,float x,float y,float size,Ink ink,float spacing=0,float align=.5f)
        {
            if(ink.A==0 || m.alpha<=0 || string.IsNullOrEmpty(text)) return;
            Texture(0);
            if(align!=0) x-=Width(text,size,spacing)*align;
            float scale=size/em;
            foreach(char c in text) {
                if(!glyphs.TryGetValue(c,out var g)) { x+=size+spacing; continue; }
                if(c!=' ') Stamp(x+g.dx*scale,y+g.dy*scale,g.w*scale,g.h*scale,
                    2+g.u/texW,g.v/texH,2+(g.u+g.w)/texW,(g.v+g.h)/texH,ink);
                x+=g.advance*scale+spacing;
            }
        }
    }
}
