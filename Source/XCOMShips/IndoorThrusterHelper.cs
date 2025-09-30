using RimWorld;
using Verse;
using System.Linq;


namespace XCOMShips
{
    public static class IndoorThrusterHelper
    {
        public static bool CanOperateIndoors(CompGravshipThruster comp)
        {
            return comp?.parent?.def?.modExtensions?
                .OfType<IndoorThrusterExtension>()
                .FirstOrDefault()?.canOperateIndoors ?? false;
        }

    }

}
