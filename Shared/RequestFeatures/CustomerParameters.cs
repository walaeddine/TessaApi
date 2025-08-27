namespace Shared.RequestFeatures;

public class CustomerParameters : RequestParameters
{
    public CustomerParameters() => OrderBy = "name";
    public uint MinFleetSize { get; set; } = 0;
    public uint MaxFleetSize { get; set; } = 2000;
    public bool ValidFleetSizeRange => MaxFleetSize > MinFleetSize;

    public string? SearchTerm { get; set; }

}