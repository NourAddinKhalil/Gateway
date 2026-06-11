using System;
using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.Countries;

public class CountryLookupDto : EntityDto<Guid>
{
    public string Name { get; set; }
}
