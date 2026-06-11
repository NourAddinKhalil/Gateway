using Volo.Abp.Modularity;

namespace EBS.GeoDirectory;

[DependsOn(
    typeof(GeoDirectoryDomainModule),
    typeof(GeoDirectoryTestBaseModule)
)]
public class GeoDirectoryDomainTestModule : AbpModule
{

}
