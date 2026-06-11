using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using EBS.GeoDirectory.Districts;

namespace EBS.GeoDirectory.HttpApi.Districts;

[RemoteService(Name = GeoDirectoryRemoteServiceConsts.RemoteServiceName)]
[Area("geoDirectory")]
[Route("api/geo-directory/districts")]
public class DistrictController : GeoDirectoryController, IDistrictAppService
{
    private readonly IDistrictAppService _districtAppService;

    public DistrictController(IDistrictAppService districtAppService)
    {
        _districtAppService = districtAppService;
    }

    [HttpGet]
    [Route("{id}")]
    public virtual Task<DistrictDto> GetAsync(Guid id)
    {
        return _districtAppService.GetAsync(id);
    }

    [HttpGet]
    public virtual Task<PagedResultDto<DistrictDto>> GetListAsync(GetDistrictsInput input)
    {
        return _districtAppService.GetListAsync(input);
    }

    [HttpPost]
    public virtual Task<DistrictDto> CreateAsync(DistrictCreateDto input)
    {
        return _districtAppService.CreateAsync(input);
    }

    [HttpPut]
    [Route("{id}")]
    public virtual Task<DistrictDto> UpdateAsync(Guid id, DistrictUpdateDto input)
    {
        return _districtAppService.UpdateAsync(id, input);
    }

    [HttpDelete]
    [Route("{id}")]
    public virtual Task DeleteAsync(Guid id)
    {
        return _districtAppService.DeleteAsync(id);
    }

    [HttpGet]
    [Route("lookup")]
    public virtual Task<List<DistrictLookupDto>> GetLookupAsync(Guid governorateId)
    {
        return _districtAppService.GetLookupAsync(governorateId);
    }
}
