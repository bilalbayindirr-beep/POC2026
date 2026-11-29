using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace BBAY.EntityFrameworkCore;

[ConnectionStringName(BBAYDbProperties.ConnectionStringName)]
public class BBAYDbContext : AbpDbContext<BBAYDbContext>, IBBAYDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */

    public BBAYDbContext(DbContextOptions<BBAYDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureBBAY();
    }
}
