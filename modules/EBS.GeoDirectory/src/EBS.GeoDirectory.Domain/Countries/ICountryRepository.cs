using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace EBS.GeoDirectory.Countries;

public interface ICountryRepository : IRepository<Country, Guid>
{
    Task<Country> FindByCodeAsync(string code, CancellationToken cancellationToken = default);
    
    Task<List<Country>> GetListAsync(
        string filter = null, 
        bool? isActive = null, 
        string sorting = null, 
        int maxResultCount = int.MaxValue, 
        int skipCount = 0, 
        CancellationToken cancellationToken = default);
        
    Task<long> GetCountAsync(
        string filter = null, 
        bool? isActive = null, 
        CancellationToken cancellationToken = default);
}
