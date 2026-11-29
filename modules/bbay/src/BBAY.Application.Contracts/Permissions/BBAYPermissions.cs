using Volo.Abp.Reflection;

namespace BBAY.Permissions;

public class BBAYPermissions
{
    public const string GroupName = "BBAY";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(BBAYPermissions));
    }
}
