using System;
using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.SubDistricts;

public class SubDistrictLookupDto : EntityDto<Guid>
{
    public string Name { get; set; }
}
