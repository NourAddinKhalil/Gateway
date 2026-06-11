using System;
using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.Governorates;

public class GovernorateDto : AuditedEntityDto<Guid>
{
    public Guid CountryId { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}
