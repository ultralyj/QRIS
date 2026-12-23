using System.Collections.Generic;
namespace Qris
{
    public static partial class Art
    {
        static partial void AddBund(List<string> names);
        static partial void AddMin(List<string> names);
    }
    public sealed partial class Painter
    {
        partial void RiverTerraces();
        partial void RiverProp(Prop a);
        partial void RiverFront();
        partial void FlowerPort();
        partial void FlowerProp(Prop a);
        partial void FlowerFront();
        partial void LuoshanStreet();
        partial void LuoshanProp(Prop a);
        partial void LuoshanBreeze();
    }
}
