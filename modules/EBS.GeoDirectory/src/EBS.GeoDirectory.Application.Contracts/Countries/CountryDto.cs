using System;
using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.Countries;

public class CountryDto : AuditedEntityDto<Guid>
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string Nationality { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}
