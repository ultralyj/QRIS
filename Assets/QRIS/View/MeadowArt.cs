using System.Collections.Generic;
using static System.MathF;

namespace Qris
{
    public static partial class Art
    {
        static partial void AddMeadow(List<string> names)
        {
            names.AddRange(new[] {
                "InkMeadowBank", "InkMeadowMaple", "InkMeadowHeadland",
                "InkMeadowHerbs", "InkMeadowSward", "InkMeadowGrove", "InkMeadowRoots"
            });
        }
    }

    public sealed partial class Painter
    {
        static readonly int MeadowMaple = Art.Id("InkMeadowMaple");

        // PropAt calls this before applying its prop transform. The foot of the
        // painted trunk is at (305,972) on the 1536 by 1024 sheet.
        void MeadowTree(Prop a)
        {
            bool last = a.x > s.Exit.x;
            float width = last ? 493 : 636;
            float height = width * 2 / 3;
            float sway = p.book.quiet ? 0 : .006f * Sin(t * .79f + a.x);
            d.At(a.x, a.y + 3, a.s, sway);
            d.Picture(MeadowMaple, -width * .199f, -height * .949f, width, height);
            d.Pop();
        }
    }
}
