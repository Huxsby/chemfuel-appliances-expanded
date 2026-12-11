using PipeSystem;

namespace VChemEAppliances
{
    /// <summary>
    /// The pipe connector of the chemfuel wall light, so it is refilled from the chemfuel pipes
    /// like any chemfuel refuelable, without acting as a pipe.
    ///
    /// PipeSystem gives every chemfuel refuelable a CompRefillWithPipes (AutoLinkRefuelables),
    /// whose first spawn destroys the pipes on its tiles (CompResource.RemovePipes): a building
    /// standing on the floor takes the pipe's place. The wall light hangs on the wall: a pipe on
    /// the floor tile under it is not in its way and must stay. RemovePipes
    /// is skipped only on a load, so this spawns as one; nothing else in CompResource or
    /// CompRefillWithPipes reads that flag. Declared in 1.6/VChemE/Patches/WallLight.xml, which
    /// makes AutoLinkRefuelables skip the light (it already has a connector for chemfuel).
    /// </summary>
    public class CompRefillWithPipesWallMounted : CompRefillWithPipes
    {
        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(true);
        }
    }
}
