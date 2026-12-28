using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>
    /// The lights of this mod show their darklight button only if the primary ideoligion has the
    /// Darkness meme, unless the mod settings say always. A dark light can always be changed back.
    /// Patched on CompGlower because the wall light's button comes from the one inside its own glower.
    /// </summary>
    [HarmonyPatch(typeof(CompGlower), nameof(CompGlower.CompGetGizmosExtra))]
    public static class DarklightButton
    {
        private static bool Unlocked => !AppliancesExpandedMod.Settings.darklightNeedsMeme
            || (Faction.OfPlayerSilentFail?.ideos?.PrimaryIdeo?.HasMeme(MemeDefOf.Darkness) ?? false);

        private static void Postfix(CompGlower __instance, ref IEnumerable<Gizmo> __result)
        {
            if (ModsConfig.IdeologyActive && __instance.Props.darklightToggle && __instance.parent.def.modContentPack == AppliancesExpandedMod.Pack && !Unlocked)
            {
                string label = "ToggleDarklightOn".Translate();
                __result = __result.Where(gizmo => !(gizmo is Command command) || command.defaultLabel != label);
            }
        }
    }

    /// <summary>Saved darklight sun lamps load as sun lamps (Defs/Migration.xml), and stay dark.</summary>
    [HarmonyPatch(typeof(CompGlower), nameof(CompGlower.PostExposeData))]
    public static class DarklightSunLampLoaded
    {
        private static void Postfix(CompGlower __instance)
        {
            if (Scribe.mode == LoadSaveMode.LoadingVars && Scribe.loader.curXmlParent?["def"]?.InnerText == "CA_SunlampDark")
            {
                __instance.GlowColor = new ColorInt(DarklightUtility.DefaultDarklight);
            }
        }
    }
}
