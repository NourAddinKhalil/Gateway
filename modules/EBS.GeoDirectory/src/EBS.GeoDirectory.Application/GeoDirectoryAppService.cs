using EBS.GeoDirectory.Localization;
using Volo.Abp.Application.Services;

namespace EBS.GeoDirectory;

public abstract class GeoDirectoryAppService : ApplicationService
{
    protected GeoDirectoryAppService()
    {
        LocalizationResource = typeof(GeoDirectoryResource);
        ObjectMapperContext = typeof(GeoDirectoryApplicationModule);
    }
}
