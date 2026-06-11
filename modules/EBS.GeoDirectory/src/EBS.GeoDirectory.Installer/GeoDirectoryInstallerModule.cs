using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace EBS.GeoDirectory;

[DependsOn(
    typeof(AbpVirtualFileSystemModule)
    )]
public class GeoDirectoryInstallerModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<GeoDirectoryInstallerModule>();
        });
    }
}
