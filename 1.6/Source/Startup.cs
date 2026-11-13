using HarmonyLib;
using Verse;

namespace AppliancesExpanded
{
    [StaticConstructorOnStartup]
    public static class Startup
    {
        static Startup()
        {
            // With the assembly given explicitly: PatchAll() without arguments is obsolete in
            // Harmony 3 (RimWorld 1.7) because detecting the assembly can fail after
            // inlining. With the argument it works the same in Harmony 2.
            new Harmony("AppliancesExpanded.Mod").PatchAll(typeof(Startup).Assembly);
        }
    }
}
