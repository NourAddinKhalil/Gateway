using System;
using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.Districts;

public class GetDistrictsInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public Guid? GovernorateId { get; set; }
    public bool? IsActive { get; set; }
}
