using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace EBS.GeoDirectory.EntityFrameworkCore;

public class GeoDirectoryHttpApiHostMigrationsDbContextFactory : IDesignTimeDbContextFactory<GeoDirectoryHttpApiHostMigrationsDbContext>
{
    public GeoDirectoryHttpApiHostMigrationsDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();

        var builder = new DbContextOptionsBuilder<GeoDirectoryHttpApiHostMigrationsDbContext>()
            .UseSqlServer(configuration.GetConnectionString("GeoDirectory"));

        return new GeoDirectoryHttpApiHostMigrationsDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}
