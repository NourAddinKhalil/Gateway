using System;
using System.Collections.Generic;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using EBS.GeoDirectory.Governorates;
using EBS.GeoDirectory.SubDistricts;

namespace EBS.GeoDirectory.Districts;

public class District : AuditedAggregateRoot<Guid>
{
    public Guid GovernorateId { get; set; }
    public Governorate Governorate { get; set; }
    
    public string Code { get; set; }
    public string DefaultName { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }

    public ICollection<SubDistrict> SubDistricts { get; set; }

    protected District()
    {
        SubDistricts = new List<SubDistrict>();
    }

    public District(Guid id, Guid governorateId, string code, string defaultName, bool isActive = true, int sortOrder = 0)
        : base(id)
    {
        Check.NotNullOrWhiteSpace(defaultName, nameof(defaultName), DistrictConsts.MaxDefaultNameLength);
        
        GovernorateId = governorateId;
        Code = code;
        DefaultName = defaultName;
        IsActive = isActive;
        SortOrder = sortOrder;
        
        SubDistricts = new List<SubDistrict>();
    }
}
