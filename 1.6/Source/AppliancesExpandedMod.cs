using UnityEngine;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>
    /// Player settings:
    /// - the warm-up cost of switching an appliance back on (CompRefuelableAppliance): some
    ///   players want the switch to be free, others a dearer warm-up. Switching off always
    ///   stops the fuel burn;
    /// - whether the deepchem refinery of Vanilla Chemfuel Expanded makes synthread and
    ///   neutroamine (PatchOperationModSetting): other mods already make them with their
    ///   own balance. Read while patching, so a change needs a restart.
    /// </summary>
    public class AppliancesExpandedSettings : ModSettings
    {
        public const float MinScale = 0.25f, MaxScale = 3f;

        public bool restartCost = true;
        public float restartCostScale = 1f;
        public bool refineSynthread = true;
        public bool refineNeutroamine = true;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref restartCost, "restartCost", true);
            Scribe_Values.Look(ref restartCostScale, "restartCostScale", 1f);
            Scribe_Values.Look(ref refineSynthread, "refineSynthread", true);
            Scribe_Values.Look(ref refineNeutroamine, "refineNeutroamine", true);
        }
    }

    public class AppliancesExpandedMod : Mod
    {
        public static AppliancesExpandedSettings Settings;

        // What the patches were applied with: the window says a restart is needed when the
        // player changes them.
        private readonly bool patchedSynthread, patchedNeutroamine;

        public AppliancesExpandedMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<AppliancesExpandedSettings>();
            patchedSynthread = Settings.refineSynthread;
            patchedNeutroamine = Settings.refineNeutroamine;
        }

        public override string SettingsCategory() => Content.Name;

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var list = new Listing_Standard();
            list.Begin(inRect);
            list.CheckboxLabeled("AE_Settings_RestartCost".Translate(), ref Settings.restartCost, "AE_Settings_RestartCostTip".Translate());
            if (Settings.restartCost)
            {
                list.Label("AE_Settings_RestartCostScale".Translate(Settings.restartCostScale.ToStringPercent()));
                float scale = list.Slider(Settings.restartCostScale, AppliancesExpandedSettings.MinScale, AppliancesExpandedSettings.MaxScale);
                Settings.restartCostScale = Mathf.Round(scale * 20f) / 20f;   // steps of 5%
            }
            // Only with Vanilla Chemfuel Expanded, whose deepchem refinery these change.
            if (ModsConfig.IsActive("VanillaExpanded.VChemfuelE"))
            {
                list.GapLine();
                list.Label("AE_Settings_Refinery".Translate());
                list.CheckboxLabeled("AE_Settings_RefineSynthread".Translate(), ref Settings.refineSynthread, "AE_Settings_RefineTip".Translate());
                list.CheckboxLabeled("AE_Settings_RefineNeutroamine".Translate(), ref Settings.refineNeutroamine, "AE_Settings_RefineTip".Translate());
                if (Settings.refineSynthread != patchedSynthread || Settings.refineNeutroamine != patchedNeutroamine)
                {
                    GUI.color = ColorLibrary.RedReadable;
                    list.Label("AE_Settings_RestartNeeded".Translate());
                    GUI.color = Color.white;
                }
            }
            list.End();
        }
    }
}
