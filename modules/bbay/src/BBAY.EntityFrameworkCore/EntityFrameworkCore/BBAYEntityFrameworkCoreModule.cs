using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace BBAY.EntityFrameworkCore;

[DependsOn(
    typeof(BBAYDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class BBAYEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<BBAYDbContext>(options =>
        {
            options.AddDefaultRepositories<IBBAYDbContext>(includeAllEntities: true);
            
            /* Add custom repositories here. Example:
            * options.AddRepository<Question, EfCoreQuestionRepository>();
            */
        });
    }
}
