using RimWorld;
using UnityEngine;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>
    /// The fueled heater and cooler tick rarely (every 250 ticks, like vanilla's) and burn
    /// their fuel themselves, so each rare tick burns 250 ticks' worth: the Def's
    /// fuelConsumptionRate is then the real consumption per day at full power, which is
    /// also what the warm-up cost (CompRefuelableAppliance) reads. They used to burn one
    /// tick's worth per rare tick, with a rate of 750 "per day" that meant 3.
    /// </summary>
    public static class FueledTempControl
    {
        public static void Burn(CompRefuelable fuel, CompTempControl tempControl, bool highPower)
        {
            float perRareTick = fuel.Props.fuelConsumptionRate / GenDate.TicksPerDay * GenTicks.TickRareInterval;
            fuel.ConsumeFuel(highPower ? perRareTick : perRareTick * tempControl.Props.lowPowerConsumptionFactor);
            tempControl.operatingAtHighPower = highPower;
        }
    }

    /// <summary>
    /// Vanilla's CompTempControl ends its target temperature line with a line break, for the
    /// power consumption line that follows on powered buildings. These burn fuel and have no
    /// power line, so the text ended in whitespace, which the game reports as an error in
    /// developer mode whenever the heater or cooler is selected.
    /// </summary>
    public class CompTempControlFueled : CompTempControl
    {
        public override string CompInspectStringExtra() => base.CompInspectStringExtra()?.TrimEnd();
    }

    public class Building_CoolerFueled : Building_TempControl
    {
        // Vanilla's electric cooler vents 1.25 times the heat it removes: the extra quarter is
        // the compressor's work (a COP of 4, like a real air conditioner), while the heat of
        // the generator that powers it stays elsewhere. This one burns its fuel on the spot,
        // and all of that heat leaves through the hot side too. A small engine driving a
        // compressor vents about 1.8 to 2.2 times the heat removed (engine 25-30% efficient,
        // COP 3-4); 2 also makes the fuel's heat (the extra 1x) equal to the chemfuel
        // heater's, which burns the same fuel per day.
        private const float HeatOutputMultiplier = 2f;

        private const float EfficiencyLossPerDegreeDifference = 1f / 130f;

        public CompRefuelable compRefuelable;
        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            compRefuelable = GetComp<CompRefuelable>();
        }
        public override void TickRare()
        {
            // Switched off (toggle, V): no cooling and no fuel, like vanilla's cooler without
            // power. It used to check only the fuel and kept running.
            if (!compRefuelable.HasFuel || !FlickUtility.WantsToBeOn(this))
            {
                compTempControl.operatingAtHighPower = false;
                return;
            }
            IntVec3 intVec = base.Position + IntVec3.South.RotatedBy(base.Rotation);
            IntVec3 intVec2 = base.Position + IntVec3.North.RotatedBy(base.Rotation);
            bool flag = false;
            if (!intVec2.Impassable(base.Map) && !intVec.Impassable(base.Map))
            {
                float temperature = intVec2.GetTemperature(base.Map);
                float temperature2 = intVec.GetTemperature(base.Map);
                float num = temperature - temperature2;
                if (temperature - 40f > num)
                {
                    num = temperature - 40f;
                }
                float num2 = 1f - (num * EfficiencyLossPerDegreeDifference);
                if (num2 < 0f)
                {
                    num2 = 0f;
                }
                float num3 = compTempControl.Props.energyPerSecond * num2 * 4.16666651f;
                float num4 = GenTemperature.ControlTemperatureTempChange(intVec, base.Map, num3, compTempControl.targetTemperature);
                flag = !Mathf.Approximately(num4, 0f);
                if (flag)
                {
                    intVec.GetRoom(base.Map).Temperature += num4;
                    GenTemperature.PushHeat(intVec2, base.Map, (0f - num3) * HeatOutputMultiplier);
                }
            }
            FueledTempControl.Burn(compRefuelable, compTempControl, flag);
        }
    }
    public class Building_HeaterFueled : Building_TempControl
    {
        private const float EfficiencyFalloffSpan = 100f;

        public CompRefuelable compRefuelable;
        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            compRefuelable = GetComp<CompRefuelable>();
        }
        public override void TickRare()
        {
            // Same as the cooler: switched off means no heat and no fuel.
            if (compRefuelable.HasFuel && FlickUtility.WantsToBeOn(this))
            {
                float ambientTemperature = base.AmbientTemperature;
                float num = (ambientTemperature < 20f) ? 1f : ((!(ambientTemperature > 120f)) ? Mathf.InverseLerp(120f, 20f, ambientTemperature) : 0f);
                float energyLimit = compTempControl.Props.energyPerSecond * num * 4.16666651f;
                float num2 = GenTemperature.ControlTemperatureTempChange(base.Position, base.Map, energyLimit, compTempControl.targetTemperature);
                bool flag = !Mathf.Approximately(num2, 0f);
                if (flag)
                {
                    this.GetRoom().Temperature += num2;
                }
                FueledTempControl.Burn(compRefuelable, compTempControl, flag);
            }
            else
            {
                compTempControl.operatingAtHighPower = false;
            }
        }
    }
}
