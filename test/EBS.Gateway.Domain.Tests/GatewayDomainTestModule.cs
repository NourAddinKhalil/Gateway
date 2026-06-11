using Volo.Abp.Modularity;

namespace EBS.Gateway;

[DependsOn(
    typeof(GatewayDomainModule),
    typeof(GatewayTestBaseModule)
)]
public class GatewayDomainTestModule : AbpModule
{

}
