using System.Linq;
using PipeSystem;
using RimWorld;
using Verse;

namespace VChemEAppliances
{
    /// <summary>
    /// The infinite chemfuel pump only works over a deepchem deposit. It does not spend it, but stops
    /// when another pump empties it.
    /// </summary>
    public class CompSpawnerOverDeepchem : CompSpawnerOrNet
    {
        // Set when built, not when loaded: pumps from older saves keep working where they are.
        private bool needsDeposit;

        private bool Dry => needsDeposit && parent.Spawned
            && !parent.OccupiedRect().Cells.Any(c => PlaceWorker_OverDeepchem.DeepchemAt(c, parent.Map) != null);

        public override void PostPostMake()
        {
            base.PostPostMake();
            needsDeposit = true;
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref needsDeposit, "needsDeposit", false);
        }

        public override void CompTickInterval(int delta)
        {
            if (!Dry)
            {
                base.CompTickInterval(delta);
            }
        }

        public override string CompInspectStringExtra() =>
            Dry ? "DeepDrillNoResources".Translate().ToString() : base.CompInspectStringExtra();
    }

    /// <summary>
    /// Same rule and message as PipeSystem's PlaceWorker_DeepExtractor, which refuses any building
    /// without its extractor comp.
    /// </summary>
    public class PlaceWorker_OverDeepchem : PlaceWorker_ShowDeepResources
    {
        internal static ThingDef DeepchemAt(IntVec3 cell, Map map)
        {
            ThingDef def = map.deepResourceGrid.ThingDefAt(cell);
            return def?.defName == "VCHE_Deepchem" ? def : null;
        }

        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            return DeepchemAt(loc, map) != null
                ? AcceptanceReport.WasAccepted
                : new AcceptanceReport("PipeSystem_CantPlaceHere".Translate(checkingDef.label, ThingDef.Named("VCHE_Deepchem").label));
        }
    }
}
