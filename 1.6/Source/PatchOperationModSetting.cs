using System.Xml;
using Verse;

namespace AppliancesExpanded
{
    /// <summary>
    /// Applies its <c>match</c> operation only while one of the mod's settings is on. Settings are read
    /// before patching, so a change takes effect on the next start.
    /// </summary>
    public class PatchOperationModSetting : PatchOperation
    {
        public string setting;
        public PatchOperation match;

        // Public because the reference assemblies are publicized; the runtime accepts the wider access.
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
