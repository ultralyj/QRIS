using static System.MathF;
using static Qris.Q;

namespace Qris
{
    public sealed partial class Painter
    {
        partial void LuoshanBreeze()
        {
            if (p.book.quiet || p.ending > 0) return;
            if (Seen(4170, 320)) LuoLeaves(4087, 393, .85f, 0);
            if (Seen(5260, 445)) LuoLeaves(5100, 585, 1.2f, Bell(LuoResponse(2)));
        }

        void LuoLeaves(float treeX, float rootY, float scale, float flutter)
        {
            // Loose fans drift downwind of the boughs. The bird's first
            // wingbeats briefly lift the leaves in the court behind her.
            for (int i = 0; i < 7; i++) {
                int seed = (int)treeX + i * 97;
                float u = Fract(t * Range(seed, .09f, .14f) + Hash(seed + 1));
                float phase = t * 1.36f + seed;
                float dx = Range(seed + 2, -114, 106) + 202 * u
                    + (13 + flutter * 19) * Sin(phase + 3 * u);
                float dy = Range(seed + 3, -273, -174) + 175 * u * u
                    + 9 * Sin(phase) - 26 * flutter;
                float x = treeX + dx * scale, y = rootY + dy * scale;
                float clear = Smooth(42, 111, Abs(x - p.x));
                float alpha = (.29f + .51f * clear) * Bump(0, .13f, .75f, 1, u);
                float size = Range(seed + 4, .68f, 1.03f) * scale;
                d.Push(x, y, size * (.6f + .28f * Sin(phase)), size,
                    .64f * Sin(phase + i) + u * 1.6f, alpha);
                Ink fan = ((Ink)0xc98636).To((Ink)0xf9d37a, Hash(seed + 5));
                d.Silk((0,1),(-2,-1),(-5.4f,-1.4f),(-5,-4.6f),
                    (0,1),(.2f,-1),(-1,-5),(-.4f,-5.3f),fan,fan.To(Butter,.46f),6);
                d.Silk((0,1),(.2f,-1),(.3f,-4),(.45f,-5.2f),
                    (0,1),(2,-.5f),(5.2f,-2),(5.3f,-4.3f),fan,fan.To(Butter,.63f),6);
                d.Line(0, 1, .9f, 4, .7f, (Ink)0x997448);
                d.Pop();
            }
        }
    }
}
