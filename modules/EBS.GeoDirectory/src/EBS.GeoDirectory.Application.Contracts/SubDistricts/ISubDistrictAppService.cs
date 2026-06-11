using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace EBS.GeoDirectory.SubDistricts;

public interface ISubDistrictAppService : IApplicationService
{
    Task<SubDistrictDto> GetAsync(Guid id);
    Task<Volo.Abp.Application.Dtos.PagedResultDto<SubDistrictDto>> GetListAsync(GetSubDistrictsInput input);
    Task<SubDistrictDto> CreateAsync(SubDistrictCreateDto input);
    Task<SubDistrictDto> UpdateAsync(Guid id, SubDistrictUpdateDto input);
    Task DeleteAsync(Guid id);
    Task<List<SubDistrictLookupDto>> GetLookupAsync(Guid districtId);
}
