using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using EBS.GeoDirectory.Permissions;
using EBS.GeoDirectory.Translations;

namespace EBS.GeoDirectory.Countries;

[Authorize(GeoDirectoryPermissions.Countries.Default)]
public class CountryAppService : ApplicationService, ICountryAppService
{
    private readonly ICountryRepository _countryRepository;
    private readonly IGeoTranslationRepository _translationRepository;

    public CountryAppService(ICountryRepository countryRepository, IGeoTranslationRepository translationRepository)
    {
        _countryRepository = countryRepository;
        _translationRepository = translationRepository;
    }

    public async Task<CountryDto> GetAsync(Guid id)
    {
        var country = await _countryRepository.GetAsync(id);
        var dto = ObjectMapper.Map<Country, CountryDto>(country);

        var translations = await _translationRepository.GetTranslationsAsync(GeoEntityType.Country, id);
        GeoTranslationHelper.ApplyTranslation(dto, translations, System.Globalization.CultureInfo.CurrentUICulture.Name, "Name", (d, name) => d.Name = name);

        return dto;
    }

    public async Task<PagedResultDto<CountryDto>> GetListAsync(GetCountriesInput input)
    {
        var totalCount = await _countryRepository.GetCountAsync(input.Filter, input.IsActive);
        var list = await _countryRepository.GetListAsync(
            input.Filter, 
            input.IsActive, 
            input.Sorting, 
            input.MaxResultCount, 
            input.SkipCount);

        var dtos = ObjectMapper.Map<List<Country>, List<CountryDto>>(list);

        var ids = dtos.Select(x => x.Id).ToList();
        var translations = await _translationRepository.GetTranslationDictionaryAsync(GeoEntityType.Country, ids, System.Globalization.CultureInfo.CurrentUICulture.Name);
        GeoTranslationHelper.ApplyTranslations(dtos, translations, x => x.Id, "Name", (x, name) => x.Name = name);

        return new PagedResultDto<CountryDto>(totalCount, dtos);
    }

    [Authorize(GeoDirectoryPermissions.Countries.Create)]
    public async Task<CountryDto> CreateAsync(CountryCreateDto input)
    {
        var country = new Country(
            GuidGenerator.Create(),
            input.Code,
            input.NameAr, // DefaultName
            input.Nationality,
            input.IsActive,
            input.SortOrder
        );

        await _countryRepository.InsertAsync(country);

        if (!string.IsNullOrWhiteSpace(input.NameAr))
            await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.Country, country.Id, "ar", "Name", input.NameAr));

        if (!string.IsNullOrWhiteSpace(input.NameEn))
            await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.Country, country.Id, "en", "Name", input.NameEn));

        return ObjectMapper.Map<Country, CountryDto>(country);
    }

    [Authorize(GeoDirectoryPermissions.Countries.Edit)]
    public async Task<CountryDto> UpdateAsync(Guid id, CountryUpdateDto input)
    {
        var country = await _countryRepository.GetAsync(id);
        
        country.Code = input.Code;
        country.DefaultName = input.NameAr;
        country.Nationality = input.Nationality;
        country.IsActive = input.IsActive;
        country.SortOrder = input.SortOrder;

        await _countryRepository.UpdateAsync(country);

        var existingTranslations = await _translationRepository.GetTranslationsAsync(GeoEntityType.Country, id);
        
        var arTrans = existingTranslations.FirstOrDefault(x => x.LanguageCode == "ar" && x.FieldName == "Name");
        if (arTrans != null) { arTrans.Value = input.NameAr; await _translationRepository.UpdateAsync(arTrans); }
        else if (!string.IsNullOrWhiteSpace(input.NameAr)) await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.Country, id, "ar", "Name", input.NameAr));

        var enTrans = existingTranslations.FirstOrDefault(x => x.LanguageCode == "en" && x.FieldName == "Name");
        if (enTrans != null) { enTrans.Value = input.NameEn; await _translationRepository.UpdateAsync(enTrans); }
        else if (!string.IsNullOrWhiteSpace(input.NameEn)) await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.Country, id, "en", "Name", input.NameEn));

        return ObjectMapper.Map<Country, CountryDto>(country);
    }

    [Authorize(GeoDirectoryPermissions.Countries.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var translations = await _translationRepository.GetTranslationsAsync(GeoEntityType.Country, id);
        foreach (var translation in translations)
        {
            await _translationRepository.DeleteAsync(translation);
        }
        await _countryRepository.DeleteAsync(id);
    }

    public async Task<List<CountryLookupDto>> GetLookupAsync()
    {
        var list = await _countryRepository.GetListAsync(isActive: true, sorting: nameof(Country.SortOrder));
        var dtos = ObjectMapper.Map<List<Country>, List<CountryLookupDto>>(list);
        
        var ids = dtos.Select(x => x.Id).ToList();
        var translations = await _translationRepository.GetTranslationDictionaryAsync(GeoEntityType.Country, ids, System.Globalization.CultureInfo.CurrentUICulture.Name);
        GeoTranslationHelper.ApplyTranslations(dtos, translations, x => x.Id, "Name", (x, name) => x.Name = name);
        
        return dtos;
    }
}
