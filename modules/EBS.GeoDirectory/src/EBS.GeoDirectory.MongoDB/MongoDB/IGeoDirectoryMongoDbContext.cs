using Volo.Abp.Data;
using Volo.Abp.MongoDB;

namespace EBS.GeoDirectory.MongoDB;

[ConnectionStringName(GeoDirectoryDbProperties.ConnectionStringName)]
public interface IGeoDirectoryMongoDbContext : IAbpMongoDbContext
{
    /* Define mongo collections here. Example:
     * IMongoCollection<Question> Questions { get; }
     */
}
