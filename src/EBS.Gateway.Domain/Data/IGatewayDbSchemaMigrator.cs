using System.Threading.Tasks;

namespace EBS.Gateway.Data;

public interface IGatewayDbSchemaMigrator
{
    Task MigrateAsync();
}
