// XCOMShips/PlaceWorker_IndoorCapableGravshipThruster.cs
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace XCOMShips
{
    public class PlaceWorker_IndoorCapableGravshipThruster : PlaceWorker
    {
        private static List<IntVec3> exclusionCells = new List<IntVec3>();

        public override void DrawGhost(ThingDef def, IntVec3 center, Rot4 rot, Color ghostCol, Thing thing = null)
        {
            CompProperties_GravshipThruster compProperties = def.GetCompProperties<CompProperties_GravshipThruster>();
            if (compProperties != null)
            {
                compProperties.GetExclusionZone(center, rot, ref exclusionCells);
                GenDraw.DrawFieldEdges(exclusionCells);
            }
        }

        public override void PostPlace(Map map, BuildableDef def, IntVec3 loc, Rot4 rot)
        {
            // Blocked check stays the same (it's still relevant)
            if (CompGravshipThruster.IsBlocked(def as ThingDef, map, loc, rot, out var blockedBy, out var blockedBySubstructure))
            {
                if (blockedBy != null)
                {
                    Messages.Message("WarningThrusterBlocked".Translate(def.LabelCap, blockedBy.Label), MessageTypeDefOf.CautionInput, historical: false);
                }
                else if (blockedBySubstructure)
                {
                    Messages.Message("WarningThrusterBlocked".Translate(def.LabelCap, TerrainDefOf.Substructure.label), MessageTypeDefOf.CautionInput, historical: false);
                }
            }
        }
    }
}
