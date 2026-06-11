using Volo.Abp.Modularity;

namespace EBS.GeoDirectory;

/* Inherit from this class for your application layer tests.
 * See SampleAppService_Tests for example.
 */
public abstract class GeoDirectoryApplicationTestBase<TStartupModule> : GeoDirectoryTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
