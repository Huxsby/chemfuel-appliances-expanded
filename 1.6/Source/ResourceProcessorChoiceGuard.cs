using System.Collections;
using HarmonyLib;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>
    /// A resource processor saves its chosen product as an index and does not check it on load. If a
    /// setting took that product away, the index is out of range and throws on every tick: it goes back
    /// to the first product. The type is looked up by name: PipeSystem is not referenced here.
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
