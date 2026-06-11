using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace EBS.GeoDirectory.Countries;

public interface ICountryAppService : IApplicationService
{
    Task<CountryDto> GetAsync(Guid id);
    Task<Volo.Abp.Application.Dtos.PagedResultDto<CountryDto>> GetListAsync(GetCountriesInput input);
    Task<CountryDto> CreateAsync(CountryCreateDto input);
    Task<CountryDto> UpdateAsync(Guid id, CountryUpdateDto input);
    Task DeleteAsync(Guid id);
    Task<List<CountryLookupDto>> GetLookupAsync();
}
