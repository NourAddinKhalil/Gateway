using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using EBS.GeoDirectory.Countries;

namespace EBS.GeoDirectory.EntityFrameworkCore.Countries;

public class EfCoreCountryRepository : EfCoreRepository<IGeoDirectoryDbContext, Country, Guid>, ICountryRepository
{
    public EfCoreCountryRepository(IDbContextProvider<IGeoDirectoryDbContext> dbContextProvider) 
        : base(dbContextProvider)
    {
    }

    public async Task<Country> FindByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var dbSet = await GetDbSetAsync();
        return await dbSet.FirstOrDefaultAsync(x => x.Code == code, GetCancellationToken(cancellationToken));
    }

    public async Task<List<Country>> GetListAsync(
        string filter = null, 
        bool? isActive = null, 
        string sorting = null, 
        int maxResultCount = int.MaxValue, 
        int skipCount = 0, 
        CancellationToken cancellationToken = default)
    {
        var dbSet = await GetDbSetAsync();
        return await dbSet
            .WhereIf(!string.IsNullOrWhiteSpace(filter), x => x.Code.Contains(filter) || x.DefaultName.Contains(filter) || x.Nationality.Contains(filter))
            .WhereIf(isActive.HasValue, x => x.IsActive == isActive.Value)
            .OrderBy(string.IsNullOrWhiteSpace(sorting) ? nameof(Country.SortOrder) : sorting)
            .PageBy(skipCount, maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetCountAsync(string filter = null, bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var dbSet = await GetDbSetAsync();
        return await dbSet
            .WhereIf(!string.IsNullOrWhiteSpace(filter), x => x.Code.Contains(filter) || x.DefaultName.Contains(filter) || x.Nationality.Contains(filter))
            .WhereIf(isActive.HasValue, x => x.IsActive == isActive.Value)
            .LongCountAsync(GetCancellationToken(cancellationToken));
    }
}
