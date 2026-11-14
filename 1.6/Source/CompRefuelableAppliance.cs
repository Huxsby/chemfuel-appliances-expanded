using RimWorld;
using UnityEngine;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>
    /// CompRefuelable for appliances that burn fuel continuously. Hooked from XML with
    /// <c>&lt;compClass&gt;</c> inside the usual <c>CompProperties_Refuelable</c>, so the
    /// <c>Class</c> attribute stays the same for any mod that patches it by name.
    ///
    /// Two things vanilla's CompRefuelable does not do:
    /// - It respects CompSchedule (and keeps it up to date, see CompTick). Vanilla's sun
    ///   lamp is off at night and draws no power (CompPowerTrader listens to the schedule);
    ///   the chemfuel ones went dark but kept burning, because CompRefuelable only looks at
    ///   the switch.
    /// - Switching it back on (the vanilla toggle, V by default) costs a warm-up: one hour
    ///   of consumption plus 2% of the tank, never more than a quarter of the tank. While
    ///   off it burns nothing, so without a cost it would pay to switch off for every pause.
    ///   The mod settings can scale the warm-up or turn it off (AppliancesExpandedMod).
    /// </summary>
    public class CompRefuelableAppliance : CompRefuelable
    {
        private const float RestartHours = 1f;
        private const float RestartTankFraction = 0.02f;
        private const float RestartMaxTankFraction = 0.25f;

        private CompSchedule schedule;
        private CompFlickable flickable;
        private bool cached;

        private void Cache()
        {
            if (!cached)
            {
                schedule = parent.GetComp<CompSchedule>();
                flickable = parent.GetComp<CompFlickable>();
                cached = true;
            }
        }

        /// <summary>
        /// Fuel spent when switched back on, in fuel units (chemfuel, wood...); zero when the
        /// player turned the warm-up off in the mod settings, scaled by their setting otherwise.
        /// </summary>
        public float RestartCost
        {
            get
            {
                AppliancesExpandedSettings settings = AppliancesExpandedMod.Settings;
                if (settings != null && !settings.restartCost)
                {
                    return 0f;
                }
                float cost = Mathf.Min(
                    Props.fuelConsumptionRate / 24f * RestartHours + Props.fuelCapacity * RestartTankFraction,
                    Props.fuelCapacity * RestartMaxTankFraction);
                return cost * (settings?.restartCostScale ?? 1f);
            }
        }

        public override void CompTick()
        {
            Cache();
            if (schedule != null)
            {
                // CompSchedule recalculates in CompTickRare, which never runs on a Normal
                // ticker (Thing.DoTick calls Tick and TickInterval only). These buildings must
                // tick every tick to burn fuel, so their schedule stayed frozen at whatever
                // it was when built: the darklight sun lamp never switched on or off.
                if (parent.IsHashIntervalTick(250))
                {
                    schedule.RecalculateAllowed();
                }
                if (!schedule.Allowed)
                {
                    return;
                }
            }
            base.CompTick();
        }

        public override void ReceiveCompSignal(string signal)
        {
            base.ReceiveCompSignal(signal);
            if (signal == CompFlickable.FlickedOnSignal && HasFuel && RestartCost > 0f)
            {
                ConsumeFuel(Mathf.Min(RestartCost, Fuel));
            }
        }

        public override string CompInspectStringExtra()
        {
            Cache();
            string text = base.CompInspectStringExtra();
            if (flickable != null && !flickable.SwitchIsOn && RestartCost > 0f)
            {
                string cost = "AE_RestartCost".Translate(RestartCost.ToString("0.##"), Props.fuelFilter.AnyAllowedDef?.label ?? "");
                text = text.NullOrEmpty() ? cost : text + "\n" + cost;
            }
            return text;
        }
    }
}
