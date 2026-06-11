using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using EBS.GeoDirectory.Governorates;

namespace EBS.GeoDirectory.HttpApi.Governorates;

[RemoteService(Name = GeoDirectoryRemoteServiceConsts.RemoteServiceName)]
[Area("geoDirectory")]
[Route("api/geo-directory/governorates")]
public class GovernorateController : GeoDirectoryController, IGovernorateAppService
{
    private readonly IGovernorateAppService _governorateAppService;

    public GovernorateController(IGovernorateAppService governorateAppService)
    {
        _governorateAppService = governorateAppService;
    }

    [HttpGet]
    [Route("{id}")]
    public virtual Task<GovernorateDto> GetAsync(Guid id)
    {
        return _governorateAppService.GetAsync(id);
    }

    [HttpGet]
    public virtual Task<PagedResultDto<GovernorateDto>> GetListAsync(GetGovernoratesInput input)
    {
        return _governorateAppService.GetListAsync(input);
    }

    [HttpPost]
    public virtual Task<GovernorateDto> CreateAsync(GovernorateCreateDto input)
    {
        return _governorateAppService.CreateAsync(input);
    }

    [HttpPut]
    [Route("{id}")]
    public virtual Task<GovernorateDto> UpdateAsync(Guid id, GovernorateUpdateDto input)
    {
        return _governorateAppService.UpdateAsync(id, input);
    }

    [HttpDelete]
    [Route("{id}")]
    public virtual Task DeleteAsync(Guid id)
    {
        return _governorateAppService.DeleteAsync(id);
    }

    [HttpGet]
    [Route("lookup")]
    public virtual Task<List<GovernorateLookupDto>> GetLookupAsync(Guid countryId)
    {
        return _governorateAppService.GetLookupAsync(countryId);
    }
}
