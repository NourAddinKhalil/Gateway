using Volo.Abp.Modularity;

namespace EBS.Gateway;

public abstract class GatewayApplicationTestBase<TStartupModule> : GatewayTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
