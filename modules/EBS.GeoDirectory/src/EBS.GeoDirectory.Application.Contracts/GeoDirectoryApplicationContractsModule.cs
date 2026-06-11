using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace EBS.GeoDirectory;

[DependsOn(
    typeof(GeoDirectoryDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class GeoDirectoryApplicationContractsModule : AbpModule
{

}
