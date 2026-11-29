using Volo.Abp.Settings;

namespace POC2026.Settings;

public class POC2026SettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(POC2026Settings.MySetting1));
    }
}
