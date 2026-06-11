using Volo.Abp.Modularity;

namespace EBS.GeoDirectory;

[DependsOn(
    typeof(GeoDirectoryApplicationModule),
    typeof(GeoDirectoryDomainTestModule)
    )]
public class GeoDirectoryApplicationTestModule : AbpModule
{

}
