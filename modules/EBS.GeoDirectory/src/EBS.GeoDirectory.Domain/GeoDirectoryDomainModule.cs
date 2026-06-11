using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace EBS.GeoDirectory;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(GeoDirectoryDomainSharedModule)
)]
public class GeoDirectoryDomainModule : AbpModule
{

}
