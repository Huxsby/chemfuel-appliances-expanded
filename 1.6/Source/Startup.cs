using HarmonyLib;
using Verse;

namespace AppliancesExpanded
{
    [StaticConstructorOnStartup]
    public static class Startup
    {
        static Startup()
        {
            // Without the assembly, PatchAll is obsolete in Harmony 3: inlining can make it pick another one.
            new Harmony("AppliancesExpanded.Mod").PatchAll(typeof(Startup).Assembly);
        }
    }
}
