using System;
using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.Districts;

public class DistrictDto : AuditedEntityDto<Guid>
{
    public Guid GovernorateId { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}
