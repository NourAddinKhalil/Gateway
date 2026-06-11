using EBS.Gateway.Samples;
using Xunit;

namespace EBS.Gateway.EntityFrameworkCore.Domains;

[Collection(GatewayTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<GatewayEntityFrameworkCoreTestModule>
{

}
