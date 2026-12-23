using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        partial void RiverProp(Prop a)
        {
            d.At(a.x, a.y, a.s);
            switch (a.kind) {
                case Feature.Maple:
                    RiverTree(a);
                    break;
                case Feature.Gate:
                    RiverLights(a);
                    break;
                case Feature.MoonDoor:
                    RiverMoonDoor();
                    break;
            }
            d.Pop();
        }

        void RiverTree(Prop a)
        {
            bool ginkgo = a.x == 2140 || a.x == 5670 || a.x == 10140;
            bool mirror = a.x == 8660 || a.x == 2140;
            float phase = RiverTime * .73f + a.x * .07f;
            float gust = .009f * Sin(phase) + .004f * Sin(phase * 2.1f);
            float w = ginkgo ? 558 : 658;
            float h = w * 2 / 3;
            // Root flare measured on the two plates. Rotate about the roots
            // so the tree keeps its footing as its long bough leans.
            float root = ginkgo ? .45f : .30f;
            float baseY = -h * (ginkgo ? .984f : .945f);
            d.Push(a.x == 5670 ? 104 : 0, 2, mirror ? -1 : 1, 1, gust);
            // Continuous shear between the tips and the still trunk. The
            // ends of two adjacent strips always meet at the same height.
            const int strips = 12;
            float height = RiverBend(-root, phase);
            for (int i = 0; i < strips; i++) {
                float u = i / (float)strips, next = (i + 1) / (float)strips;
                float nextHeight = RiverBend(next - root, phase);
                d.Grade((u - root) * w, height, (nextHeight - height) / (w / strips), 1);
                d.Image(ginkgo ? BundGinkgo : BundMaple, 0, baseY, w / strips, h,
                    u, 0, next, 1, Ink.White);
                d.Pop();
                height = nextHeight;
            }
            d.Pop();
        }

        static float RiverBend(float distance, float phase)
            => distance * distance * (11 * Sin(phase * 1.57f - 4 * distance)
                + 4 * Sin(phase * 2.43f + distance));

        // The cable is a quadratic sag. Its cubic representation has linear
        // x(t), so the existing marker strings meet it at their world x.
        const float RiverSpan = 501, RiverHook = -373, RiverSag = 76;
        static float RiverCableY(float x) => RiverHook + RiverSag * (1 - Sq(x / RiverSpan));

        void RiverLights(Prop gate)
        {
            const float third = RiverSpan / 3;
            float controlY = RiverHook + RiverSag * 4 / 3;
            Ink cable = ((Ink)0x72583e).Alpha(.83f);
            d.Curve((-RiverSpan,RiverHook), (-third,controlY), (third,controlY),
                (RiverSpan,RiverHook), 2.0f, cable, 42);
            for (int side = -1; side <= 1; side += 2) {
                d.Push(side * RiverSpan, 0, -side, 1);
                // Crop's pole axis is 17% from left; lamp centre is at 83%.
                d.Picture(BundMast, -24, -412, 147, 418);
                d.Glow(97, -350, 50, RiverGold.Alpha(.47f));
                d.Pop();
            }

            foreach (var note in s.marks) {
                if (note.kind != Sign.Note || note.order == 0) continue;
                float x = (note.x - gate.x) / gate.s;
                float y = RiverCableY(x);
                float end = (note.y - gate.y - 258) / gate.s;
                d.Line(x, y, x, end, 1.7f, cable);
                d.Dot(x, y, 3.1f, Gold);
                // Each span picks up its suspended responder's light.
                for (int j = 0; j < 4; j++) {
                    float lampX = x + (j - 1.5f) * 68;
                    float a = RiverTime * 1.21f + j * .61f + note.order;
                    d.At(lampX, RiverCableY(lampX), 1, .075f * Sin(a));
                    float drop = j == 1 ? 19 : 12;
                    d.Line(0, 0, 0, drop, 1.2f, cable);
                    d.Oval(0, drop+3, 3.1f, 4.5f, RiverGold.To(Cream, note.lit), 12);
                    d.Glow(0, drop+3, 17 + 12 * note.lit, RiverGold.Alpha(.36f + .48f * note.lit));
                    d.Pop();
                }
            }
        }

        // Radii vary over the painted rim;
        // the points are bulb centres in the 1254-square source painting.
        static readonly V[] RiverDoorBulbs = {
            (841,129), (943,191), (1008,252), (1069,316), (1120,404),
            (1154,489), (1174,587), (1180,683), (1169,768), (1141,861), (1102,945)
        };

        void RiverMoonDoor()
        {
            const float k = .394f;
            d.Push(-605 * k, -1222 * k, k, k);
            d.Picture(BundArbour, 0, 0, 1254, 1254);
            for (int j = 0; j < RiverDoorBulbs.Length; j++) {
                V bulb = RiverDoorBulbs[j];
                float afterKiss = Smooth(1.18f, 2.45f, p.ending - (10 - j) * .055f);
                float flame = .44f + .07f * Sin(RiverTime + j * .57f) + .43f * afterKiss;
                d.Glow(bulb.x, bulb.y, 44 + 14 * afterKiss, RiverGold.Alpha(flame));
            }
            d.Pop();
        }

        partial void RiverFront()
        {
            if (p.book.quiet) return;
            // Close seeds only drift above a tree or along the OUTSIDE of the
            // arch. The ground silhouette and the couple stay unobstructed.
            foreach (var prop in s.props) {
                if (prop.kind != Feature.Maple || (prop.x != 35 && prop.x != 8660)
                    || !Seen(prop.x, 580)) continue;
                for (int j = 0; j < 3; j++) {
                    float u = Fract(t * .147f + j * .34f + prop.x * .013f);
                    float side = prop.x == 8660 ? -1 : 1;
                    float x = prop.x + side * prop.s * (196 + 168 * u + 19 * Sin(2 * Turn * u + j));
                    float y = prop.y + prop.s * (-265 + 165 * u + 10 * Cos(Turn * u));
                    RiverSeed(x, y, u, j, 14);
                }
            }

            if (p.ending <= 1 || !Seen(s.Exit.x, 400)) return;
            for (int j = 0; j < 5; j++) {
                float u = Sat((p.ending - 1.1f - j * .24f) / 2.3f);
                if (u <= 0 || u >= 1) continue;
                float side = j % 2 == 0 ? 1 : -1;
                float x = s.Exit.x + side * (110 + 128 * u + 20 * Sin(Turn*u+j));
                float y = s.Exit.y - 121 - 188 * u + 16 * Sin(Turn*u+j);
                RiverSeed(x, y, u, j, 18);
            }
        }

        void RiverSeed(float x, float y, float progress, int index, float width)
        {
            float turn = progress * 2 * Turn + index;
            d.Push(x, y, .22f + .78f * Abs(Cos(turn)), 1,
                -.32f + .78f * Sin(turn * .7f), .88f * Bell(progress));
            d.Picture(BundSamara, -width * .35f, -width * .7f, width, width);
            d.Pop();
        }
    }
}
