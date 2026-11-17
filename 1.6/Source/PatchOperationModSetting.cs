using System.Xml;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>
    /// Applies its <c>match</c> operation only while one of the mod's settings is on. XML
    /// patches cannot read mod settings, and some content the mod adds to other mods (the
    /// deepchem refinery's synthread and neutroamine) duplicates what other mods already do
    /// with their own balance, so players asked to turn it off.
    ///
    /// Mod settings are read before patching (LoadedModManager.LoadAllActiveMods runs
    /// CreateModClasses before LoadModXML), so the setting is known here; a change takes
    /// effect on the next start.
    /// </summary>
    public class PatchOperationModSetting : PatchOperation
    {
        public string setting;
        public PatchOperation match;

        // Public, not protected: Krafs.Publicizer makes the game's members public at build time,
        // and the runtime accepts an override that widens access.
        public override bool ApplyWorker(XmlDocument xml)
        {
            AppliancesExpandedSettings settings = AppliancesExpandedMod.Settings ?? new AppliancesExpandedSettings();
            bool on;
            switch (setting)
            {
                case nameof(AppliancesExpandedSettings.refineSynthread):
                    on = settings.refineSynthread;
                    break;
                case nameof(AppliancesExpandedSettings.refineNeutroamine):
                    on = settings.refineNeutroamine;
                    break;
                default:
                    Log.Error($"[Chemfuel Appliances] PatchOperationModSetting: unknown setting '{setting}'");
                    return false;
            }
            return !on || match == null || match.Apply(xml);
        }
    }
}
