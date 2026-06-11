using EBS.GeoDirectory.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace EBS.GeoDirectory;

public abstract class GeoDirectoryController : AbpControllerBase
{
    protected GeoDirectoryController()
    {
        LocalizationResource = typeof(GeoDirectoryResource);
    }
}
