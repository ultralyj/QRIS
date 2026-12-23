using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        void LuoshanRoof(float width, int seed)
        {
            // Ground has already put local (0,0)..(width,0) on the collision
            // segment. Inset the entire facade so neither end suggests extra footing.
            float dusk = LuoNightfall;
            V corner = d.Project((0, 0));
            float screenY = corner.y;
            float roofX = (corner.x - luoWorldOrigin.x) / luoPixelScale;
            float welcome = LuoResponse(4) * Smooth(7100, 7480, roofX)
                * Smooth(roofX - 940, roofX - 240, p.camX);
            float storey = Range(seed, 114, 143);
            int bays = (int)Max(1, Round((width - 12) / 156));
            float bay = (width - 12) / bays;
            bool celadon = Hash(seed + 13) > .54f;
            Ink tint = ((Ink)0xf0e5d4).To((Ink)0x8896b2, dusk);
            int first = (int)Max(0, Floor((-screenY / luoPixelScale - 12) / storey));
            int last = (int)Min(12, Ceiling(((900 - screenY) / luoPixelScale - 12) / storey));
            for (int row = first; row < last; row++) {
                float y = 12 + row * storey;
                // Sample uninterrupted plaster below the windows of the two
                // buildings. Each elevation has a continuous wall and drainpipe.
                int wall = celadon ? LuoStudio : LuoLampRoom;
                float u = celadon ? .430f : .360f, u2 = celadon ? .752f : .902f;
                float v = celadon ? .730f : .748f, v2 = celadon ? .905f : .838f;
                d.Image(wall, 6, y, width - 12, storey, u, v, u2, v2, tint);
                d.Gradient(6, y, width - 12, storey,
                    ((Ink)0x555761).Alpha(.30f + dusk * .16f), ((Ink)0x6c6763).Alpha(.14f));
                for (int j = 0; j < bays; j++) {
                    int choice = seed + 43 * j;
                    bool balcony = row % 3 == 1 && j == (seed / 7) % bays;
                    bool curtain = !balcony && Hash(choice) > .52f;
                    float x = 6 + (j + .5f) * bay;
                    float w = bay * (balcony ? .83f : curtain ? .62f : .48f);
                    float h = balcony ? 86 : curtain ? 63 : 58;
                    float sill = y + storey * .83f;
                    if (balcony)
                        d.Image(LuoLane, x - w / 2, sill - h, w, h, .361f, .373f, .534f, .721f, tint);
                    else if (curtain)
                        d.Image(LuoLampRoom, x - w / 2, sill - h, w, h, .394f, .307f, .824f, .741f, tint);
                    else
                        d.Image(LuoLane, x - w / 2, sill - h, w, h, .623f, .667f, .672f, .839f, tint);
                    if (welcome > .002f && row == 0 && j == bays / 2) {
                        float gx = x + (curtain ? .056f : -.12f) * w, gy = sill - .40f * h;
                        d.Glow(gx, gy, .39f * w, .49f * h, LuoHoney.Alpha(welcome * .85f));
                        d.Glow(gx, gy, 7, 5.5f, Cream.Alpha(welcome * .88f));
                    }
                }
                d.Fill(6, y + storey - 2, width - 12, 2, night.Alpha(.31f));
            }
            float body = Max(0, last * storey);
            d.Fill(4.5f, 10, 2.5f, body, night.Alpha(.85f));
            d.Fill(width - 7, 10, 2.5f, body, night.Alpha(.87f));
            float pipe = Hash(seed + 2) > .55f ? 14 : width - 17;
            d.Fill(pipe, 11, 3.7f, body, night.Alpha(.65f));
            d.Fill(pipe + .8f, 11, 1.2f, body, Ink.Paper.Alpha(.51f));

            // A pale worn arris, a broken terracotta face and its shadow read
            // as one contact edge even against the light sky or a lit window.
            Ink coping = ((Ink)0xc38167).To((Ink)0x8a7178, dusk);
            Ink glint = ((Ink)0xffe1a5).To((Ink)0xf3d8ac, dusk);
            d.Fill(0, 0, width, 12, night);
            d.Gradient(1, 2, width - 2, 7, coping.To(glint, .35f), coping);
            int tiles = (int)Max(2, Round(width / 46));
            for (int j = 0; j < tiles; j++) {
                float start = j * width / tiles;
                float end = (j + 1) * width / tiles;
                float chip = Range(seed + 43 * j, .12f, .51f);
                d.Line(start + 1, 2.8f, Lerp(start, end, chip), 2.8f, 1, glint.Alpha(.78f));
                if (j > 0) d.Line(start, 2, start - 1, 8, 1.2f, night.Alpha(.81f));
            }
            d.Fill(0, 0, width, 2.2f, glint);
            d.Fill(0, 1.8f, 2, 7, glint);
            d.Fill(width - 2, 1.8f, 2, 7, glint);
        }
    }
}
