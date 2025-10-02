using HarmonyLib;
using Verse;
using RimWorld;

namespace XCOMShips
{
    [HarmonyPatch(typeof(CompGravshipThruster), "RecalculateOutdoors")]
    public static class Patch_CompGravshipThruster_RecalculateOutdoors
    {
        public static bool Prefix(CompGravshipThruster __instance)
        {
            if (IndoorThrusterHelper.CanOperateIndoors(__instance))
            {
                // Force outdoors=true so all other logic treats it as such
                var field = AccessTools.Field(typeof(CompGravshipThruster), "outdoors");
                field.SetValue(__instance, true);
                //jcLog.Message("[IndoorThruster] Forced outdoors=true for indoor-capable thruster.");
                return false; // skip original method entirely
            }

            return true; // run vanilla method for normal thrusters
        }
    }
}
