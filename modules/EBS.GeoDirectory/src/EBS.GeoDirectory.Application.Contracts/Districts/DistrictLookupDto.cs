using System;
using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.Districts;

public class DistrictLookupDto : EntityDto<Guid>
{
    public string Name { get; set; }
}
