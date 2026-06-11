namespace EBS.GeoDirectory;

public static class GeoDirectoryDbProperties
{
    public static string DbTablePrefix { get; set; } = "GeoDirectory";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "GeoDirectory";
}
