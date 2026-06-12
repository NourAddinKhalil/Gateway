using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using EBS.GeoDirectory.Permissions;
using EBS.GeoDirectory.Translations;

namespace EBS.GeoDirectory.Governorates;

[Authorize(GeoDirectoryPermissions.Governorates.Default)]
public class GovernorateAppService : ApplicationService, IGovernorateAppService
{
    private readonly IGovernorateRepository _governorateRepository;
    private readonly IGeoTranslationRepository _translationRepository;

    public GovernorateAppService(IGovernorateRepository governorateRepository, IGeoTranslationRepository translationRepository)
    {
        _governorateRepository = governorateRepository;
        _translationRepository = translationRepository;
    }

    public async Task<GovernorateDto> GetAsync(Guid id)
    {
        var governorate = await _governorateRepository.GetAsync(id);
        var dto = ObjectMapper.Map<Governorate, GovernorateDto>(governorate);

        var translations = await _translationRepository.GetTranslationsAsync(GeoEntityType.Governorate, id);
        GeoTranslationHelper.ApplyTranslation(dto, translations, System.Globalization.CultureInfo.CurrentUICulture.Name, "Name", (d, name) => d.Name = name);

        return dto;
    }

    public async Task<PagedResultDto<GovernorateDto>> GetListAsync(GetGovernoratesInput input)
    {
        var totalCount = await _governorateRepository.GetCountAsync(input.Filter, input.CountryId, input.IsActive);
        var list = await _governorateRepository.GetListAsync(
            input.Filter, 
            input.CountryId,
            input.IsActive, 
            input.Sorting, 
            input.MaxResultCount, 
            input.SkipCount);

        var dtos = ObjectMapper.Map<List<Governorate>, List<GovernorateDto>>(list);

        var ids = dtos.Select(x => x.Id).ToList();
        var translations = await _translationRepository.GetTranslationDictionaryAsync(GeoEntityType.Governorate, ids, System.Globalization.CultureInfo.CurrentUICulture.Name);
        GeoTranslationHelper.ApplyTranslations(dtos, translations, x => x.Id, "Name", (x, name) => x.Name = name);

        return new PagedResultDto<GovernorateDto>(totalCount, dtos);
    }

    [Authorize(GeoDirectoryPermissions.Governorates.Create)]
    public async Task<GovernorateDto> CreateAsync(GovernorateCreateDto input)
    {
        var governorate = new Governorate(
            GuidGenerator.Create(),
            input.CountryId,
            input.Code,
            input.NameAr, // DefaultName
            input.IsActive,
            input.SortOrder
        );

        await _governorateRepository.InsertAsync(governorate);

        if (!string.IsNullOrWhiteSpace(input.NameAr))
            await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.Governorate, governorate.Id, "ar", "Name", input.NameAr));

        if (!string.IsNullOrWhiteSpace(input.NameEn))
            await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.Governorate, governorate.Id, "en", "Name", input.NameEn));

        return ObjectMapper.Map<Governorate, GovernorateDto>(governorate);
    }

    [Authorize(GeoDirectoryPermissions.Governorates.Edit)]
    public async Task<GovernorateDto> UpdateAsync(Guid id, GovernorateUpdateDto input)
    {
        var governorate = await _governorateRepository.GetAsync(id);
        
        governorate.CountryId = input.CountryId;
        governorate.Code = input.Code;
        governorate.DefaultName = input.NameAr;
        governorate.IsActive = input.IsActive;
        governorate.SortOrder = input.SortOrder;

        await _governorateRepository.UpdateAsync(governorate);

        var existingTranslations = await _translationRepository.GetTranslationsAsync(GeoEntityType.Governorate, id);
        
        var arTrans = existingTranslations.FirstOrDefault(x => x.LanguageCode == "ar" && x.FieldName == "Name");
        if (arTrans != null) { arTrans.Value = input.NameAr; await _translationRepository.UpdateAsync(arTrans); }
        else if (!string.IsNullOrWhiteSpace(input.NameAr)) await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.Governorate, id, "ar", "Name", input.NameAr));

        var enTrans = existingTranslations.FirstOrDefault(x => x.LanguageCode == "en" && x.FieldName == "Name");
        if (enTrans != null) { enTrans.Value = input.NameEn; await _translationRepository.UpdateAsync(enTrans); }
        else if (!string.IsNullOrWhiteSpace(input.NameEn)) await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.Governorate, id, "en", "Name", input.NameEn));

        return ObjectMapper.Map<Governorate, GovernorateDto>(governorate);
    }

    [Authorize(GeoDirectoryPermissions.Governorates.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var translations = await _translationRepository.GetTranslationsAsync(GeoEntityType.Governorate, id);
        foreach (var translation in translations)
        {
            await _translationRepository.DeleteAsync(translation);
        }
        await _governorateRepository.DeleteAsync(id);
    }

    public async Task<List<GovernorateLookupDto>> GetLookupAsync(Guid countryId)
    {
        var list = await _governorateRepository.GetListAsync(countryId: countryId, isActive: true, sorting: nameof(Governorate.SortOrder));
        var dtos = ObjectMapper.Map<List<Governorate>, List<GovernorateLookupDto>>(list);
        
        var ids = dtos.Select(x => x.Id).ToList();
        var translations = await _translationRepository.GetTranslationDictionaryAsync(GeoEntityType.Governorate, ids, System.Globalization.CultureInfo.CurrentUICulture.Name);
        GeoTranslationHelper.ApplyTranslations(dtos, translations, x => x.Id, "Name", (x, name) => x.Name = name);
        
        return dtos;
    }
}
