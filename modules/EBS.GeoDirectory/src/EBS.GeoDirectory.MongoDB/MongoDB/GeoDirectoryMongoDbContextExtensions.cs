using Volo.Abp;
using Volo.Abp.MongoDB;

namespace EBS.GeoDirectory.MongoDB;

public static class GeoDirectoryMongoDbContextExtensions
{
    public static void ConfigureGeoDirectory(
        this IMongoModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));
    }
}
