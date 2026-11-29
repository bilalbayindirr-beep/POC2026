using POC2026.Localization;
using Volo.Abp.Application.Services;

namespace POC2026;

/* Inherit your application services from this class.
 */
public abstract class POC2026AppService : ApplicationService
{
    protected POC2026AppService()
    {
        LocalizationResource = typeof(POC2026Resource);
    }
}
