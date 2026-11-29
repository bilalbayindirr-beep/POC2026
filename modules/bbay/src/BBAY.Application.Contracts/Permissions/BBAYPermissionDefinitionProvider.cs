using BBAY.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace BBAY.Permissions;

public class BBAYPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(BBAYPermissions.GroupName, L("Permission:BBAY"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<BBAYResource>(name);
    }
}
