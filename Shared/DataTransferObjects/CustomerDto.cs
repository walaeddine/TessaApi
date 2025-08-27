namespace Shared.DataTransferObjects;

public class CustomerDto
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public string? Address { get; set; }
    public string? Country { get; set; }
    public int FleetSize { get; set; }
}
public class CustomerForCreationDto
{
    public required string Name { get; set; }
    public string? Address { get; set; }
    public string? Country { get; set; }
    public int FleetSize { get; set; }
}
public class CustomerForUpdateDto
{
    public required string Name { get; set; }
    public string? Address { get; set; }
    public string? Country { get; set; }
    public int FleetSize { get; set; }
}