using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using EBS.GeoDirectory.Districts;

namespace EBS.GeoDirectory.EntityFrameworkCore.Districts;

public class EfCoreDistrictRepository : EfCoreRepository<IGeoDirectoryDbContext, District, Guid>, IDistrictRepository
{
    public EfCoreDistrictRepository(IDbContextProvider<IGeoDirectoryDbContext> dbContextProvider) 
        : base(dbContextProvider)
    {
    }

    public async Task<List<District>> GetListAsync(string filter = null, Guid? governorateId = null, bool? isActive = null, string sorting = null, int maxResultCount = int.MaxValue, int skipCount = 0, CancellationToken cancellationToken = default)
    {
        var dbSet = await GetDbSetAsync();
        return await dbSet
            .WhereIf(!string.IsNullOrWhiteSpace(filter), x => x.Code.Contains(filter) || x.DefaultName.Contains(filter))
            .WhereIf(governorateId.HasValue, x => x.GovernorateId == governorateId.Value)
            .WhereIf(isActive.HasValue, x => x.IsActive == isActive.Value)
            .OrderBy(string.IsNullOrWhiteSpace(sorting) ? nameof(District.SortOrder) : sorting)
            .PageBy(skipCount, maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetCountAsync(string filter = null, Guid? governorateId = null, bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var dbSet = await GetDbSetAsync();
        return await dbSet
            .WhereIf(!string.IsNullOrWhiteSpace(filter), x => x.Code.Contains(filter) || x.DefaultName.Contains(filter))
            .WhereIf(governorateId.HasValue, x => x.GovernorateId == governorateId.Value)
            .WhereIf(isActive.HasValue, x => x.IsActive == isActive.Value)
            .LongCountAsync(GetCancellationToken(cancellationToken));
    }
}
