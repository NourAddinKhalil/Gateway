using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Uow;
using EBS.GeoDirectory.Countries;
using EBS.GeoDirectory.Governorates;
using EBS.GeoDirectory.Districts;
using EBS.GeoDirectory.SubDistricts;
using EBS.GeoDirectory.Villages;
using EBS.GeoDirectory.Translations;

namespace EBS.GeoDirectory.Data;

public class GeoDirectoryDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly ICountryRepository _countryRepository;
    private readonly IGovernorateRepository _governorateRepository;
    private readonly IDistrictRepository _districtRepository;
    private readonly ISubDistrictRepository _subDistrictRepository;
    private readonly IVillageRepository _villageRepository;
    private readonly IGeoTranslationRepository _translationRepository;
    private readonly IGuidGenerator _guidGenerator;

    public GeoDirectoryDataSeedContributor(
        ICountryRepository countryRepository,
        IGovernorateRepository governorateRepository,
        IDistrictRepository districtRepository,
        ISubDistrictRepository subDistrictRepository,
        IVillageRepository villageRepository,
        IGeoTranslationRepository translationRepository,
        IGuidGenerator guidGenerator)
    {
        _countryRepository = countryRepository;
        _governorateRepository = governorateRepository;
        _districtRepository = districtRepository;
        _subDistrictRepository = subDistrictRepository;
        _villageRepository = villageRepository;
        _translationRepository = translationRepository;
        _guidGenerator = guidGenerator;
    }

    [UnitOfWork]
    public async Task SeedAsync(DataSeedContext context)
    {
        // Check if data already exists
        if (await _countryRepository.GetCountAsync() > 0)
        {
            return;
        }

        var json = ReadYemenDataJson();
        if (string.IsNullOrWhiteSpace(json))
        {
            return;
        }

        var yemenData = JsonSerializer.Deserialize<YemenDataModel>(json);
        if (yemenData == null) return;

        var translations = new List<GeoTranslation>();
        
        // 1. Create Country
        var countryId = _guidGenerator.Create();
        var country = new Country(countryId, yemenData.Iso2 ?? "YE", yemenData.ArabicName, "Yemeni", true, 1);
        await _countryRepository.InsertAsync(country);
        
        translations.Add(new GeoTranslation(_guidGenerator.Create(), GeoEntityType.Country, countryId, "ar", yemenData.ArabicName));
        translations.Add(new GeoTranslation(_guidGenerator.Create(), GeoEntityType.Country, countryId, "en", yemenData.EnglishName));

        var governorates = new List<Governorate>();
        var districts = new List<District>();
        var subDistricts = new List<SubDistrict>();
        var villages = new List<Village>();

        // We process in loops and build up lists
        int govOrder = 1;
        foreach (var govData in yemenData.Governorates)
        {
            var govId = _guidGenerator.Create();
            governorates.Add(new Governorate(govId, countryId, govData.Id.ToString(), govData.NameAr, true, govOrder++));
            translations.Add(new GeoTranslation(_guidGenerator.Create(), GeoEntityType.Governorate, govId, "ar", govData.NameAr));
            translations.Add(new GeoTranslation(_guidGenerator.Create(), GeoEntityType.Governorate, govId, "en", govData.NameEn));

            if (govData.Districts == null) continue;

            int distOrder = 1;
            foreach (var distData in govData.Districts)
            {
                var distId = _guidGenerator.Create();
                districts.Add(new District(distId, govId, distData.Id.ToString(), distData.NameAr, true, distOrder++));
                translations.Add(new GeoTranslation(_guidGenerator.Create(), GeoEntityType.District, distId, "ar", distData.NameAr));
                translations.Add(new GeoTranslation(_guidGenerator.Create(), GeoEntityType.District, distId, "en", distData.NameEn));

                if (distData.Uzlahs == null) continue;

                int subDistOrder = 1;
                foreach (var uzlahData in distData.Uzlahs)
                {
                    var subDistId = _guidGenerator.Create();
                    subDistricts.Add(new SubDistrict(subDistId, distId, uzlahData.Id.ToString(), uzlahData.NameAr, true, subDistOrder++));
                    translations.Add(new GeoTranslation(_guidGenerator.Create(), GeoEntityType.SubDistrict, subDistId, "ar", uzlahData.NameAr));
                    translations.Add(new GeoTranslation(_guidGenerator.Create(), GeoEntityType.SubDistrict, subDistId, "en", uzlahData.NameEn));

                    if (uzlahData.Villages == null) continue;

                    int vilOrder = 1;
                    foreach (var vilData in uzlahData.Villages)
                    {
                        var vilId = _guidGenerator.Create();
                        villages.Add(new Village(vilId, subDistId, vilData.Id.ToString(), vilData.NameAr, true, vilOrder++));
                        translations.Add(new GeoTranslation(_guidGenerator.Create(), GeoEntityType.Village, vilId, "ar", vilData.NameAr));
                        translations.Add(new GeoTranslation(_guidGenerator.Create(), GeoEntityType.Village, vilId, "en", vilData.NameEn));
                    }
                }
            }
        }

        // Insert in batches
        await InsertInBatchesAsync(_governorateRepository, governorates);
        await InsertInBatchesAsync(_districtRepository, districts);
        await InsertInBatchesAsync(_subDistrictRepository, subDistricts);
        await InsertInBatchesAsync(_villageRepository, villages);
        await InsertInBatchesAsync(_translationRepository, translations);
    }

    private async Task InsertInBatchesAsync<TEntity>(IRepository<TEntity, Guid> repository, List<TEntity> entities, int batchSize = 1000)
        where TEntity : class, Volo.Abp.Domain.Entities.IEntity<Guid>
    {
        for (int i = 0; i < entities.Count; i += batchSize)
        {
            var batch = entities.GetRange(i, Math.Min(batchSize, entities.Count - i));
            await repository.InsertManyAsync(batch, autoSave: true);
        }
    }

    private string ReadYemenDataJson()
    {
        var assembly = typeof(GeoDirectoryDataSeedContributor).Assembly;
        var resourceName = "EBS.GeoDirectory.Data.yemen-info.json";

        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null) return null;

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
