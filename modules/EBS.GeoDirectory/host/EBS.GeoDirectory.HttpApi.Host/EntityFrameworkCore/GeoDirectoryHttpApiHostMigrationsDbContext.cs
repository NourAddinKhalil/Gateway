using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace EBS.GeoDirectory.EntityFrameworkCore;

public class GeoDirectoryHttpApiHostMigrationsDbContext : AbpDbContext<GeoDirectoryHttpApiHostMigrationsDbContext>
{
    public GeoDirectoryHttpApiHostMigrationsDbContext(DbContextOptions<GeoDirectoryHttpApiHostMigrationsDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ConfigureGeoDirectory();
    }
}
