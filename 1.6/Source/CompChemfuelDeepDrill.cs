using HarmonyLib;
using RimWorld;
using Verse;

namespace AppliancesExpanded
{
    public class CompChemfuelDeepDrill : CompDeepDrill
    {
        public CompRefuelable compRefuelable;
        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            compRefuelable = this.parent.GetComp<CompRefuelable>();
        }

        [HarmonyPatch(typeof(CompDeepDrill), "DrillWorkDone")]
        public static class CompDeepDrill_DrillWorkDone_Patch
        {
            // Since 1.6 the drilling job reports its work every few ticks, with delta ticks at
            // once (more of them when the camera is away from the driller). Burning one tick's
            // worth per call, as before, burned a fraction of the declared rate.
            public static void Postfix(CompDeepDrill __instance, int delta)
            {
                if (__instance is CompChemfuelDeepDrill comp)
                {
                    comp.compRefuelable.ConsumeFuel(comp.compRefuelable.Props.fuelConsumptionRate / GenDate.TicksPerDay * delta);
                }
            }
        }

        [HarmonyPatch(typeof(CompDeepDrill), "CanDrillNow")]
        public static class CompDeepDrill_CanDrillNow_Patch
        {
            // Vanilla's checks (something to drill) still apply; fuel and the switch replace the
            // power vanilla's drill needs. It used to answer only "has fuel", so a switched-off
            // drill or one with nothing under it was still offered as drilling work.
            public static void Postfix(CompDeepDrill __instance, ref bool __result)
            {
                if (__instance is CompChemfuelDeepDrill comp)
                {
                    __result = __result && comp.compRefuelable.HasFuel && FlickUtility.WantsToBeOn(comp.parent);
                }
            }
        }
    }
}
