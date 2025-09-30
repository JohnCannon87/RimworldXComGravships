using HarmonyLib;
using Verse;

namespace XCOMShips
{
    [StaticConstructorOnStartup]
    public static class HarmonyInit
    {
        static HarmonyInit()
        {
            var harmony = new Harmony("com.arcjc007.XCOMShips");
            harmony.PatchAll();
            //jcLog.Message("[XCOMShips] Harmony patches applied."); // 👈 Add this for confirmation
        }
    }
}
