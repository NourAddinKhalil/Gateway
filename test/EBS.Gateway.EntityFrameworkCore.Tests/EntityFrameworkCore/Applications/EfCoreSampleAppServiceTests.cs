using EBS.Gateway.Samples;
using Xunit;

namespace EBS.Gateway.EntityFrameworkCore.Applications;

[Collection(GatewayTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<GatewayEntityFrameworkCoreTestModule>
{

}
