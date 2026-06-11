using AutoMapper;

namespace EBS.GeoDirectory;

public class GeoDirectoryApplicationAutoMapperProfile : Profile
{
    public GeoDirectoryApplicationAutoMapperProfile()
    {
        CreateMap<EBS.GeoDirectory.Translations.GeoTranslation, EBS.GeoDirectory.Translations.GeoTranslationDto>();
        
        CreateMap<EBS.GeoDirectory.Countries.Country, EBS.GeoDirectory.Countries.CountryDto>()
            .ForMember(d => d.Name, opt => opt.MapFrom(s => s.DefaultName));
            
        CreateMap<EBS.GeoDirectory.Governorates.Governorate, EBS.GeoDirectory.Governorates.GovernorateDto>()
            .ForMember(d => d.Name, opt => opt.MapFrom(s => s.DefaultName));
            
        CreateMap<EBS.GeoDirectory.Districts.District, EBS.GeoDirectory.Districts.DistrictDto>()
            .ForMember(d => d.Name, opt => opt.MapFrom(s => s.DefaultName));
            
        CreateMap<EBS.GeoDirectory.SubDistricts.SubDistrict, EBS.GeoDirectory.SubDistricts.SubDistrictDto>()
            .ForMember(d => d.Name, opt => opt.MapFrom(s => s.DefaultName));
            
        CreateMap<EBS.GeoDirectory.Villages.Village, EBS.GeoDirectory.Villages.VillageDto>()
            .ForMember(d => d.Name, opt => opt.MapFrom(s => s.DefaultName));
    }
}
