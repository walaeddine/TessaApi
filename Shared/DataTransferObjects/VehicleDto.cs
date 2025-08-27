using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects;

public class VehicleDto
{
    public string? Id { get; set; }
    public string? ChassisNo { get; set; }
    public string? Model { get; set; }
    public string? Type { get; set; }
    public string? Application { get; set; }
    public string? Cab { get; set; }
    public int Year { get; set; }
}
public class VehicleForCreationDto
{
    [Required(ErrorMessage = "ChassisNo is Required")]
    public required string ChassisNo { get; set; }

    [Required(ErrorMessage = "Model is Required")]
    public required string Model { get; set; }

    [Required(ErrorMessage = "Type is Required")]
    public required string Type { get; set; }

    [Required(ErrorMessage = "Application is Required")]
    public required string Application { get; set; }

    [Required(ErrorMessage = "Cab is Required")]
    public required string Cab { get; set; }

    [Required(ErrorMessage = "Year is Required")]
    public int Year { get; set; }
}
public class VehicleForUpdateDto
{
    public string? ChassisNo { get; set; }
    public string? Model { get; set; }
    public string? Type { get; set; }
    public string? Application { get; set; }
    public string? Cab { get; set; }
    public int? Year { get; set; }
}