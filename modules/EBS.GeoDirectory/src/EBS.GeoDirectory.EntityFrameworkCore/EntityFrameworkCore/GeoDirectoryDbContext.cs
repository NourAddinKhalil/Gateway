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
public class GeoDirectoryDbContext : AbpDbContext<GeoDirectoryDbContext>, IGeoDirectoryDbContext
{
    public DbSet<Country> Countries { get; set; }
    public DbSet<Governorate> Governorates { get; set; }
    public DbSet<District> Districts { get; set; }
    public DbSet<SubDistrict> SubDistricts { get; set; }
    public DbSet<Village> Villages { get; set; }
    public DbSet<GeoTranslation> Translations { get; set; }

    public GeoDirectoryDbContext(DbContextOptions<GeoDirectoryDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureGeoDirectory();
    }
}
