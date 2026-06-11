using Microsoft.Extensions.Localization;
using EBS.Gateway.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace EBS.Gateway;

[Dependency(ReplaceServices = true)]
public class GatewayBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<GatewayResource> _localizer;

    public GatewayBrandingProvider(IStringLocalizer<GatewayResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
