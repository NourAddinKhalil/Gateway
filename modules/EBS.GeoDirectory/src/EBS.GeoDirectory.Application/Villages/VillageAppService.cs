using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using EBS.GeoDirectory.Permissions;
using EBS.GeoDirectory.Translations;

namespace EBS.GeoDirectory.Villages;

[Authorize(GeoDirectoryPermissions.Villages.Default)]
public class VillageAppService : ApplicationService, IVillageAppService
{
    private readonly IVillageRepository _villageRepository;
    private readonly IGeoTranslationRepository _translationRepository;

    public VillageAppService(IVillageRepository villageRepository, IGeoTranslationRepository translationRepository)
    {
        _villageRepository = villageRepository;
        _translationRepository = translationRepository;
    }

    public async Task<VillageDto> GetAsync(Guid id)
    {
        var village = await _villageRepository.GetAsync(id);
        var dto = ObjectMapper.Map<Village, VillageDto>(village);

        var translations = await _translationRepository.GetTranslationsAsync(GeoEntityType.Village, id);
        GeoTranslationHelper.ApplyTranslation(dto, translations, System.Globalization.CultureInfo.CurrentUICulture.Name, "Name", (d, name) => d.Name = name);

        return dto;
    }

    public async Task<PagedResultDto<VillageDto>> GetListAsync(GetVillagesInput input)
    {
        var totalCount = await _villageRepository.GetCountAsync(input.Filter, input.SubDistrictId, input.IsActive);
        var list = await _villageRepository.GetListAsync(
            input.Filter, 
            input.SubDistrictId,
            input.IsActive, 
            input.Sorting, 
            input.MaxResultCount, 
            input.SkipCount);

        var dtos = ObjectMapper.Map<List<Village>, List<VillageDto>>(list);

        var ids = dtos.Select(x => x.Id).ToList();
        var translations = await _translationRepository.GetTranslationDictionaryAsync(GeoEntityType.Village, ids, System.Globalization.CultureInfo.CurrentUICulture.Name);
        GeoTranslationHelper.ApplyTranslations(dtos, translations, x => x.Id, "Name", (x, name) => x.Name = name);

        return new PagedResultDto<VillageDto>(totalCount, dtos);
    }

    [Authorize(GeoDirectoryPermissions.Villages.Create)]
    public async Task<VillageDto> CreateAsync(VillageCreateDto input)
    {
        var village = new Village(
            GuidGenerator.Create(),
            input.SubDistrictId,
            input.Code,
            input.NameAr, // DefaultName
            input.IsActive,
            input.SortOrder
        );

        await _villageRepository.InsertAsync(village);

        if (!string.IsNullOrWhiteSpace(input.NameAr))
            await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.Village, village.Id, "ar", "Name", input.NameAr));

        if (!string.IsNullOrWhiteSpace(input.NameEn))
            await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.Village, village.Id, "en", "Name", input.NameEn));

        return ObjectMapper.Map<Village, VillageDto>(village);
    }

    [Authorize(GeoDirectoryPermissions.Villages.Edit)]
    public async Task<VillageDto> UpdateAsync(Guid id, VillageUpdateDto input)
    {
        var village = await _villageRepository.GetAsync(id);
        
        village.SubDistrictId = input.SubDistrictId;
        village.Code = input.Code;
        village.DefaultName = input.NameAr;
        village.IsActive = input.IsActive;
        village.SortOrder = input.SortOrder;

        await _villageRepository.UpdateAsync(village);

        var existingTranslations = await _translationRepository.GetTranslationsAsync(GeoEntityType.Village, id);
        
        var arTrans = existingTranslations.FirstOrDefault(x => x.LanguageCode == "ar" && x.FieldName == "Name");
        if (arTrans != null) { arTrans.Value = input.NameAr; await _translationRepository.UpdateAsync(arTrans); }
        else if (!string.IsNullOrWhiteSpace(input.NameAr)) await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.Village, id, "ar", "Name", input.NameAr));

        var enTrans = existingTranslations.FirstOrDefault(x => x.LanguageCode == "en" && x.FieldName == "Name");
        if (enTrans != null) { enTrans.Value = input.NameEn; await _translationRepository.UpdateAsync(enTrans); }
        else if (!string.IsNullOrWhiteSpace(input.NameEn)) await _translationRepository.InsertAsync(new GeoTranslation(GuidGenerator.Create(), GeoEntityType.Village, id, "en", "Name", input.NameEn));

        return ObjectMapper.Map<Village, VillageDto>(village);
    }

    [Authorize(GeoDirectoryPermissions.Villages.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var translations = await _translationRepository.GetTranslationsAsync(GeoEntityType.Village, id);
        foreach (var translation in translations)
        {
            await _translationRepository.DeleteAsync(translation);
        }
        await _villageRepository.DeleteAsync(id);
    }

    public async Task<List<VillageLookupDto>> GetLookupAsync(Guid subDistrictId)
    {
        var list = await _villageRepository.GetListAsync(subDistrictId: subDistrictId, isActive: true, sorting: nameof(Village.SortOrder));
        var dtos = ObjectMapper.Map<List<Village>, List<VillageLookupDto>>(list);
        
        var ids = dtos.Select(x => x.Id).ToList();
        var translations = await _translationRepository.GetTranslationDictionaryAsync(GeoEntityType.Village, ids, System.Globalization.CultureInfo.CurrentUICulture.Name);
        GeoTranslationHelper.ApplyTranslations(dtos, translations, x => x.Id, "Name", (x, name) => x.Name = name);
        
        return dtos;
    }
}
