using Volo.Abp.Modularity;

namespace EBS.Gateway;

[DependsOn(
    typeof(GatewayApplicationModule),
    typeof(GatewayDomainTestModule)
)]
public class GatewayApplicationTestModule : AbpModule
{

}
