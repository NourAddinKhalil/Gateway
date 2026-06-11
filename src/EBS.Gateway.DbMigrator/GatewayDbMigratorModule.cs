using EBS.Gateway.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace EBS.Gateway.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(GatewayEntityFrameworkCoreModule),
    typeof(GatewayApplicationContractsModule)
    )]
public class GatewayDbMigratorModule : AbpModule
{
}
