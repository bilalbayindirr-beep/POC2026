using System.Threading.Tasks;

namespace POC2026.Data;

public interface IPOC2026DbSchemaMigrator
{
    Task MigrateAsync();
}
