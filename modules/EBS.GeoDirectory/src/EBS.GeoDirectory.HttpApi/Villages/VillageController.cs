using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using EBS.GeoDirectory.Villages;

namespace EBS.GeoDirectory.HttpApi.Villages;

[RemoteService(Name = GeoDirectoryRemoteServiceConsts.RemoteServiceName)]
[Area("geoDirectory")]
[Route("api/geo-directory/villages")]
public class VillageController : GeoDirectoryController, IVillageAppService
{
    private readonly IVillageAppService _villageAppService;

    public VillageController(IVillageAppService villageAppService)
    {
        _villageAppService = villageAppService;
    }

    [HttpGet]
    [Route("{id}")]
    public virtual Task<VillageDto> GetAsync(Guid id)
    {
        return _villageAppService.GetAsync(id);
    }

    [HttpGet]
    public virtual Task<PagedResultDto<VillageDto>> GetListAsync(GetVillagesInput input)
    {
        return _villageAppService.GetListAsync(input);
    }

    [HttpPost]
    public virtual Task<VillageDto> CreateAsync(VillageCreateDto input)
    {
        return _villageAppService.CreateAsync(input);
    }

    [HttpPut]
    [Route("{id}")]
    public virtual Task<VillageDto> UpdateAsync(Guid id, VillageUpdateDto input)
    {
        return _villageAppService.UpdateAsync(id, input);
    }

    [HttpDelete]
    [Route("{id}")]
    public virtual Task DeleteAsync(Guid id)
    {
        return _villageAppService.DeleteAsync(id);
    }

    [HttpGet]
    [Route("lookup")]
    public virtual Task<List<VillageLookupDto>> GetLookupAsync(Guid subDistrictId)
    {
        return _villageAppService.GetLookupAsync(subDistrictId);
    }
}
