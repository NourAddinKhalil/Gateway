using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using EBS.GeoDirectory.Governorates;

namespace EBS.GeoDirectory.EntityFrameworkCore.Governorates;

public class EfCoreGovernorateRepository : EfCoreRepository<IGeoDirectoryDbContext, Governorate, Guid>, IGovernorateRepository
{
    public EfCoreGovernorateRepository(IDbContextProvider<IGeoDirectoryDbContext> dbContextProvider) 
        : base(dbContextProvider)
    {
    }

    public async Task<List<Governorate>> GetListAsync(string filter = null, Guid? countryId = null, bool? isActive = null, string sorting = null, int maxResultCount = int.MaxValue, int skipCount = 0, CancellationToken cancellationToken = default)
    {
        var dbSet = await GetDbSetAsync();
        return await dbSet
            .WhereIf(!string.IsNullOrWhiteSpace(filter), x => x.Code.Contains(filter) || x.DefaultName.Contains(filter))
            .WhereIf(countryId.HasValue, x => x.CountryId == countryId.Value)
            .WhereIf(isActive.HasValue, x => x.IsActive == isActive.Value)
            .OrderBy(string.IsNullOrWhiteSpace(sorting) ? nameof(Governorate.SortOrder) : sorting)
            .PageBy(skipCount, maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetCountAsync(string filter = null, Guid? countryId = null, bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var dbSet = await GetDbSetAsync();
        return await dbSet
            .WhereIf(!string.IsNullOrWhiteSpace(filter), x => x.Code.Contains(filter) || x.DefaultName.Contains(filter))
            .WhereIf(countryId.HasValue, x => x.CountryId == countryId.Value)
            .WhereIf(isActive.HasValue, x => x.IsActive == isActive.Value)
            .LongCountAsync(GetCancellationToken(cancellationToken));
    }
}
