using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.Countries;

public class GetCountriesInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public bool? IsActive { get; set; }
}
