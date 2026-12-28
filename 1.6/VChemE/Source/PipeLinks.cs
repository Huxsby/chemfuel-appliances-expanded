using HarmonyLib;
using PipeSystem;
using Verse;

namespace VChemEAppliances
{
    [StaticConstructorOnStartup]
    public static class Startup
    {
        static Startup() => new Harmony("AppliancesExpanded.VChemE").PatchAll(typeof(Startup).Assembly);
    }

    /// <summary>
    /// PipeSystem keeps the valves of every net in one grid and draws a pipe joined to any of them, and
    /// also draws a branch towards the wall light, which only hangs over the tile. A link needs
    /// something of its own net. Only the drawing changes.
    /// </summary>
    [HarmonyPatch(typeof(Graphic_LinkedPipe), nameof(Graphic_LinkedPipe.ShouldLinkWith))]
    public static class PipeLinks
    {
        private static void Postfix(Graphic_LinkedPipe __instance, PipeNetDef ___resourceDef, IntVec3 c, Thing parent, ref bool __result)
        {
            __result = __result && Joins(c, parent.Map, ___resourceDef, __instance is Graphic_LinkedOverlayPipe);
        }

        private static bool Joins(IntVec3 cell, Map map, PipeNetDef net, bool overlay)
        {
            foreach (Thing thing in cell.GetThingList(map))
            {
                if (!(thing is ThingWithComps building))
                {
                    continue;
                }
                foreach (ThingComp comp in building.AllComps)
                {
                    if (comp is CompResource connector && connector.Props.pipeNet == net
                        && (overlay || !(connector is CompRefillWithPipesWallMounted)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
