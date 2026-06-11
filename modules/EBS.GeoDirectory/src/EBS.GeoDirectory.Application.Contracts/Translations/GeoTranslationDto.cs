using System;
using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.Translations;

public class GeoTranslationDto : EntityDto<Guid>
{
    public GeoEntityType EntityType { get; set; }
    public Guid EntityId { get; set; }
    public string LanguageCode { get; set; }
    public string Name { get; set; }
}
