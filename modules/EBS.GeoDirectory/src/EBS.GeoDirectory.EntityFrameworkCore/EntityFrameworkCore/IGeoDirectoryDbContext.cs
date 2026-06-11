using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;
using EBS.GeoDirectory.Countries;
using EBS.GeoDirectory.Governorates;
using EBS.GeoDirectory.Districts;
using EBS.GeoDirectory.SubDistricts;
using EBS.GeoDirectory.Villages;
using EBS.GeoDirectory.Translations;

namespace EBS.GeoDirectory.EntityFrameworkCore;

[ConnectionStringName(GeoDirectoryDbProperties.ConnectionStringName)]
public interface IGeoDirectoryDbContext : IEfCoreDbContext
{
    DbSet<Country> Countries { get; }
    DbSet<Governorate> Governorates { get; }
    DbSet<District> Districts { get; }
    DbSet<SubDistrict> SubDistricts { get; }
    DbSet<Village> Villages { get; }
    DbSet<GeoTranslation> Translations { get; }
}
