using PipeSystem;

namespace VChemEAppliances
{
    /// <summary>
    /// Refills the wall light from the chemfuel pipes without taking their place: a connector destroys
    /// the pipes under a new building, except on a load, so this one always spawns as if loaded.
    /// </summary>
    public class CompRefillWithPipesWallMounted : CompRefillWithPipes
    {
        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(true);
        }
    }
}
