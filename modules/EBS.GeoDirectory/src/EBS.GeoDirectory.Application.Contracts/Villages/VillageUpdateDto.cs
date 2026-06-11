using System;

namespace EBS.GeoDirectory.Villages;

public class VillageUpdateDto
{
    public Guid SubDistrictId { get; set; }
    public string Code { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}
