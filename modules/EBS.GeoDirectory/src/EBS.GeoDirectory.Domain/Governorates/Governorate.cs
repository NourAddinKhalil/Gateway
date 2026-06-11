using System;
using System.Collections.Generic;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using EBS.GeoDirectory.Countries;
using EBS.GeoDirectory.Districts;

namespace EBS.GeoDirectory.Governorates;

public class Governorate : AuditedAggregateRoot<Guid>
{
    public Guid CountryId { get; set; }
    public Country Country { get; set; }
    
    public string Code { get; set; }
    public string DefaultName { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }

    public ICollection<District> Districts { get; set; }

    protected Governorate()
    {
        Districts = new List<District>();
    }

    public Governorate(Guid id, Guid countryId, string code, string defaultName, bool isActive = true, int sortOrder = 0)
        : base(id)
    {
        Check.NotNullOrWhiteSpace(defaultName, nameof(defaultName), GovernorateConsts.MaxDefaultNameLength);
        
        CountryId = countryId;
        Code = code;
        DefaultName = defaultName;
        IsActive = isActive;
        SortOrder = sortOrder;
        
        Districts = new List<District>();
    }
}
