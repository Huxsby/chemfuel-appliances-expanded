using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>
    /// Draws the cooking texture of Vanilla Expanded Framework's advanced processors in VEF's
    /// place, for two reasons:
    /// - VEF draws one inProgressTexture/finishedTexture per building and its ProcessDefs carry
    ///   no graphic, so the chemfuel pot showed its own lid over Stews' stews too. Here each bill
    ///   can list its own texture; a bill not listed keeps VEF's.
    /// - VEF draws every building's cooking texture at the same height above it, so where two
    ///   pots touch, which one is in front changed from frame to frame. Here it rises the further
    ///   south the building stands, so the southern one is in front, as RimWorld draws things.
    ///
    /// VEF's cached graphics are taken and its fields emptied, so VEF draws nothing; the
    /// conditions are VEF's (CompAdvancedResourceProcessor.PostDraw). Comes after the processor
    /// in the comp list, so VEF's graphics, loaded after spawning, show for a single frame. The
    /// types are looked up by name: this assembly does not reference PipeSystem.
    /// </summary>
    public class CompProperties_ProcessTexture : CompProperties
    {
        public List<ProcessTexture> textures = new List<ProcessTexture>();

        public CompProperties_ProcessTexture()
        {
            compClass = typeof(CompProcessTexture);
        }

        public override IEnumerable<string> ConfigErrors(ThingDef parentDef)
        {
            foreach (string error in base.ConfigErrors(parentDef))
            {
                yield return error;
            }
            // A ProcessDef renamed by its mod would silently fall back to the building's texture.
            System.Type processDef = GenTypes.GetTypeInAnyAssembly("PipeSystem.ProcessDef");
            foreach (ProcessTexture entry in textures)
            {
                foreach (string process in entry.processes)
                {
                    if (processDef != null && GenDefDatabase.GetDefSilentFail(processDef, process, false) == null)
                    {
                        yield return $"CompProperties_ProcessTexture: no ProcessDef named {process}";
                    }
                }
            }
        }
    }

    /// <summary>A Graphic_Multi texture path and the defNames of the ProcessDefs that use it.</summary>
    public class ProcessTexture
    {
        public string texture;
        public List<string> processes = new List<string>();
    }

    public class CompProcessTexture : ThingComp
    {
        private static bool lookedUp;
        private static System.Type processorType;
        private static PropertyInfo processProp, defProp, progressProp;
        private static FieldInfo progressGraphicField, finishedGraphicField, pickUpReadyField;

        private ThingComp processor;
        private Dictionary<string, Graphic_Multi> byProcess;
        // VEF's own cooking and finished graphics (the building's texture), taken from its fields.
        private Graphic_Multi vefProgress, vefFinished;

        private CompProperties_ProcessTexture Props => (CompProperties_ProcessTexture)props;

        private static bool LookUp()
        {
            if (!lookedUp)
            {
                lookedUp = true;
                processorType = AccessTools.TypeByName("PipeSystem.CompAdvancedResourceProcessor");
                System.Type processType = AccessTools.TypeByName("PipeSystem.Process");
                if (processorType != null && processType != null)
                {
                    processProp = AccessTools.Property(processorType, "Process");
                    progressGraphicField = AccessTools.Field(processorType, "cachedProgressGraphic_multi");
                    finishedGraphicField = AccessTools.Field(processorType, "cachedFinishedGraphic_multi");
                    defProp = AccessTools.Property(processType, "Def");
                    progressProp = AccessTools.Property(processType, "Progress");
                    pickUpReadyField = AccessTools.Field(processType, "pickUpReady");
                }
                if (processProp == null || progressGraphicField == null || finishedGraphicField == null || defProp == null || progressProp == null || pickUpReadyField == null)
                {
                    processorType = null;
                    Log.Warning("[Chemfuel Appliances] Vanilla Expanded Framework's processor changed: VEF draws the cooking textures, the building's own for every bill.");
                }
            }
            return processorType != null;
        }

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            if (LookUp())
            {
                processor = parent.AllComps.Find(c => processorType.IsInstanceOfType(c));
            }
        }

        public override void PostDraw()
        {
            if (processor == null)
            {
                return;
            }
            Take(progressGraphicField, ref vefProgress);
            Take(finishedGraphicField, ref vefFinished);
            object process = processProp.GetValue(processor);
            if (process == null)
            {
                return;
            }
            Graphic_Multi wanted = Listed(process);
            float progress = (float)progressProp.GetValue(process);
            if (progress > 0f && progress < 1f)
            {
                (wanted ?? vefProgress)?.DrawFromDef(DrawPos(), parent.Rotation, null);
            }
            if ((bool)pickUpReadyField.GetValue(process))
            {
                (wanted ?? vefFinished)?.DrawFromDef(DrawPos(), parent.Rotation, null);
            }
        }

        // VEF loads its graphics after spawning (LongEventHandler.ExecuteWhenFinished), so they are
        // picked up whenever they appear.
        private void Take(FieldInfo field, ref Graphic_Multi vef)
        {
            if (field.GetValue(processor) is Graphic_Multi graphic)
            {
                vef = graphic;
                field.SetValue(processor, null);
            }
        }

        // The cooking graphic the bill being worked on shows: its own, or VEF's.
        private Graphic_Multi CookingGraphic()
        {
            object process = processor == null ? null : processProp.GetValue(processor);
            return (process == null ? null : Listed(process)) ?? vefProgress;
        }

        private Graphic_Multi Listed(object process)
        {
            Graphic_Multi wanted = null;
            if (defProp.GetValue(process) is Def def)
            {
                Overlays().TryGetValue(def.defName, out wanted);
            }
            return wanted;
        }

        // VEF's height, two altitude steps above the building, on the southernmost row, down to one
        // step on the northernmost: below VEF's progress bar (progressBarOffset) and the next layer.
        // Even on a 1000-row map a row's step stays well above the depth buffer's resolution.
        private Vector3 DrawPos()
        {
            Vector3 pos = parent.DrawPos;
            float north = parent.Map == null ? 0f : (float)parent.Position.z / parent.Map.Size.z;
            pos.y += Altitudes.AltInc * (2f - north);
            return pos;
        }

        // Same shader, size and colour VEF uses for its own cooking texture (StoreProgressGraphics).
        private Dictionary<string, Graphic_Multi> Overlays()
        {
            if (byProcess == null)
            {
                byProcess = new Dictionary<string, Graphic_Multi>();
                Shader shader = parent.def.graphicData?.shaderType?.Shader ?? ShaderDatabase.Cutout;
                foreach (ProcessTexture entry in Props.textures)
                {
                    var graphic = (Graphic_Multi)GraphicDatabase.Get<Graphic_Multi>(entry.texture, shader, parent.def.graphicData.drawSize, parent.DrawColor);
                    foreach (string process in entry.processes)
                    {
                        byProcess[process] = graphic;
                    }
                }
            }
            return byProcess;
        }
    }
}
