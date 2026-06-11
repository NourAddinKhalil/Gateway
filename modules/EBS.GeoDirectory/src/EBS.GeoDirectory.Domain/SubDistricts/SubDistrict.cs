using System;
using System.Collections.Generic;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using EBS.GeoDirectory.Districts;
using EBS.GeoDirectory.Villages;

namespace EBS.GeoDirectory.SubDistricts;

public class SubDistrict : AuditedAggregateRoot<Guid>
{
    public Guid DistrictId { get; set; }
    public District District { get; set; }
    
    public string Code { get; set; }
    public string DefaultName { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }

    public ICollection<Village> Villages { get; set; }

    protected SubDistrict()
    {
        Villages = new List<Village>();
    }

    public SubDistrict(Guid id, Guid districtId, string code, string defaultName, bool isActive = true, int sortOrder = 0)
        : base(id)
    {
        Check.NotNullOrWhiteSpace(defaultName, nameof(defaultName), SubDistrictConsts.MaxDefaultNameLength);
        
        DistrictId = districtId;
        Code = code;
        DefaultName = defaultName;
        IsActive = isActive;
        SortOrder = sortOrder;
        
        Villages = new List<Village>();
    }
}
