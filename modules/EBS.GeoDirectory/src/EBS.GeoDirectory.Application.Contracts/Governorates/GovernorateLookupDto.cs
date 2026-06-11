using System;
using Volo.Abp.Application.Dtos;

namespace EBS.GeoDirectory.Governorates;

public class GovernorateLookupDto : EntityDto<Guid>
{
    public string Name { get; set; }
}
