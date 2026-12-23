using System;
using static System.MathF;
using static Qris.Q;
namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int MeadowSoil = Art.Id("InkMeadowBank");
        static readonly int MeadowRock = Art.Id("InkMeadowHeadland");
        static readonly int MeadowRoots = Art.Id("InkMeadowRoots");

        void Cliff(Ledge g,int n)
        {
            if (s.id == 7 && g.kind == Land.Lawn) {
                MeadowShore(g, n);
                return;
            }
            float w=g.w;
            Ink a=mid,b=night;
            d.Gradient(0,0,w,698,a,b);
            d.Stain(0,5,w,525,night.Alpha(.64f),n%13);
            for(int j=0;j<w/51;j++){
                int k=n+14*j;
                float x=Range(k,3,w-34),z=Range(k+1,27,185);
                Ink h=a.To(night,Hash(k+4));
                d.Triangle((x,4),(x+Range(k+2,15,47),2),(x+Range(k+3,-3,42),z),
                    h.Alpha(.67f),h.Alpha(.33f),b.Alpha(.1f));
                if(j%2==0)d.Wash(x,24,65,43,a.Alpha(.72f),j);
            }
        }

        // Follow the actual contact points so a change of grade does not
        // introduce a second lip, vertical crack, or mismatched soil layers.
        Ledge MeadowEnd(Ledge g, bool rightward)
        {
            while (true) {
                Ledge next = null;
                foreach (var lawn in s.ledges) {
                    if (lawn.kind != Land.Lawn || lawn.move != MoveKind.Still || lawn.w <= 0) continue;
                    bool touches = rightward
                        ? lawn.X == g.Right && lawn.Y == g.Top(g.Right)
                        : lawn.Right == g.X && lawn.Top(lawn.Right) == g.Y;
                    if (touches) { next = lawn; break; }
                }
                if (next == null) return g;
                g = next;
            }
        }

        void MeadowShore(Ledge g, int seed)
        {
            var first = MeadowEnd(g, false);
            var last = MeadowEnd(g, true);
            float span = last.Right - first.X;
            bool islet = first == last && span < 750;
            if (islet) {
                float height = g.w * Range(seed, .64f, .81f);
                bool reverse = g.X > 8000;
                d.WashImage(MeadowRock, -g.w * .025f, -height * .224f,
                    g.w * 1.05f, height, reverse ? 1 : 0, 0, reverse ? 0 : 1, 1,
                    Ink.White, (Ink)0xc0d5d1);
            } else {
                // Each image patch spans one continuous portion of the bluff.
                // At a slope joint both sides sample the same pigment column.
                float begin = first.X - 22, end = last.Right + 22;
                float from = g == first ? begin : g.X;
                float to = g == last ? end : g.Right;
                float height = span > 2200 ? 790 : 680;
                bool reverse = first.X > 0 && last.Right < s.Exit.x;
                // Keep the thin, broken edge of a bluff in scale even on the
                // longest banks. Broader central washes can expand freely.
                float cap = Min(159, span * .2f);
                Piece(begin, begin + cap, 0, .132f);
                Piece(begin + cap, end - cap, .132f, .868f);
                Piece(end - cap, end, .868f, 1);
                // Each root bed can cross a grade joint. Its outer edges dry
                // into the underlying bank and leave the broken end caps bare.
                int beds = Math.Max(1, (int)Round(span / 1230));
                // The source fades over roughly a tenth of its width.
                // Let both neighbours run past the join into solid pigment.
                float inset = Min(32, span * .08f);
                float cell = (span - 2 * inset) / beds;
                float BedEdge(int i) => first.X + inset + cell * i +
                    (i > 0 && i < beds ? cell * Range((int)first.X + i * 71, -.14f, .14f) : 0);
                for (int i = 0; i < beds; i++) {
                    int k = (int)first.X + i * 43;
                    float edge = BedEdge(i), finish = BedEdge(i + 1);
                    float x = edge - (i > 0 ? .17f : .048f) * cell;
                    float endX = finish + (i + 1 < beds ? .17f : .048f) * cell;
                    float width = endX - x;
                    float h = Min(width, 1250) * Range(k + 4, .19f, .245f);
                    float enter = i == 0 ? edge : edge - .046f * cell;
                    float solid = i == 0 ? edge + 68 : edge + .048f * cell;
                    // Overlap the painted part, not the pale perimeter of
                    // the sheet. The previous bed stays visible under it.
                    Strip(enter, solid, 0, 1);
                    if (i == beds - 1) {
                        Strip(solid, finish - 68, 1, 1);
                        Strip(finish - 68, finish, 1, 0);
                    } else Strip(solid, endX, 1, 1);

                    void Strip(float start, float stop, float near, float far) {
                        float a = Max(start, from), b = Min(stop, to);
                        if (b <= a) return;
                        float u = (a - x) / width, v = (b - x) / width;
                        float Fade(float at) => Lerp(near, far, (at - start) / (stop - start));
                        d.WashImage(MeadowRoots, a - g.X, -h * .385f, b - a, h,
                            reverse ? 1 - u : u, 0, reverse ? 1 - v : v, 1,
                            (Ink)0xf7ffe5, ((Ink)0xb4bdb1).Alpha(.47f), Fade(a), Fade(b));
                    }
                }
                void Piece(float x, float right, float u0, float u1) {
                    float a = Max(from, x), b = Min(to, right);
                    if (b <= a) return;
                    float u = Lerp(u0, u1, (a - x) / (right - x));
                    float v = Lerp(u0, u1, (b - x) / (right - x));
                    d.WashImage(MeadowSoil, a - g.X, -height * .255f, b - a, height,
                        reverse ? 1 - u : u, 0, reverse ? 1 - v : v, 1,
                        (Ink)0xf4ffea, (Ink)0x8ba9a4);
                }
            }
        }
    }
}
