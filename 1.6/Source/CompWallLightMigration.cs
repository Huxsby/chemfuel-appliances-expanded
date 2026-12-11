using System;
using RimWorld;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>
    /// Moves a chemfuel wall light saved the old way to where it hangs now.
    ///
    /// Up to 1.0.4 the light sat on the wall's own tile (VEF's PlaceWorker_OnWall), its rotation
    /// pointing to the side it lit. That tile is where pipes and conduits run under the wall, and
    /// PipeSystem destroys the pipes under every chemfuel refuelable it spawns. From 1.0.5 it hangs like vanilla's WallLamp: on the floor tile in front of the
    /// wall, its rotation pointing to the wall. A Def cannot move what a save already holds, so
    /// once the map has loaded a light found inside a wall goes to the tile it lit, turned to face
    /// the wall: same light, fuel, colour and switch. If something there leaves no room for it, it
    /// is uninstalled next to the wall instead and the player is told.
    ///
    /// Respawned as after a load, so PipeSystem does not take the pipes of its new tile either.
    /// Only runs once per light: afterwards no wall is inside its tile.
    ///
    /// Before an uninstall, VEF's glower gets the tick it is waiting for: it marks itself dirty on
    /// spawn and settles on its first tick, and a light minified before that tried to settle
    /// inside its box, with no map, and threw on every tick. By name: this assembly does not reference VEF.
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
