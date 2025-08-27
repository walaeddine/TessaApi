namespace Entities.Models;

public class Customer
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public string? Address { get; set; }
    public string? Country { get; set; }
    public int FleetSize { get; set; }
}
