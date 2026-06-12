using System;
using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.Villages;

public class GetVillagesInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public Guid? SubDistrictId { get; set; }
    public bool? IsActive { get; set; }
}
