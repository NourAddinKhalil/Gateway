using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using EBS.GeoDirectory.Permissions;
using EBS.GeoDirectory.Translations;

namespace EBS.GeoDirectory.SubDistricts;

[Authorize(GeoDirectoryPermissions.SubDistricts.Default)]
public class SubDistrictAppService : ApplicationService, ISubDistrictAppService
{
    private readonly ISubDistrictRepository _subDistrictRepository;
    private readonly IGeoTranslationRepository _translationRepository;

    public SubDistrictAppService(ISubDistrictRepository subDistrictRepository, IGeoTranslationRepository translationRepository)
    {
        _subDistrictRepository = subDistrictRepository;
        _translationRepository = translationRepository;
    }

    public async Task<SubDistrictDto> GetAsync(Guid id)
    {
        var subDistrict = await _subDistrictRepository.GetAsync(id);
        var dto = ObjectMapper.Map<SubDistrict, SubDistrictDto>(subDistrict);

        var translations = await _translationRepository.GetTranslationsAsync(GeoEntityType.SubDistrict, id);
        GeoTranslationHelper.ApplyTranslation(dto, translations, System.Globalization.CultureInfo.CurrentUICulture.Name, "Name", (d, name) => d.Name = name);

        return dto;
    }

    public async Task<PagedResultDto<SubDistrictDto>> GetListAsync(GetSubDistrictsInput input)
    {
        var totalCount = await _subDistrictRepository.GetCountAsync(input.Filter, input.DistrictId, input.IsActive);
        var list = await _subDistrictRepository.GetListAsync(
            input.Filter, 
            input.DistrictId,
            input.IsActive, 
            input.Sorting, 
            input.MaxResultCount, 
            input.SkipCount);

        var dtos = ObjectMapper.Map<List<SubDistrict>, List<SubDistrictDto>>(list);

        var ids = dtos.Select(x => x.Id).ToList();
        var translations = await _translationRepository.GetTranslationDictionaryAsync(GeoEntityType.SubDistrict, ids, System.Globalization.CultureInfo.CurrentUICulture.Name);
        GeoTranslationHelper.ApplyTranslations(dtos, translations, x => x.Id, "Name", (x, name) => x.Name = name);

        return new PagedResultDto<SubDistrictDto>(totalCount, dtos);
    }

    [Authorize(GeoDirectoryPermissions.SubDistricts.Create)]
    public async Task<SubDistrictDto> CreateAsync(SubDistrictCreateDto input)
    {
        var subDistrict = new SubDistrict(
            GuidGenerator.Create(),
            input.DistrictId,
            input.Code,
            input.NameAr, // DefaultName
            input.IsActive,
            input.SortOrder
        );

        await _subDistrictRepository.InsertAsync(subDistrict);

        if (!string.IsNullOrWhiteSpace(input.NameAr))
            await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.SubDistrict, subDistrict.Id, "ar", "Name", input.NameAr));

        if (!string.IsNullOrWhiteSpace(input.NameEn))
            await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.SubDistrict, subDistrict.Id, "en", "Name", input.NameEn));

        return ObjectMapper.Map<SubDistrict, SubDistrictDto>(subDistrict);
    }

    [Authorize(GeoDirectoryPermissions.SubDistricts.Edit)]
    public async Task<SubDistrictDto> UpdateAsync(Guid id, SubDistrictUpdateDto input)
    {
        var subDistrict = await _subDistrictRepository.GetAsync(id);
        
        subDistrict.DistrictId = input.DistrictId;
        subDistrict.Code = input.Code;
        subDistrict.DefaultName = input.NameAr;
        subDistrict.IsActive = input.IsActive;
        subDistrict.SortOrder = input.SortOrder;

        await _subDistrictRepository.UpdateAsync(subDistrict);

        var existingTranslations = await _translationRepository.GetTranslationsAsync(GeoEntityType.SubDistrict, id);
        
        var arTrans = existingTranslations.FirstOrDefault(x => x.LanguageCode == "ar" && x.FieldName == "Name");
        if (arTrans != null) { arTrans.Value = input.NameAr; await _translationRepository.UpdateAsync(arTrans); }
        else if (!string.IsNullOrWhiteSpace(input.NameAr)) await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.SubDistrict, id, "ar", "Name", input.NameAr));

        var enTrans = existingTranslations.FirstOrDefault(x => x.LanguageCode == "en" && x.FieldName == "Name");
        if (enTrans != null) { enTrans.Value = input.NameEn; await _translationRepository.UpdateAsync(enTrans); }
        else if (!string.IsNullOrWhiteSpace(input.NameEn)) await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.SubDistrict, id, "en", "Name", input.NameEn));

        return ObjectMapper.Map<SubDistrict, SubDistrictDto>(subDistrict);
    }

    [Authorize(GeoDirectoryPermissions.SubDistricts.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var translations = await _translationRepository.GetTranslationsAsync(GeoEntityType.SubDistrict, id);
        foreach (var translation in translations)
        {
            await _translationRepository.DeleteAsync(translation);
        }
        await _subDistrictRepository.DeleteAsync(id);
    }

    public async Task<List<SubDistrictLookupDto>> GetLookupAsync(Guid districtId)
    {
        var list = await _subDistrictRepository.GetListAsync(districtId: districtId, isActive: true, sorting: nameof(SubDistrict.SortOrder));
        var dtos = ObjectMapper.Map<List<SubDistrict>, List<SubDistrictLookupDto>>(list);
        
        var ids = dtos.Select(x => x.Id).ToList();
        var translations = await _translationRepository.GetTranslationDictionaryAsync(GeoEntityType.SubDistrict, ids, System.Globalization.CultureInfo.CurrentUICulture.Name);
        GeoTranslationHelper.ApplyTranslations(dtos, translations, x => x.Id, "Name", (x, name) => x.Name = name);
        
        return dtos;
    }
}
