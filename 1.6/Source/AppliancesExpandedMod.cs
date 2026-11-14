using UnityEngine;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>
    /// Player settings. Only the warm-up cost of switching an appliance back on
    /// (CompRefuelableAppliance) is configurable: some players want the switch to be free,
    /// others a dearer warm-up. Switching off always stops the fuel burn.
    /// </summary>
    public class AppliancesExpandedSettings : ModSettings
    {
        public const float MinScale = 0.25f, MaxScale = 3f;

        public bool restartCost = true;
        public float restartCostScale = 1f;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref restartCost, "restartCost", true);
            Scribe_Values.Look(ref restartCostScale, "restartCostScale", 1f);
        }
    }

    public class AppliancesExpandedMod : Mod
    {
        public static AppliancesExpandedSettings Settings;

        public AppliancesExpandedMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<AppliancesExpandedSettings>();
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
            list.End();
        }
    }
}
