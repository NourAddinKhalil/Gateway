using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace EBS.GeoDirectory;

[DependsOn(
    typeof(GeoDirectoryApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class GeoDirectoryHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(GeoDirectoryApplicationContractsModule).Assembly,
            GeoDirectoryRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<GeoDirectoryHttpApiClientModule>();
        });

    }
}
