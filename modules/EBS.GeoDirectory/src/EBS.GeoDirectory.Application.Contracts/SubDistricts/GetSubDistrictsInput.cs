using System;
using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.SubDistricts;

public class GetSubDistrictsInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public Guid? DistrictId { get; set; }
    public bool? IsActive { get; set; }
}
