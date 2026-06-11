using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace EBS.GeoDirectory.Governorates;

public interface IGovernorateAppService : IApplicationService
{
    Task<GovernorateDto> GetAsync(Guid id);
    Task<Volo.Abp.Application.Dtos.PagedResultDto<GovernorateDto>> GetListAsync(GetGovernoratesInput input);
    Task<GovernorateDto> CreateAsync(GovernorateCreateDto input);
    Task<GovernorateDto> UpdateAsync(Guid id, GovernorateUpdateDto input);
    Task DeleteAsync(Guid id);
    Task<List<GovernorateLookupDto>> GetLookupAsync(Guid countryId);
}
