using POC2026.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace POC2026.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class POC2026Controller : AbpControllerBase
{
    protected POC2026Controller()
    {
        LocalizationResource = typeof(POC2026Resource);
    }
}
