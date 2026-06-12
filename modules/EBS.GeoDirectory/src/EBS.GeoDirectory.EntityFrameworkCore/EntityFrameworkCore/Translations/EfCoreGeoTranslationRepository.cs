using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using EBS.GeoDirectory.Translations;

namespace EBS.GeoDirectory.EntityFrameworkCore.Translations;

public class EfCoreGeoTranslationRepository : EfCoreRepository<IGeoDirectoryDbContext, GeoTranslation, Guid>, IGeoTranslationRepository
{
    public EfCoreGeoTranslationRepository(IDbContextProvider<IGeoDirectoryDbContext> dbContextProvider) 
        : base(dbContextProvider)
    {
    }

    public async Task<List<GeoTranslation>> GetTranslationsAsync(GeoEntityType entityType, Guid entityId, CancellationToken cancellationToken = default)
    {
        var dbSet = await GetDbSetAsync();
        return await dbSet
            .Where(x => x.EntityType == entityType && x.EntityId == entityId)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<GeoTranslation>> GetTranslationsByLanguageAsync(GeoEntityType entityType, IEnumerable<Guid> entityIds, string languageCode, CancellationToken cancellationToken = default)
    {
        var dbSet = await GetDbSetAsync();
        return await dbSet
            .Where(x => x.EntityType == entityType && x.LanguageCode == languageCode && entityIds.Contains(x.EntityId))
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<Dictionary<Guid, Dictionary<string, string>>> GetTranslationDictionaryAsync(GeoEntityType entityType, IEnumerable<Guid> entityIds, string languageCode, CancellationToken cancellationToken = default)
    {
        var list = await GetTranslationsByLanguageAsync(entityType, entityIds, languageCode, cancellationToken);
        
        return list.GroupBy(x => x.EntityId)
            .ToDictionary(
                g => g.Key, 
                g => g.ToDictionary(x => x.FieldName, x => x.Value)
            );
    }
}
