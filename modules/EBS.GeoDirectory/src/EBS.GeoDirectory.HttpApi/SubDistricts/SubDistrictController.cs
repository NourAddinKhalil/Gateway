using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using EBS.GeoDirectory.SubDistricts;

namespace EBS.GeoDirectory.HttpApi.SubDistricts;

[RemoteService(Name = GeoDirectoryRemoteServiceConsts.RemoteServiceName)]
[Area("geoDirectory")]
[Route("api/geo-directory/sub-districts")]
public class SubDistrictController : GeoDirectoryController, ISubDistrictAppService
{
    private readonly ISubDistrictAppService _subDistrictAppService;

    public SubDistrictController(ISubDistrictAppService subDistrictAppService)
    {
        _subDistrictAppService = subDistrictAppService;
    }

    [HttpGet]
    [Route("{id}")]
    public virtual Task<SubDistrictDto> GetAsync(Guid id)
    {
        return _subDistrictAppService.GetAsync(id);
    }

    [HttpGet]
    public virtual Task<PagedResultDto<SubDistrictDto>> GetListAsync(GetSubDistrictsInput input)
    {
        return _subDistrictAppService.GetListAsync(input);
    }

    [HttpPost]
    public virtual Task<SubDistrictDto> CreateAsync(SubDistrictCreateDto input)
    {
        return _subDistrictAppService.CreateAsync(input);
    }

    [HttpPut]
    [Route("{id}")]
    public virtual Task<SubDistrictDto> UpdateAsync(Guid id, SubDistrictUpdateDto input)
    {
        return _subDistrictAppService.UpdateAsync(id, input);
    }

    [HttpDelete]
    [Route("{id}")]
    public virtual Task DeleteAsync(Guid id)
    {
        return _subDistrictAppService.DeleteAsync(id);
    }

    [HttpGet]
    [Route("lookup")]
    public virtual Task<List<SubDistrictLookupDto>> GetLookupAsync(Guid districtId)
    {
        return _subDistrictAppService.GetLookupAsync(districtId);
    }
}
