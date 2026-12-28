using RimWorld;
using UnityEngine;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>
    /// Burns the fuel of a rare tick (250 ticks), so the Def's fuelConsumptionRate is the real
    /// consumption per day at full power.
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
    /// Vanilla ends this text with a line break for the power line that follows. These have none, and
    /// the game logs an error for trailing whitespace.
    /// </summary>
    public class CompTempControlFueled : CompTempControl
    {
        public override string CompInspectStringExtra() => base.CompInspectStringExtra()?.TrimEnd();
    }

    public class Building_CoolerFueled : Building_TempControl
    {
        // Vanilla's cooler vents 1.25 times the heat it removes. This one also burns its fuel on the
        // spot, and that heat leaves through the hot side: as much as the chemfuel heater makes of it.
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
            // No power to look at, so the switch is.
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
