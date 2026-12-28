using System;
using RimWorld;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>
    /// Saves from 1.0.4 and earlier have the wall light inside the wall. Once the map has loaded it
    /// moves to the tile it lit, facing the wall; with no room there, it is uninstalled.
    /// Spawned as on a load, so PipeSystem keeps the pipes of the new tile. The glower needs one tick
    /// before an uninstall, or it throws inside the box.
    /// </summary>
    public class CompWallLightMigration : ThingComp
    {
        public override void PostMapInit()
        {
            base.PostMapInit();
            Map map = parent.Map;
            Building inside = parent.Position.GetEdifice(map);
            if (inside == null || inside.def.Fillage != FillCategory.Full)
            {
                return;
            }
            try
            {
                IntVec3 front = parent.Position + parent.Rotation.FacingCell;
                Rot4 towardWall = parent.Rotation.Opposite;
                bool fits = front.InBounds(map);
                foreach (PlaceWorker worker in parent.def.PlaceWorkers ?? new System.Collections.Generic.List<PlaceWorker>())
                {
                    fits = fits && worker.AllowsPlacing(parent.def, front, towardWall, map, parent).Accepted;
                }
                IntVec3 wall = parent.Position;
                if (fits)
                {
                    parent.DeSpawn();
                    GenSpawn.Spawn(parent, front, map, towardWall, WipeMode.Vanish, respawningAfterLoad: true);
                    return;
                }
                foreach (ThingComp comp in parent.AllComps)
                {
                    if (comp.GetType().Name == "CompGlowerExtended")
                    {
                        comp.CompTick();
                    }
                }
                parent.DeSpawn();
                MinifiedThing minified = parent.MakeMinified();
                GenPlace.TryPlaceThing(minified, front.InBounds(map) ? front : wall, map, ThingPlaceMode.Near);
                Messages.Message("AE_WallLightUninstalled".Translate(), minified, MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception ex)
            {
                Log.Error($"[Chemfuel Appliances Expanded] could not move the wall light at {parent.Position} in front of its wall: {ex}");
            }
        }
    }
}
