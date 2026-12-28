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
            // The job reports several ticks at once, more of them when the camera is away.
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
            // Fuel and the switch replace the power that vanilla's drill needs.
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
