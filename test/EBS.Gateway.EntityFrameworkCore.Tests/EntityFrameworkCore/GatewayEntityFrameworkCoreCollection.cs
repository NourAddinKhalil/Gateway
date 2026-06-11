using Xunit;

namespace EBS.Gateway.EntityFrameworkCore;

[CollectionDefinition(GatewayTestConsts.CollectionDefinitionName)]
public class GatewayEntityFrameworkCoreCollection : ICollectionFixture<GatewayEntityFrameworkCoreFixture>
{

}
