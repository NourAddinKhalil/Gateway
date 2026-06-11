using System;
using Volo.Abp.Data;
using Volo.Abp.Modularity;
using Volo.Abp.Uow;

namespace EBS.GeoDirectory.MongoDB;

[DependsOn(
    typeof(GeoDirectoryApplicationTestModule),
    typeof(GeoDirectoryMongoDbModule)
)]
public class GeoDirectoryMongoDbTestModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpDbConnectionOptions>(options =>
        {
            options.ConnectionStrings.Default = MongoDbFixture.GetRandomConnectionString();
        });
    }
}
