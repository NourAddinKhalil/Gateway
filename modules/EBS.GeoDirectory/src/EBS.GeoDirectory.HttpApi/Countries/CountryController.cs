using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using EBS.GeoDirectory.Countries;

namespace EBS.GeoDirectory.HttpApi.Countries;

[RemoteService(Name = GeoDirectoryRemoteServiceConsts.RemoteServiceName)]
[Area("geoDirectory")]
[Route("api/geo-directory/countries")]
public class CountryController : GeoDirectoryController, ICountryAppService
{
    private readonly ICountryAppService _countryAppService;

    public CountryController(ICountryAppService countryAppService)
    {
        _countryAppService = countryAppService;
    }

    [HttpGet]
    [Route("{id}")]
    public virtual Task<CountryDto> GetAsync(Guid id)
    {
        return _countryAppService.GetAsync(id);
    }

    [HttpGet]
    public virtual Task<PagedResultDto<CountryDto>> GetListAsync(GetCountriesInput input)
    {
        return _countryAppService.GetListAsync(input);
    }

    [HttpPost]
    public virtual Task<CountryDto> CreateAsync(CountryCreateDto input)
    {
        return _countryAppService.CreateAsync(input);
    }

    [HttpPut]
    [Route("{id}")]
    public virtual Task<CountryDto> UpdateAsync(Guid id, CountryUpdateDto input)
    {
        return _countryAppService.UpdateAsync(id, input);
    }

    [HttpDelete]
    [Route("{id}")]
    public virtual Task DeleteAsync(Guid id)
    {
        return _countryAppService.DeleteAsync(id);
    }

    [HttpGet]
    [Route("lookup")]
    public virtual Task<List<CountryLookupDto>> GetLookupAsync()
    {
        return _countryAppService.GetLookupAsync();
    }
}
