using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EBS.GeoDirectory.Data;

public class YemenDataModel
{
    [JsonPropertyName("english_name")]
    public string EnglishName { get; set; }
    
    [JsonPropertyName("arabic_name")]
    public string ArabicName { get; set; }
    
    [JsonPropertyName("iso3")]
    public string Iso3 { get; set; }
    
    [JsonPropertyName("iso2")]
    public string Iso2 { get; set; }
    
    [JsonPropertyName("governorates")]
    public List<GovernorateDataModel> Governorates { get; set; }
}

public class GovernorateDataModel
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    [JsonPropertyName("name_en")]
    public string NameEn { get; set; }
    
    [JsonPropertyName("name_ar")]
    public string NameAr { get; set; }
    
    [JsonPropertyName("districts")]
    public List<DistrictDataModel> Districts { get; set; }
}

public class DistrictDataModel
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    [JsonPropertyName("name_en")]
    public string NameEn { get; set; }
    
    [JsonPropertyName("name_ar")]
    public string NameAr { get; set; }
    
    [JsonPropertyName("uzlahs")]
    public List<UzlahDataModel> Uzlahs { get; set; }
}

public class UzlahDataModel
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    [JsonPropertyName("name_en")]
    public string NameEn { get; set; }
    
    [JsonPropertyName("name_ar")]
    public string NameAr { get; set; }
    
    [JsonPropertyName("villages")]
    public List<VillageDataModel> Villages { get; set; }
}

public class VillageDataModel
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    [JsonPropertyName("name_en")]
    public string NameEn { get; set; }
    
    [JsonPropertyName("name_ar")]
    public string NameAr { get; set; }
}
