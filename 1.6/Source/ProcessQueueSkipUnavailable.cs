using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>
    /// Vanilla Expanded Framework's advanced processors (the chemfuel pot) take their bills in
    /// order, but ProcessStack.FirstCanDo locks onto the first bill still short of its count and
    /// keeps it until it finishes, without looking at whether its ingredient exists. With
    /// "simple soup" first and only fine soup in storage, the pot waits forever while the fine
    /// soup bill below it could run.
    ///
    /// While the bill it locked onto has nothing loaded, nobody is bringing its ingredient and
    /// none is on the map, this moves the stack to the first bill in list order whose ingredient
    /// is on the map. VEF itself drops an idle locked bill when the list changes
    /// (Notify_ProcessChange), so switching one that never started is safe. Only processors of
    /// this mod's own buildings, checked every 250 ticks per processor.
    ///
    /// The types are looked up by name: PipeSystem ships with Vanilla Expanded Framework, a hard
    /// dependency, but this assembly does not reference it.
    /// </summary>
    [HarmonyPatch]
    public static class ProcessQueueSkipUnavailable
    {
        private const int CheckInterval = 250;

        private static System.Type stackType, processType, ownerType;
        private static FieldInfo processesField, currentField, parentField, tickLeftField, ticksField;
        private static PropertyInfo ownersProp, ownerDef, ownerCategory, ownerCount, ownerBeingFilled, ownerRequire;
        private static MethodInfo shouldDoNow;

        // Next tick to look at each stack; weak keys, so stacks of destroyed buildings go away.
        private static readonly ConditionalWeakTable<object, StrongBox<int>> nextCheck = new ConditionalWeakTable<object, StrongBox<int>>();

        private static ModContentPack ours;

        private static bool Prepare()
        {
            stackType = AccessTools.TypeByName("PipeSystem.ProcessStack");
            processType = AccessTools.TypeByName("PipeSystem.Process");
            ownerType = AccessTools.TypeByName("PipeSystem.ThingAndResourceOwner");
            if (stackType == null || processType == null || ownerType == null)
            {
                return false;
            }
            processesField = AccessTools.Field(stackType, "processes");
            currentField = AccessTools.Field(stackType, "currentProcess");
            parentField = AccessTools.Field(stackType, "parent");
            tickLeftField = AccessTools.Field(processType, "tickLeft");
            ticksField = AccessTools.Field(processType, "ticksOrQualityTicks");
            ownersProp = AccessTools.Property(processType, "IngredientsOwners");
            shouldDoNow = AccessTools.Method(processType, "ShouldDoNow");
            ownerDef = AccessTools.Property(ownerType, "ThingDef");
            ownerCategory = AccessTools.Property(ownerType, "ThingCategoryDef");
            ownerCount = AccessTools.Property(ownerType, "Count");
            ownerBeingFilled = AccessTools.Property(ownerType, "BeingFilled");
            ownerRequire = AccessTools.Property(ownerType, "Require");
            bool found = processesField != null && currentField != null && parentField != null && tickLeftField != null
                && ticksField != null && ownersProp != null && shouldDoNow != null && ownerDef != null
                && ownerCategory != null && ownerCount != null && ownerBeingFilled != null && ownerRequire != null
                && AccessTools.PropertyGetter(stackType, "FirstCanDo") != null;
            if (!found)
            {
                Log.Warning("[Chemfuel Appliances] Vanilla Expanded Framework's process queue changed: the chemfuel pot keeps waiting on its first bill.");
            }
            return found;
        }

        private static MethodBase TargetMethod() => AccessTools.PropertyGetter(stackType, "FirstCanDo");

        private static void Postfix(object __instance, ref object __result)
        {
            if (__result == null || Current.ProgramState != ProgramState.Playing)
            {
                return;
            }
            var parent = parentField.GetValue(__instance) as Thing;
            Map map = parent?.MapHeld;
            if (map == null || parent.def.modContentPack == null)
            {
                return;
            }
            ours = ours ?? LoadedModManager.GetMod<AppliancesExpandedMod>()?.Content;
            if (parent.def.modContentPack != ours)
            {
                return;
            }
            int now = Find.TickManager.TicksGame;
            StrongBox<int> due = nextCheck.GetValue(__instance, _ => new StrongBox<int>(0));
            if (now < due.Value)
            {
                return;
            }
            due.Value = now + CheckInterval;

            if (!Idle(__result) || IngredientsOnMap(__result, map))
            {
                return;
            }
            foreach (object process in (IList)processesField.GetValue(__instance))
            {
                if (process != __result && (bool)shouldDoNow.Invoke(process, null) && IngredientsOnMap(process, map))
                {
                    currentField.SetValue(__instance, process);
                    __result = process;
                    return;
                }
            }
        }

        // Never started, nothing loaded and nothing on its way: switching loses nothing.
        private static bool Idle(object process)
        {
            if ((int)tickLeftField.GetValue(process) != (int)ticksField.GetValue(process))
            {
                return false;
            }
            foreach (object owner in Owners(process))
            {
                if ((int)ownerCount.GetValue(owner) > 0 || (bool)ownerBeingFilled.GetValue(owner))
                {
                    return false;
                }
            }
            return true;
        }

        // Every ingredient still needed has some unforbidden thing of its kind on the map.
        // Ingredients from a pipe net cannot be judged here and count as available.
        private static bool IngredientsOnMap(object process, Map map)
        {
            foreach (object owner in Owners(process))
            {
                if (!(bool)ownerRequire.GetValue(owner))
                {
                    continue;
                }
                var def = ownerDef.GetValue(owner) as ThingDef;
                var category = ownerCategory.GetValue(owner) as ThingCategoryDef;
                if (def != null)
                {
                    if (!AnyOnMap(def, map))
                    {
                        return false;
                    }
                }
                else if (category != null)
                {
                    bool any = false;
                    foreach (ThingDef d in category.DescendantThingDefs)
                    {
                        if (AnyOnMap(d, map))
                        {
                            any = true;
                            break;
                        }
                    }
                    if (!any)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private static bool AnyOnMap(ThingDef def, Map map)
        {
            List<Thing> things = map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < things.Count; i++)
            {
                if (things[i].Spawned && !things[i].IsForbidden(Faction.OfPlayer))
                {
                    return true;
                }
            }
            return false;
        }

        private static IEnumerable Owners(object process) => ownersProp.GetValue(process) as IEnumerable ?? new object[0];
    }
}
