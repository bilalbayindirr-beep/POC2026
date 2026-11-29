using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace POC2026.Data;

/* This is used if database provider does't define
 * IPOC2026DbSchemaMigrator implementation.
 */
public class NullPOC2026DbSchemaMigrator : IPOC2026DbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
