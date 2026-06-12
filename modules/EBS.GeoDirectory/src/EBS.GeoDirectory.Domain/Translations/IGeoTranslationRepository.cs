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

    /// <summary>
    /// Returns a dictionary mapped as: EntityId -> (FieldName -> TranslatedValue)
    /// </summary>
    Task<Dictionary<Guid, Dictionary<string, string>>> GetTranslationDictionaryAsync(
        GeoEntityType entityType, 
        IEnumerable<Guid> entityIds, 
        string languageCode, 
        CancellationToken cancellationToken = default);
}
