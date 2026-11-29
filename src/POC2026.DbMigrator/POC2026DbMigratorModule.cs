using POC2026.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace POC2026.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(POC2026EntityFrameworkCoreModule),
    typeof(POC2026ApplicationContractsModule)
)]
public class POC2026DbMigratorModule : AbpModule
{
}
