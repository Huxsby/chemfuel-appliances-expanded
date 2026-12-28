using RimWorld;
using UnityEngine;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>Player settings. The refinery ones are read while patching, so they need a restart.</summary>
    public class AppliancesExpandedSettings : ModSettings
    {
        public const float MinScale = 0.25f, MaxScale = 3f;

        public bool restartCost = true;
        public float restartCostScale = 1f;
        public bool refineSynthread = true;
        public bool refineNeutroamine = true;
        public bool pipesSideBySide = true;
        public bool darklightNeedsMeme = true;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref restartCost, "restartCost", true);
            Scribe_Values.Look(ref restartCostScale, "restartCostScale", 1f);
            Scribe_Values.Look(ref refineSynthread, "refineSynthread", true);
            Scribe_Values.Look(ref refineNeutroamine, "refineNeutroamine", true);
            Scribe_Values.Look(ref pipesSideBySide, "pipesSideBySide", true);
            Scribe_Values.Look(ref darklightNeedsMeme, "darklightNeedsMeme", true);
        }
    }

    public class AppliancesExpandedMod : Mod
    {
        public static AppliancesExpandedSettings Settings;
        public static ModContentPack Pack;

        // What the patches were applied with, to tell when a restart is needed.
        private readonly bool patchedSynthread, patchedNeutroamine;

        private bool drawnSideBySide;

        public AppliancesExpandedMod(ModContentPack content) : base(content)
        {
            Pack = content;
            Settings = GetSettings<AppliancesExpandedSettings>();
            patchedSynthread = Settings.refineSynthread;
            patchedNeutroamine = Settings.refineNeutroamine;
            drawnSideBySide = Settings.pipesSideBySide;
        }

        public override string SettingsCategory() => Content.Name;

        // Called when the window closes: the maps are redrawn, so the pipes move at once.
        public override void WriteSettings()
        {
            base.WriteSettings();
            if (Settings.pipesSideBySide == drawnSideBySide)
            {
                return;
            }
            drawnSideBySide = Settings.pipesSideBySide;
            if (Current.ProgramState == ProgramState.Playing)
            {
                foreach (Map map in Find.Maps)
                {
                    map.mapDrawer.WholeMapChanged(MapMeshFlagDefOf.Things);
                    map.mapDrawer.WholeMapChanged(MapMeshFlagDefOf.PowerGrid);
                }
            }
        }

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
            // Without Ideology the game has no darklight.
            if (ModsConfig.IdeologyActive)
            {
                list.GapLine();
                list.CheckboxLabeled("AE_Settings_DarklightNeedsMeme".Translate(), ref Settings.darklightNeedsMeme, "AE_Settings_DarklightNeedsMemeTip".Translate());
            }
            // Only with Vanilla Chemfuel Expanded, whose pipes and deepchem refinery these change.
            if (ModsConfig.IsActive("VanillaExpanded.VChemfuelE"))
            {
                list.GapLine();
                list.CheckboxLabeled("AE_Settings_PipesSideBySide".Translate(), ref Settings.pipesSideBySide, "AE_Settings_PipesSideBySideTip".Translate());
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
