using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace POC2026.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class POC2026DbContextFactory : IDesignTimeDbContextFactory<POC2026DbContext>
{
    public POC2026DbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        POC2026EfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<POC2026DbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new POC2026DbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../POC2026.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}
