using System;

namespace EBS.GeoDirectory.Governorates;

public class GovernorateCreateDto
{
    public Guid CountryId { get; set; }
    public string Code { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}
