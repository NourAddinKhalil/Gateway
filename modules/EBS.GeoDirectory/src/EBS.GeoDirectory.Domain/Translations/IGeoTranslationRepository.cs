using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace EBS.GeoDirectory.Translations;

public interface IGeoTranslationRepository : IRepository<GeoTranslation, Guid>
{
    Task<List<GeoTranslation>> GetTranslationsAsync(
        GeoEntityType entityType, 
        Guid entityId, 
        CancellationToken cancellationToken = default);

    Task<List<GeoTranslation>> GetTranslationsByLanguageAsync(
        GeoEntityType entityType, 
        IEnumerable<Guid> entityIds, 
        string languageCode, 
        CancellationToken cancellationToken = default);

    Task<Dictionary<Guid, string>> GetNameDictionaryAsync(
        GeoEntityType entityType, 
        IEnumerable<Guid> entityIds, 
        string languageCode, 
        CancellationToken cancellationToken = default);
}
