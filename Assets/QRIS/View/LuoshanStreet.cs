using System.Collections.Generic;
using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public static partial class Art
    {
        static partial void AddLuoshan(List<string> names)
        {
            names.AddRange(new[] {
                "InkLuoStation", "InkLuoLampRoom", "InkLuoCasement", "InkLuoStudio",
                "InkLuoBouquet", "InkLuoLane", "InkLuoCloud", "InkLuoNight"
            });
        }
    }

    public sealed partial class Painter
    {
        static readonly int LuoStation = Art.Id("InkLuoStation"), LuoLampRoom = Art.Id("InkLuoLampRoom"),
            LuoCasement = Art.Id("InkLuoCasement"), LuoStudio = Art.Id("InkLuoStudio"),
            LuoBouquet = Art.Id("InkLuoBouquet"), LuoLane = Art.Id("InkLuoLane"),
            LuoCloud = Art.Id("InkLuoCloud"), LuoNight = Art.Id("InkLuoNight");
        static readonly Ink LuoIndigo = 0x738399, LuoHoney = 0xffcf82;
        V luoWorldOrigin;
        float luoPixelScale;

        float LuoTime => p.book.quiet ? 0 : t;

        float LuoResponse(int bit)
        {
            foreach (var mark in s.marks)
                if (mark.bit == bit && !mark.end) return mark.lit;
            return 0;
        }

        float LuoNightfall => LuoResponse(4) * Lerp(.09f, 1, Smooth(6540, 8880, p.camX));

        partial void LuoshanStreet()
        {
            // The photo lens can crop and enlarge the follow camera's page.
            luoWorldOrigin = d.Project((0, 0));
            luoPixelScale = (d.Project((256, 0)).x - luoWorldOrigin.x) / 256;
            float dusk = LuoNightfall;
            float depth = Smooth(450, 9750, p.camX);
            // The night panorama is full bleed. Keep its moon in frame when the
            // camera follows the player down the last roofs and in to supper.
            float height = (bottom - top) * 1.09f;
            float width = height * (2022f / 778);
            float x = left - (width - (right - left)) * Lerp(.10f, .26f, depth);
            float y = top - height * .045f;
            if (dusk > .002f) {
                d.Picture(LuoNight, x, y, width, height, dusk);
                // Lights pass along the tiny viaduct printed into the night plate.
                for (int j = 0; j < 7; j++) {
                    float u = Fract(LuoTime * .079f - j * .015f);
                    float trainX = x + width * Lerp(.716f, .910f, u);
                    float trainY = y + height * Lerp(.866f, .869f, u);
                    d.Glow(trainX, trainY, 4.6f / p.zoom, 2.3f / p.zoom,
                        LuoHoney.Alpha(.8f * dusk * Bump(0, .1f, .89f, 1, u)));
                }
            }

            float cloud = Bump(430, 2700, 6680, 9050, p.camX) * (1 - dusk);
            if (cloud > .002f) {
                float cx = Lerp(right, left, .12f + depth * .35f) + 14 * Sin(LuoTime * .062f);
                float cy = top + (bottom - top) * (.18f + .08f * depth);
                d.Picture(LuoCloud, cx - 402 / p.zoom, cy - 155 / p.zoom, 804 / p.zoom,
                    310 / p.zoom, .62f * cloud);
            }

            LuoNeighbourhood(1140, 760, 734, false, dusk);
            LuoNeighbourhood(3350, 720, 790, true, dusk);
            LuoNeighbourhood(5590, 660, 820, false, dusk);
            LuoNeighbourhood(7570, 555, 970, true, dusk);
            LuoNeighbourhood(9080, 691, 780, false, dusk);

            // This is the sill from which the existing bird marker takes flight.
            if (Seen(5584, 195)) LuoBirdWindow();
        }

        void LuoNeighbourhood(float at, float baseY, float width, bool mirror, float dusk)
        {
            float x = Lerp(at, p.camX, .39f);
            float dry = 1 - Smooth(.28f, .96f, dusk);
            if (dry <= .002f || !Seen(x, width * .51f)) return;
            float dayBase = baseY + (p.camY - 385) * .56f + 45;
            float y = Lerp(dayBase, bottom - 32 / p.zoom, dusk);
            float h = width / 3;
            d.Push(x, y, mirror ? -1 : 1, 1);
            Ink tint = Ink.White.To(LuoIndigo, .72f * dusk).Alpha(.64f * dry);
            d.Wash(width * .02f, -h * .035f, width * .53f, h * .146f,
                ((Ink)0xb5aa82).Alpha(.32f * dry), 31);
            d.Image(LuoLane, -width / 2, -h, width, h, 0, 0, 1, 1, tint);
            d.Pop();
        }
    }
}
