using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace EBS.GeoDirectory.Governorates;

public interface IGovernorateRepository : IRepository<Governorate, Guid>
{
    Task<List<Governorate>> GetListAsync(
        string filter = null,
        Guid? countryId = null,
        bool? isActive = null,
        string sorting = null,
        int maxResultCount = int.MaxValue,
        int skipCount = 0,
        CancellationToken cancellationToken = default);

    Task<long> GetCountAsync(
        string filter = null,
        Guid? countryId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default);
}
