using System;

namespace EBS.GeoDirectory.Districts;

public class DistrictUpdateDto
{
    public Guid GovernorateId { get; set; }
    public string Code { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}
