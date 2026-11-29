using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace BBAY.EntityFrameworkCore;

[ConnectionStringName(BBAYDbProperties.ConnectionStringName)]
public interface IBBAYDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}
