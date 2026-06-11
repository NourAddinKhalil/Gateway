using System;
using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.SubDistricts;

public class SubDistrictDto : AuditedEntityDto<Guid>
{
    public Guid DistrictId { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}
