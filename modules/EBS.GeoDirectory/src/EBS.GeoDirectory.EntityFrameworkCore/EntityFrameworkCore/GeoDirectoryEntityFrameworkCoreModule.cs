using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace EBS.GeoDirectory.EntityFrameworkCore;

[DependsOn(
    typeof(GeoDirectoryDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class GeoDirectoryEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<GeoDirectoryDbContext>(options =>
        {
            /* Add custom repositories here. Example:
             * options.AddRepository<Question, EfCoreQuestionRepository>();
             */
            options.AddRepository<EBS.GeoDirectory.Translations.GeoTranslation, EBS.GeoDirectory.EntityFrameworkCore.Translations.EfCoreGeoTranslationRepository>();
            options.AddRepository<EBS.GeoDirectory.Countries.Country, EBS.GeoDirectory.EntityFrameworkCore.Countries.EfCoreCountryRepository>();
            options.AddRepository<EBS.GeoDirectory.Governorates.Governorate, EBS.GeoDirectory.EntityFrameworkCore.Governorates.EfCoreGovernorateRepository>();
            options.AddRepository<EBS.GeoDirectory.Districts.District, EBS.GeoDirectory.EntityFrameworkCore.Districts.EfCoreDistrictRepository>();
            options.AddRepository<EBS.GeoDirectory.SubDistricts.SubDistrict, EBS.GeoDirectory.EntityFrameworkCore.SubDistricts.EfCoreSubDistrictRepository>();
            options.AddRepository<EBS.GeoDirectory.Villages.Village, EBS.GeoDirectory.EntityFrameworkCore.Villages.EfCoreVillageRepository>();
        });
    }
}
