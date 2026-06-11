using Volo.Abp.Data;
using Volo.Abp.MongoDB;

namespace EBS.GeoDirectory.MongoDB;

[ConnectionStringName(GeoDirectoryDbProperties.ConnectionStringName)]
public class GeoDirectoryMongoDbContext : AbpMongoDbContext, IGeoDirectoryMongoDbContext
{
    /* Add mongo collections here. Example:
     * public IMongoCollection<Question> Questions => Collection<Question>();
     */

    protected override void CreateModel(IMongoModelBuilder modelBuilder)
    {
        base.CreateModel(modelBuilder);

        modelBuilder.ConfigureGeoDirectory();
    }
}
