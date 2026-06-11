namespace EBS.GeoDirectory.Countries;

public class CountryUpdateDto
{
    public string Code { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public string Nationality { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}
