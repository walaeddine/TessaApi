namespace Entities.ConfigurationModels;

public class SnowflakeConfiguration
{
    public string Section { get; set; } = "Snowflake";
    public string? Account { get; set; }
    public string? User { get; set; }
    public string? Db { get; set; }
    public string? Schema { get; set; }
    public string? Warehouse { get; set; }
    public string? PrivateKeyPath { get; set; }
}