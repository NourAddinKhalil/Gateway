using Localization.Resources.AbpUi;
using EBS.GeoDirectory.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Microsoft.Extensions.DependencyInjection;

namespace EBS.GeoDirectory;

[DependsOn(
    typeof(GeoDirectoryApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule))]
public class GeoDirectoryHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(GeoDirectoryHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<GeoDirectoryResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
