using System;
using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int MeadowHerbs = Art.Id("InkMeadowHerbs");
        static readonly int MeadowSward = Art.Id("InkMeadowSward");
        static readonly int MeadowCopse = Art.Id("InkMeadowGrove");

        // Authored flower patches may straddle a slope or overhang a drop.
        // Lay their bases only on the portion of each lawn beneath the patch.
        void MeadowPatch(Prop patch)
        {
            float radius = 239 * patch.s;
            foreach (var lawn in s.ledges) {
                if (lawn.kind != Land.Lawn) continue;
                float x = Max(lawn.X + 12, patch.x - radius);
                float end = Min(lawn.Right - 12, patch.x + radius);
                if (end - x < 64 || Abs(lawn.Top(patch.x) - patch.y) > 32) continue;
                d.Grade(x, lawn.Top(x), lawn.dy / lawn.w, 1);
                MeadowGrass(0, 1, end - x, (int)patch.x * 3, 55);
                d.Pop();
            }
        }

        void MeadowGrass(float x, float y, float w, int seed, float height)
        {
            int count = Math.Max(1, (int)(w / 150));
            float cell = w / count;
            for (int i = 0; i < count; i++) {
                int k = seed + 37 * i;
                float at = x + cell * (i + Range(k, .39f, .61f));
                float width = Min(cell, Range(k + 5, 108, 198));
                float h = height * Range(k + 6, 1.12f, 1.73f);
                float sway = p.book.quiet ? 0 : .021f * Sin(t * 1.31f + k);
                d.At(at, y + 3, 1, sway);
                d.Image(MeadowSward, -width * .5f, -h * .81f, width, h,
                    0, .24f, 1, .81f, Ink.White);
                d.Pop();
            }
            for (int i = 0; i < count; i++) {
                int k = seed + 37 * i;
                if (Hash(k + 9) > .68f) continue;
                float at = x + cell * (i + Range(k, .30f, .70f));
                float flowers = Min(cell * .42f, height * Range(k + 7, .88f, 1.66f));
                float sway = p.book.quiet ? 0 : .029f * Sin(t * 1.31f + k);
                MeadowWildflowers(at, y + 2, flowers, k, sway, Ink.White);
            }
        }

        void MeadowWildflowers(float x, float y, float width, int seed, float angle, Ink tint)
        {
            int variety = (int)(Hash(seed + 3) * 2.99f);
            float h = width * 1.18f;
            float u = variety / 3f;
            d.At(x, y, 1, angle);
            d.Image(MeadowHerbs, -width * .5f, -h * .83f, width, h,
                u, .21f, u + 1f / 3, .80f, tint);
            d.Pop();
        }

        void MeadowGrove()
        {
            for (int i = -1; i <= 7; i++) {
                int seed = i * 71 + 19;
                float x = Lerp(i * 2260 + Range(seed, -347, 416), p.camX, .46f);
                float w = Range(seed + 1, 305, 493);
                if (!Seen(x, w * .51f)) continue;
                float y = 722 + (p.camY - 420) * .87f + Range(seed + 2, -29, 38);
                float h = w * 2 / 3;
                bool reverse = i % 2 == 0;
                d.Image(MeadowCopse, x - w * .5f, y - h * .79f, w, h,
                    reverse ? 1 : 0, 0, reverse ? 0 : 1, 1, Ink.White.Alpha(.47f));
            }
        }

        void MeadowNear()
        {
            float scroll = p.camX * 1.32f;
            for (int i = -1; i < 26; i++) {
                int seed = i * 64 + 57;
                float x = i * 772 + Range(seed, -142, 142) - scroll + 800;
                if (x < -210 || x > 1810) continue;
                float y = 1047 + Range(seed + 1, -23, 75);
                float sway = .015f * Sin(t * 1.07f + i);
                MeadowWildflowers(x, y, Range(seed + 2, 169, 252), seed, sway,
                    ((Ink)0x759c88).Alpha(.69f));
            }
        }
    }
}
