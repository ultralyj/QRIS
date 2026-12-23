using System.Collections.Generic;
using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public static partial class Art
    {
        static partial void AddBund(List<string> names)
        {
            names.AddRange(new[] { "InkBundWharf", "InkBundMill", "InkBundLaunch", "InkBundMaple",
                "InkBundGinkgo", "InkBundMast", "InkBundArbour", "InkBundSamara" });
        }
    }

    public sealed partial class Painter
    {
        static readonly int BundWharf = Art.Id("InkBundWharf");
        static readonly int BundMill = Art.Id("InkBundMill");
        static readonly int BundLaunch = Art.Id("InkBundLaunch");
        static readonly int BundMaple = Art.Id("InkBundMaple");
        static readonly int BundGinkgo = Art.Id("InkBundGinkgo");
        static readonly int BundMast = Art.Id("InkBundMast");
        static readonly int BundArbour = Art.Id("InkBundArbour");
        static readonly int BundSamara = Art.Id("InkBundSamara");
        static readonly Ink RiverJade = 0x799d92, RiverGold = 0xffdc94;

        float RiverTime => p.book.quiet ? 0 : t;

        partial void RiverTerraces()
        {
            // The facing bank follows the plate's low horizon. These are all
            // world positions, including on the high lifts and the close-up.
            float tide = p.camY + 364 / p.zoom;
            float shoreScroll = p.camX * .47f;
            d.Gradient(left, tide - 17, right - left, 172,
                RiverJade.Alpha(0), RiverJade.Alpha(.36f));

            RiverQuay(shoreScroll + 977, tide, .57f, false, .69f);
            RiverMill(shoreScroll + 2305, tide - 12, .34f);
            RiverQuay(shoreScroll + 3630, tide + 10, .47f, true, .64f);
            RiverMill(shoreScroll + 4400, tide - 6, .24f);

            float time = RiverTime;
            // Ripples move across the paper in short, broken strokes.
            int first = (int)Floor((left - shoreScroll - 160) / 107);
            int last = (int)Ceiling((right - shoreScroll + 160) / 107);
            for (int i = first; i <= last; i++) {
                int seed = 53 * i;
                float u = Fract(time * .16f + Hash(seed));
                float x = i * 107 + shoreScroll + Range(seed + 1, -38, 38) + 29 * u;
                float y = tide + Range(seed + 2, -7, 105);
                float w = Range(seed + 3, 14, 85);
                d.Brush((x-w,y), (x-w*.4f,y+2), (x+w*.2f,y-2), (x+w,y),
                    .1f, 3.4f, .1f, Cream.Alpha(.64f * Bell(u)), RiverGold.Alpha(.2f * Bell(u)), 10);
            }

            // One launch passes each section of the bank. Repeat off-camera
            // over a long course so there is no jump at a loop boundary.
            float boat = shoreScroll + time * 14 + 277;
            int lap = (int)Floor((left - boat - 220) / 3170);
            for (int j = lap; boat + j * 3170 < right + 220; j++) {
                float x = boat + j * 3170;
                if (!Seen(x, 215)) continue;
                RiverLaunch(x, tide + 26 + 1.2f * Sin(time * 1.5f));
            }
        }

        void RiverMill(float x, float y, float scale)
        {
            if (!Seen(x, 768 * scale)) return;
            d.At(x, y, scale, opacity:.60f);
            d.Picture(BundMill, -768, -820, 1536, 1024);
            float sheen = .23f + .1f * Sin(.84f * RiverTime);
            d.Glow(-23, -180, 79, 68, RiverGold.Alpha(sheen));
            d.Glow(-23, 63, 68, 8, RiverGold.Alpha(sheen));
            d.Pop();
        }

        void RiverQuay(float x, float y, float scale, bool mirror, float opacity)
        {
            if (!Seen(x, 768 * scale)) return;
            d.Push(x, y, mirror ? -scale : scale, scale, opacity:opacity);
            d.Picture(BundWharf, -768, -913, 1536, 1024);
            float glow = .17f + .055f * Sin(RiverTime * .63f + x - p.camX * .47f);
            d.Glow(455, -291, 78, 68, RiverGold.Alpha(glow));
            d.Glow(207, -161, 62, 54, RiverGold.Alpha(glow));
            d.Pop();
        }

        void RiverLaunch(float x, float y)
        {
            float time = RiverTime;
            d.At(x, y, 1, .006f * Sin(time * 1.12f), .77f);
            // Broken bands mirror the hull and windows across the waterline.
            for (int j = 0; j < 6; j++) {
                float depth = j / 6f;
                float offset = (2 + 5 * depth) * Sin(2 * time - j * .94f);
                d.Image(BundLaunch, -80 + offset, 1 + j * 3.1f, 160, 2.4f,
                    0, .96f - .78f * depth, 1, .96f - .78f * (j + 1) / 6,
                    Paper.Alpha(.36f * (1 - depth)));
            }
            d.Picture(BundLaunch, -80, -38, 160, 39.7f);
            for (int j = 0; j < 4; j++) {
                float u = Fract(time * .19f + j * .25f);
                float wake = -67 - 118 * u, depth = 1 + 9 * u;
                d.Brush((wake-21,depth), (wake-10,depth+2), (wake+10,depth-1), (wake+27,depth),
                    .2f, 2.8f, .1f, Paper.Alpha(.82f * Bell(u)), RiverJade.Alpha(.65f * Bell(u)), 9);
            }
            d.Pop();
        }
    }
}
