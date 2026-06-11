using Volo.Abp.Modularity;

namespace EBS.GeoDirectory;

/* Inherit from this class for your domain layer tests.
 * See SampleManager_Tests for example.
 */
public abstract class GeoDirectoryDomainTestBase<TStartupModule> : GeoDirectoryTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
