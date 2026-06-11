using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using EBS.GeoDirectory.SubDistricts;

namespace EBS.GeoDirectory.Villages;

public class Village : AuditedAggregateRoot<Guid>
{
    public Guid SubDistrictId { get; set; }
    public SubDistrict SubDistrict { get; set; }
    
    public string Code { get; set; }
    public string DefaultName { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }

    protected Village()
    {
    }

    public Village(Guid id, Guid subDistrictId, string code, string defaultName, bool isActive = true, int sortOrder = 0)
        : base(id)
    {
        Check.NotNullOrWhiteSpace(defaultName, nameof(defaultName), VillageConsts.MaxDefaultNameLength);
        
        SubDistrictId = subDistrictId;
        Code = code;
        DefaultName = defaultName;
        IsActive = isActive;
        SortOrder = sortOrder;
    }
}
