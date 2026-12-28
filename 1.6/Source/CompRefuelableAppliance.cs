using RimWorld;
using UnityEngine;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>
    /// Tank of the appliances that burn fuel all the time. It follows the schedule, and switching it
    /// back on costs a warm-up: without a cost it would pay to switch off for every pause.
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

        /// <summary>Fuel spent when switched back on; zero if the player turned the warm-up off.</summary>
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
                // CompSchedule only recalculates on rare ticks, which a Normal ticker never gets.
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
