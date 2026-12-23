using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        partial void LuoshanProp(Prop a)
        {
            d.At(a.x, a.y, a.s);
            switch (a.kind) {
                case Feature.TrainStop:
                    // The two cast-iron feet and the empty enamel sign are on the same plate.
                    d.Picture(LuoStation, -369, -426, 738, 492);
                    d.Text("罗山路", -124, -219, 24, (Ink)0x354f47, 4);
                    break;
                case Feature.Cycle:
                    const float size = .142f;
                    d.Image(Art.Id("InkShowPier"), -466 * size, -815 * size, 1024 * size, 941 * size,
                        0, 0, 1024f / 1672, 1, Ink.White);
                    break;
                case Feature.Rooftop:
                    LuoWindowLight(a.bit);
                    break;
                case Feature.Maple:
                    LuoGinkgo(a);
                    break;
            }
            d.Pop();
        }

        void LuoWindowLight(int bit)
        {
            bool home = bit == 1;
            float light = LuoResponse(bit);
            // The interior brightens inside its painted sash. The player and
            // the response diamond stand to the right, in the open air.
            // Leave a band of open sky under the optional high step at y=20.
            float width = home ? 332 : 256;
            float height = home ? width * 2 / 3 : 132;
            float x = home ? -3 : 69;
            float y = -height * .93f;
            int painting = home ? LuoLampRoom : LuoStudio;
            Ink wall = Ink.White.To(LuoIndigo, .33f * LuoNightfall);
            d.Image(painting, x, y, width, height, 0, 0, 1, 1, wall);
            float u = home ? .405f : .410f, u2 = home ? .806f : .603f;
            float v = home ? .328f : .46f, v2 = home ? .693f : .687f;
            Ink glass = ((Ink)0x687987).To(Ink.White, light);
            d.Image(painting, x + width * u, y + height * v, width * (u2 - u), height * (v2 - v),
                u, v, u2, v2, glass);

            float lx = x + width * (home ? .627f : .543f);
            float ly = y + height * (home ? .585f : .517f);
            d.Glow(lx, ly, width * .14f, height * .21f, LuoHoney.Alpha(.77f * light));
            d.Glow(lx, ly, 6.5f, 4, Cream.Alpha(.93f * light));
            if (!home) {
                // Vase foot is at (.38,.97) on its sheet. Rest it on the
                // painted bench and keep the red ribbon clear of the marker.
                float vase = x + width * .84f, bench = y + height * .802f;
                d.At(vase, bench, 1, .009f * Sin(LuoTime * 1.45f));
                d.Image(LuoBouquet, -27, -68, 71, 70, 0, 0, 1, 1,
                    ((Ink)0xd4c4b8).To(Ink.White, light));
                d.Pop();
            }
        }

        void LuoGinkgo(Prop a)
        {
            bool mirror = a.x < 4500;
            float width = a.x > 10700 ? 518 : 435;
            float height = width * 2 / 3;
            float sway = .009f * Sin(LuoTime * .92f + a.x);
            d.Push(mirror ? 149 : 0, 2, mirror ? -1 : 1, 1, sway);
            d.Image(BundGinkgo, -width * .45f, -height * .984f, width, height,
                0, 0, 1, 1, Ink.White.To(LuoIndigo, LuoNightfall * .52f));
            d.Pop();
        }

        void LuoBirdWindow()
        {
            // A low garden wall behind the walking plane. The sill meets the
            // bird's toes at x=5600 and leaves the way up through the leaves open.
            d.Push(5600, 585);
            d.Image(LuoLampRoom, -236, -189, 392, 261, 0, 0, 1, 1, (Ink)0xe0e3cc);
            d.Gradient(-78, -107, 158, 103, (Ink)0x525e59, (Ink)0x898d76);
            d.Glow(-13, -40, 74, 50, LuoHoney.Alpha(.24f + .21f * LuoResponse(2)));
            d.Image(LuoCasement, -82, -113, 174, 122, 0, 0, 1, 1, (Ink)0xf9ebcd);
            d.Pop();
        }
    }
}
