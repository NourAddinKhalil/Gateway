using System;
using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.Villages;

public class VillageDto : AuditedEntityDto<Guid>
{
    public Guid SubDistrictId { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}
