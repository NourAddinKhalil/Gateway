using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace EBS.GeoDirectory.Villages;

public interface IVillageRepository : IRepository<Village, Guid>
{
    Task<List<Village>> GetListAsync(
        string filter = null,
        Guid? subDistrictId = null,
        bool? isActive = null,
        string sorting = null,
        int maxResultCount = int.MaxValue,
        int skipCount = 0,
        CancellationToken cancellationToken = default);

    Task<long> GetCountAsync(
        string filter = null,
        Guid? subDistrictId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default);
}
