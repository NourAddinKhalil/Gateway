using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace EBS.GeoDirectory.SubDistricts;

public interface ISubDistrictRepository : IRepository<SubDistrict, Guid>
{
    Task<List<SubDistrict>> GetListAsync(
        string filter = null,
        Guid? districtId = null,
        bool? isActive = null,
        string sorting = null,
        int maxResultCount = int.MaxValue,
        int skipCount = 0,
        CancellationToken cancellationToken = default);

    Task<long> GetCountAsync(
        string filter = null,
        Guid? districtId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default);
}
