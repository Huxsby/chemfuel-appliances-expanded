using System.Collections.Generic;
using AppliancesExpanded;
using HarmonyLib;
using PipeSystem;
using RimWorld;
using UnityEngine;
using Verse;

namespace VChemEAppliances
{
    /// <summary>
    /// Draws the chemfuel and deepchem nets side by side, so neither hides the other where they share
    /// tiles. PipeSystem ignores the def's drawOffset, so this replaces its graphics.
    /// </summary>
    [StaticConstructorOnStartup]
    public static class PipesSideBySide
    {
        /// <summary>The mod setting, on by default. Read when a map section is drawn.</summary>
        public static bool On => AppliancesExpandedMod.Settings.pipesSideBySide;

        // Half a pipe's width: any more and a pipe leaves the arms of the taps and buildings it meets.
        private const float Shift = 0.15f;

        private static readonly Dictionary<string, Vector3> Shifts = new Dictionary<string, Vector3>
        {
            ["VCHE_DeepchemNet"] = new Vector3(-Shift, 0f, Shift),
            ["VCHE_ChemfuelNet"] = new Vector3(Shift, 0f, -Shift),
        };

        static PipesSideBySide()
        {
            var pipes = (Dictionary<ThingDef, Graphic_LinkedPipe>)AccessTools.Field(typeof(LinkedPipes), "pipesLinked").GetValue(null);
            var overlays = (Dictionary<PipeNetDef, Graphic_LinkedOverlayPipe>)AccessTools.Field(typeof(LinkedPipes), "overlayLinked").GetValue(null);
            foreach (KeyValuePair<string, Vector3> shift in Shifts)
            {
                PipeNetDef net = DefDatabase<PipeNetDef>.GetNamed(shift.Key);
                foreach (ThingDef pipe in net.pipeDefs)
                {
                    pipes[pipe] = new ShiftedPipe(pipes[pipe].SubGraphic, net, shift.Value);
                }
                overlays[net] = new ShiftedOverlay(overlays[net].SubGraphic, net, shift.Value);
            }
        }

        public static Vector3 ShiftOf(PipeNetDef net) => Shifts.TryGetValue(net.defName, out Vector3 shift) ? shift : Vector3.zero;
    }

    /// <summary>Graphic_LinkedPipe.Print, moved.</summary>
    public class ShiftedPipe : Graphic_LinkedPipe
    {
        private readonly PipeNetDef net;
        private readonly Vector3 shift;

        public ShiftedPipe(Graphic atlas, PipeNetDef net, Vector3 shift) : base(atlas, net)
        {
            this.net = net;
            this.shift = shift;
        }

        public override void Print(SectionLayer layer, Thing thing, float extraRotation)
        {
            if (!PipesSideBySide.On)
            {
                base.Print(layer, thing, extraRotation);
                return;
            }
            Printer_Plane.PrintPlane(layer, thing.TrueCenter() + shift, Vector2.one, LinkedDrawMatFrom(thing, thing.Position), extraRotation);
            foreach (IntVec3 side in GenAdj.CardinalDirections)
            {
                IntVec3 cell = thing.Position + side;
                Building building = cell.InBounds(thing.Map) ? cell.GetNetTransmitter(thing.Map, thing) : null;
                if (building != null && !net.pipeDefs.Contains(building.def) && !net.noLinkedGraphicDefs.Contains(building.def))
                {
                    Printer_Plane.PrintPlane(layer, cell.ToVector3ShiftedWithAltitude(thing.def.Altitude) + shift, Vector2.one, LinkedDrawMatFrom(thing, cell), extraRotation);
                }
            }
        }
    }

    /// <summary>Graphic_LinkedOverlayPipe.Print, moved.</summary>
    public class ShiftedOverlay : Graphic_LinkedOverlayPipe
    {
        private readonly Vector3 shift;

        public ShiftedOverlay(Graphic atlas, PipeNetDef net, Vector3 shift) : base(atlas, net)
        {
            this.shift = shift;
        }

        public override void Print(SectionLayer layer, Thing thing, float extraRotation)
        {
            if (!PipesSideBySide.On)
            {
                base.Print(layer, thing, extraRotation);
                return;
            }
            foreach (IntVec3 cell in thing.OccupiedRect())
            {
                Printer_Plane.PrintPlane(layer, cell.ToVector3ShiftedWithAltitude(AltitudeLayer.MapDataOverlay) + shift, Vector2.one, LinkedDrawMatFrom(thing, cell), extraRotation);
            }
        }
    }

    /// <summary>A valve is drawn over its pipe, with arms that must meet the moved pipes.</summary>
    [HarmonyPatch(typeof(Building_PipeValve), nameof(Building_PipeValve.Graphic), MethodType.Getter)]
    public static class ShiftedValves
    {
        private static readonly Dictionary<Graphic, Graphic> moved = new Dictionary<Graphic, Graphic>();

        private static void Postfix(Building_PipeValve __instance, ref Graphic __result)
        {
            Vector3 shift;
            if (!PipesSideBySide.On || (shift = PipesSideBySide.ShiftOf(__instance.GetComp<CompPipeValve>().Props.pipeNet)) == Vector3.zero)
            {
                return;
            }
            if (!moved.TryGetValue(__result, out Graphic graphic))
            {
                graphic = new Graphic_Single();
                graphic.Init(new GraphicRequest(typeof(Graphic_Single), __result.path, __result.Shader, __result.drawSize, __result.color, __result.colorTwo,
                    new GraphicData { drawOffset = shift }, 0, null, null));
                moved[__result] = graphic;
            }
            __result = graphic;
        }
    }
}
