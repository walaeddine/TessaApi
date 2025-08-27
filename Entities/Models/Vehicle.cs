namespace Entities.Models;

public class Vehicle
{
    public required string Id { get; set; }
    public required string ChassisNo { get; set; }
    public required string Model { get; set; }
    public required string Type { get; set; }
    public required string Application { get; set; }
    public required string Cab { get; set; }
    public int Year { get; set; }
    public int Mileage { get; set; }
    public string? CustomerId { get; set; }
}