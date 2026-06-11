using System;
using System.Collections.Generic;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using EBS.GeoDirectory.Governorates;

namespace EBS.GeoDirectory.Countries;

public class Country : AuditedAggregateRoot<Guid>
{
    public string Code { get; set; }
    public string DefaultName { get; set; }
    public string Nationality { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }

    public ICollection<Governorate> Governorates { get; set; }

    protected Country()
    {
        Governorates = new List<Governorate>();
    }

    public Country(Guid id, string code, string defaultName, string nationality = null, bool isActive = true, int sortOrder = 0)
        : base(id)
    {
        Check.NotNullOrWhiteSpace(code, nameof(code), CountryConsts.MaxCodeLength);
        Check.NotNullOrWhiteSpace(defaultName, nameof(defaultName), CountryConsts.MaxDefaultNameLength);
        
        Code = code;
        DefaultName = defaultName;
        Nationality = nationality;
        IsActive = isActive;
        SortOrder = sortOrder;
        
        Governorates = new List<Governorate>();
    }
}
