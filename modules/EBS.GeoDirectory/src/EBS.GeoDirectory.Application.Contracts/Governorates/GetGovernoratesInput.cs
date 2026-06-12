using System;
using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.Governorates;

public class GetGovernoratesInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public Guid? CountryId { get; set; }
    public bool? IsActive { get; set; }
}
