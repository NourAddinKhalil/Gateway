using System;
using Volo.Abp.Domain.Entities;

namespace EBS.GeoDirectory.Translations;

public class GeoTranslation : Entity<Guid>
{
    public GeoEntityType EntityType { get; set; }
    public Guid EntityId { get; set; }
    public string LanguageCode { get; set; }
    public string FieldName { get; set; }
    public string Value { get; set; }

    protected GeoTranslation()
    {
    }

    public GeoTranslation(Guid id, GeoEntityType entityType, Guid entityId, string languageCode, string fieldName, string value)
        : base(id)
    {
        EntityType = entityType;
        EntityId = entityId;
        LanguageCode = languageCode;
        FieldName = fieldName;
        Value = value;
    }
}
