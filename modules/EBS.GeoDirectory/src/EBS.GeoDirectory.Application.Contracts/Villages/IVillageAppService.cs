using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace EBS.GeoDirectory.Villages;

public interface IVillageAppService : IApplicationService
{
    Task<VillageDto> GetAsync(Guid id);
    Task<Volo.Abp.Application.Dtos.PagedResultDto<VillageDto>> GetListAsync(GetVillagesInput input);
    Task<VillageDto> CreateAsync(VillageCreateDto input);
    Task<VillageDto> UpdateAsync(Guid id, VillageUpdateDto input);
    Task DeleteAsync(Guid id);
    Task<List<VillageLookupDto>> GetLookupAsync(Guid subDistrictId);
}
