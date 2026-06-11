using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace EBS.GeoDirectory.Districts;

public interface IDistrictAppService : IApplicationService
{
    Task<DistrictDto> GetAsync(Guid id);
    Task<Volo.Abp.Application.Dtos.PagedResultDto<DistrictDto>> GetListAsync(GetDistrictsInput input);
    Task<DistrictDto> CreateAsync(DistrictCreateDto input);
    Task<DistrictDto> UpdateAsync(Guid id, DistrictUpdateDto input);
    Task DeleteAsync(Guid id);
    Task<List<DistrictLookupDto>> GetLookupAsync(Guid governorateId);
}
