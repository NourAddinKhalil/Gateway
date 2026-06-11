using System;

namespace EBS.GeoDirectory.SubDistricts;

public class SubDistrictCreateDto
{
    public Guid DistrictId { get; set; }
    public string Code { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}
