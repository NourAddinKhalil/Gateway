using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using EBS.GeoDirectory.Permissions;
using EBS.GeoDirectory.Translations;

namespace EBS.GeoDirectory.Districts;

[Authorize(GeoDirectoryPermissions.Districts.Default)]
public class DistrictAppService : ApplicationService, IDistrictAppService
{
    private readonly IDistrictRepository _districtRepository;
    private readonly IGeoTranslationRepository _translationRepository;

    public DistrictAppService(IDistrictRepository districtRepository, IGeoTranslationRepository translationRepository)
    {
        _districtRepository = districtRepository;
        _translationRepository = translationRepository;
    }

    public async Task<DistrictDto> GetAsync(Guid id)
    {
        var district = await _districtRepository.GetAsync(id);
        var dto = ObjectMapper.Map<District, DistrictDto>(district);

        var translations = await _translationRepository.GetTranslationsAsync(GeoEntityType.District, id);
        GeoTranslationHelper.ApplyTranslation(dto, translations, System.Globalization.CultureInfo.CurrentUICulture.Name, "Name", (d, name) => d.Name = name);

        return dto;
    }

    public async Task<PagedResultDto<DistrictDto>> GetListAsync(GetDistrictsInput input)
    {
        var totalCount = await _districtRepository.GetCountAsync(input.Filter, input.GovernorateId, input.IsActive);
        var list = await _districtRepository.GetListAsync(
            input.Filter, 
            input.GovernorateId,
            input.IsActive, 
            input.Sorting, 
            input.MaxResultCount, 
            input.SkipCount);

        var dtos = ObjectMapper.Map<List<District>, List<DistrictDto>>(list);

        var ids = dtos.Select(x => x.Id).ToList();
        var translations = await _translationRepository.GetTranslationDictionaryAsync(GeoEntityType.District, ids, System.Globalization.CultureInfo.CurrentUICulture.Name);
        GeoTranslationHelper.ApplyTranslations(dtos, translations, x => x.Id, "Name", (x, name) => x.Name = name);

        return new PagedResultDto<DistrictDto>(totalCount, dtos);
    }

    [Authorize(GeoDirectoryPermissions.Districts.Create)]
    public async Task<DistrictDto> CreateAsync(DistrictCreateDto input)
    {
        var district = new District(
            GuidGenerator.Create(),
            input.GovernorateId,
            input.Code,
            input.NameAr, // DefaultName
            input.IsActive,
            input.SortOrder
        );

        await _districtRepository.InsertAsync(district);

        if (!string.IsNullOrWhiteSpace(input.NameAr))
            await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.District, district.Id, "ar", "Name", input.NameAr));

        if (!string.IsNullOrWhiteSpace(input.NameEn))
            await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.District, district.Id, "en", "Name", input.NameEn));

        return ObjectMapper.Map<District, DistrictDto>(district);
    }

    [Authorize(GeoDirectoryPermissions.Districts.Edit)]
    public async Task<DistrictDto> UpdateAsync(Guid id, DistrictUpdateDto input)
    {
        var district = await _districtRepository.GetAsync(id);
        
        district.GovernorateId = input.GovernorateId;
        district.Code = input.Code;
        district.DefaultName = input.NameAr;
        district.IsActive = input.IsActive;
        district.SortOrder = input.SortOrder;

        await _districtRepository.UpdateAsync(district);

        var existingTranslations = await _translationRepository.GetTranslationsAsync(GeoEntityType.District, id);
        
        var arTrans = existingTranslations.FirstOrDefault(x => x.LanguageCode == "ar" && x.FieldName == "Name");
        if (arTrans != null) { arTrans.Value = input.NameAr; await _translationRepository.UpdateAsync(arTrans); }
        else if (!string.IsNullOrWhiteSpace(input.NameAr)) await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.District, id, "ar", "Name", input.NameAr));

        var enTrans = existingTranslations.FirstOrDefault(x => x.LanguageCode == "en" && x.FieldName == "Name");
        if (enTrans != null) { enTrans.Value = input.NameEn; await _translationRepository.UpdateAsync(enTrans); }
        else if (!string.IsNullOrWhiteSpace(input.NameEn)) await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.District, id, "en", "Name", input.NameEn));

        return ObjectMapper.Map<District, DistrictDto>(district);
    }

    [Authorize(GeoDirectoryPermissions.Districts.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var translations = await _translationRepository.GetTranslationsAsync(GeoEntityType.District, id);
        foreach (var translation in translations)
        {
            await _translationRepository.DeleteAsync(translation);
        }
        await _districtRepository.DeleteAsync(id);
    }

    public async Task<List<DistrictLookupDto>> GetLookupAsync(Guid governorateId)
    {
        var list = await _districtRepository.GetListAsync(governorateId: governorateId, isActive: true, sorting: nameof(District.SortOrder));
        var dtos = ObjectMapper.Map<List<District>, List<DistrictLookupDto>>(list);
        
        var ids = dtos.Select(x => x.Id).ToList();
        var translations = await _translationRepository.GetTranslationDictionaryAsync(GeoEntityType.District, ids, System.Globalization.CultureInfo.CurrentUICulture.Name);
        GeoTranslationHelper.ApplyTranslations(dtos, translations, x => x.Id, "Name", (x, name) => x.Name = name);
        
        return dtos;
    }
}
