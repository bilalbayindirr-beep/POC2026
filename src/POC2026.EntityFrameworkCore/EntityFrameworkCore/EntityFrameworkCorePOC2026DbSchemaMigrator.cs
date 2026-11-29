using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using POC2026.Data;
using Volo.Abp.DependencyInjection;

namespace POC2026.EntityFrameworkCore;

public class EntityFrameworkCorePOC2026DbSchemaMigrator
    : IPOC2026DbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCorePOC2026DbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the POC2026DbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<POC2026DbContext>()
            .Database
            .MigrateAsync();
    }
}
