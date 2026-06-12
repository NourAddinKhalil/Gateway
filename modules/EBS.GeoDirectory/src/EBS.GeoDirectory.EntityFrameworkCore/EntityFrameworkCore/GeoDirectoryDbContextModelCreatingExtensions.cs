using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;
using EBS.GeoDirectory.Countries;
using EBS.GeoDirectory.Governorates;
using EBS.GeoDirectory.Districts;
using EBS.GeoDirectory.SubDistricts;
using EBS.GeoDirectory.Villages;
using EBS.GeoDirectory.Translations;

namespace EBS.GeoDirectory.EntityFrameworkCore;

public static class GeoDirectoryDbContextModelCreatingExtensions
{
    public static void ConfigureGeoDirectory(
        this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        var prefix = GeoDirectoryDbProperties.DbTablePrefix;
        var schema = GeoDirectoryDbProperties.DbSchema;

        builder.Entity<GeoTranslation>(b =>
        {
            b.ToTable(prefix + "Translations", schema);
            b.ConfigureByConvention();
            b.Property(x => x.EntityType).IsRequired().HasMaxLength(GeoTranslationConsts.MaxEntityTypeLength).HasConversion<string>();
            b.Property(x => x.LanguageCode).IsRequired().HasMaxLength(GeoTranslationConsts.MaxLanguageCodeLength);
            b.Property(x => x.FieldName).IsRequired().HasMaxLength(GeoTranslationConsts.MaxFieldNameLength);
            b.Property(x => x.Value).IsRequired().HasMaxLength(GeoTranslationConsts.MaxNameLength);
            
            b.HasIndex(x => new { x.EntityType, x.EntityId, x.LanguageCode, x.FieldName }).IsUnique();
            b.HasIndex(x => new { x.EntityId, x.LanguageCode });
        });

        builder.Entity<Country>(b =>
        {
            b.ToTable(prefix + "Countries", schema);
            b.ConfigureByConvention();
            b.Property(x => x.Code).HasMaxLength(CountryConsts.MaxCodeLength);
            b.Property(x => x.DefaultName).IsRequired().HasMaxLength(CountryConsts.MaxDefaultNameLength);
            b.Property(x => x.Nationality).HasMaxLength(CountryConsts.MaxNationalityLength);
            
            b.HasIndex(x => x.Code).IsUnique();
            
            b.HasMany(x => x.Governorates).WithOne(x => x.Country).HasForeignKey(x => x.CountryId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Governorate>(b =>
        {
            b.ToTable(prefix + "Governorates", schema);
            b.ConfigureByConvention();
            b.Property(x => x.Code).HasMaxLength(GovernorateConsts.MaxCodeLength);
            b.Property(x => x.DefaultName).IsRequired().HasMaxLength(GovernorateConsts.MaxDefaultNameLength);
            
            b.HasIndex(x => x.Code);
            
            b.HasMany(x => x.Districts).WithOne(x => x.Governorate).HasForeignKey(x => x.GovernorateId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<District>(b =>
        {
            b.ToTable(prefix + "Districts", schema);
            b.ConfigureByConvention();
            b.Property(x => x.Code).HasMaxLength(DistrictConsts.MaxCodeLength);
            b.Property(x => x.DefaultName).IsRequired().HasMaxLength(DistrictConsts.MaxDefaultNameLength);
            
            b.HasIndex(x => x.Code);
            
            b.HasMany(x => x.SubDistricts).WithOne(x => x.District).HasForeignKey(x => x.DistrictId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<SubDistrict>(b =>
        {
            b.ToTable(prefix + "SubDistricts", schema);
            b.ConfigureByConvention();
            b.Property(x => x.Code).HasMaxLength(SubDistrictConsts.MaxCodeLength);
            b.Property(x => x.DefaultName).IsRequired().HasMaxLength(SubDistrictConsts.MaxDefaultNameLength);
            
            b.HasIndex(x => x.Code);
            
            b.HasMany(x => x.Villages).WithOne(x => x.SubDistrict).HasForeignKey(x => x.SubDistrictId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Village>(b =>
        {
            b.ToTable(prefix + "Villages", schema);
            b.ConfigureByConvention();
            b.Property(x => x.Code).HasMaxLength(VillageConsts.MaxCodeLength);
            b.Property(x => x.DefaultName).IsRequired().HasMaxLength(VillageConsts.MaxDefaultNameLength);
            
            b.HasIndex(x => x.Code);
        });
    }
}
