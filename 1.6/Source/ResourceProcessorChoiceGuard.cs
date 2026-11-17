using System.Collections;
using HarmonyLib;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>
    /// Vanilla Expanded Framework's resource processors (the deepchem refinery) save the
    /// chosen product as an index into the def's result list (CompResourceProcessor.resultIndex)
    /// and never check it on load. When a setting removes synthread or neutroamine from the
    /// refinery, a refinery that was making it would load with an index past the end of the
    /// list and throw on every tick. On load, an index out of range goes back to the first
    /// product, the processor's own default.
    ///
    /// The type is looked up by name: PipeSystem ships with Vanilla Expanded Framework, a hard
    /// dependency, but this assembly does not reference it.
    /// </summary>
    [HarmonyPatch]
    public static class ResourceProcessorChoiceGuard
    {
        private static System.Type ProcessorType => AccessTools.TypeByName("PipeSystem.CompResourceProcessor");

        private static bool Prepare() => ProcessorType != null && AccessTools.Field(ProcessorType, "resultIndex") != null;

        private static System.Reflection.MethodBase TargetMethod() => AccessTools.Method(ProcessorType, nameof(ThingComp.PostExposeData));

        private static void Postfix(ThingComp __instance, ref int ___resultIndex)
        {
            if (Scribe.mode != LoadSaveMode.LoadingVars)
            {
                return;
            }
            int count = (Traverse.Create(__instance.props).Field("results").GetValue() as IList)?.Count ?? 0;
            if (___resultIndex < 0 || ___resultIndex >= count)
            {
                ___resultIndex = 0;
            }
        }
    }
}
