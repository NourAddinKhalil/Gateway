using EBS.GeoDirectory.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace EBS.GeoDirectory.Permissions;

public class GeoDirectoryPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(GeoDirectoryPermissions.GroupName, L("Permission:GeoDirectory"));

        var countries = myGroup.AddPermission(GeoDirectoryPermissions.Countries.Default, L("Permission:Countries"));
        countries.AddChild(GeoDirectoryPermissions.Countries.Create, L("Permission:Create"));
        countries.AddChild(GeoDirectoryPermissions.Countries.Edit, L("Permission:Edit"));
        countries.AddChild(GeoDirectoryPermissions.Countries.Delete, L("Permission:Delete"));

        var governorates = myGroup.AddPermission(GeoDirectoryPermissions.Governorates.Default, L("Permission:Governorates"));
        governorates.AddChild(GeoDirectoryPermissions.Governorates.Create, L("Permission:Create"));
        governorates.AddChild(GeoDirectoryPermissions.Governorates.Edit, L("Permission:Edit"));
        governorates.AddChild(GeoDirectoryPermissions.Governorates.Delete, L("Permission:Delete"));

        var districts = myGroup.AddPermission(GeoDirectoryPermissions.Districts.Default, L("Permission:Districts"));
        districts.AddChild(GeoDirectoryPermissions.Districts.Create, L("Permission:Create"));
        districts.AddChild(GeoDirectoryPermissions.Districts.Edit, L("Permission:Edit"));
        districts.AddChild(GeoDirectoryPermissions.Districts.Delete, L("Permission:Delete"));

        var subDistricts = myGroup.AddPermission(GeoDirectoryPermissions.SubDistricts.Default, L("Permission:SubDistricts"));
        subDistricts.AddChild(GeoDirectoryPermissions.SubDistricts.Create, L("Permission:Create"));
        subDistricts.AddChild(GeoDirectoryPermissions.SubDistricts.Edit, L("Permission:Edit"));
        subDistricts.AddChild(GeoDirectoryPermissions.SubDistricts.Delete, L("Permission:Delete"));

        var villages = myGroup.AddPermission(GeoDirectoryPermissions.Villages.Default, L("Permission:Villages"));
        villages.AddChild(GeoDirectoryPermissions.Villages.Create, L("Permission:Create"));
        villages.AddChild(GeoDirectoryPermissions.Villages.Edit, L("Permission:Edit"));
        villages.AddChild(GeoDirectoryPermissions.Villages.Delete, L("Permission:Delete"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<GeoDirectoryResource>(name);
    }
}
