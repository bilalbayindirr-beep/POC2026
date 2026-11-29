using POC2026.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace POC2026.Web.Pages;

public abstract class POC2026PageModel : AbpPageModel
{
    protected POC2026PageModel()
    {
        LocalizationResourceType = typeof(POC2026Resource);
    }
}
