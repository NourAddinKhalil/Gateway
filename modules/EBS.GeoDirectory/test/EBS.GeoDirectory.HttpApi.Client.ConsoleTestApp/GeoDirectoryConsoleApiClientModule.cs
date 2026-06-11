using Volo.Abp.Autofac;
using Volo.Abp.Http.Client.IdentityModel;
using Volo.Abp.Modularity;

namespace EBS.GeoDirectory;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(GeoDirectoryHttpApiClientModule),
    typeof(AbpHttpClientIdentityModelModule)
    )]
public class GeoDirectoryConsoleApiClientModule : AbpModule
{

}
