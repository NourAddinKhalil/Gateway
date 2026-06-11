using System;
using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.Villages;

public class VillageLookupDto : EntityDto<Guid>
{
    public string Name { get; set; }
}
