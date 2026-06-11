using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;
using Volo.Abp.MongoDB;

namespace EBS.GeoDirectory.MongoDB;

[DependsOn(
    typeof(GeoDirectoryDomainModule),
    typeof(AbpMongoDbModule)
    )]
public class GeoDirectoryMongoDbModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddMongoDbContext<GeoDirectoryMongoDbContext>(options =>
        {
                /* Add custom repositories here. Example:
                 * options.AddRepository<Question, MongoQuestionRepository>();
                 */
        });
    }
}
