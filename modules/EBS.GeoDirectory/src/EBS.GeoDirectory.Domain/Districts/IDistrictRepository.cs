using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace EBS.GeoDirectory.Districts;

public interface IDistrictRepository : IRepository<District, Guid>
{
    Task<List<District>> GetListAsync(
        string filter = null,
        Guid? governorateId = null,
        bool? isActive = null,
        string sorting = null,
        int maxResultCount = int.MaxValue,
        int skipCount = 0,
        CancellationToken cancellationToken = default);

    Task<long> GetCountAsync(
        string filter = null,
        Guid? governorateId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default);
}
