using Entities.Models;
using Shared.DataTransferObjects;

namespace Service.Mapping;

public static class VehicleMapping
{
    public static VehicleDto AsDto(this Vehicle vehicle)
    {
        return new VehicleDto
        {
            Id = vehicle.Id,
            ChassisNo = vehicle.ChassisNo,
            Model = vehicle.Model,
            Type = vehicle.Type,
            Application = vehicle.Application,
            Cab = vehicle.Cab,
            Year = vehicle.Year
        };
    }

    public static IEnumerable<VehicleDto> AsDto(this IEnumerable<Vehicle> vehicles) =>
        vehicles.Select(AsDto);

    public static Vehicle ToEntity(this VehicleForCreationDto dto)
    {
        return new Vehicle
        {
            Id = Guid.NewGuid().ToString(),
            ChassisNo = dto.ChassisNo,
            Model = dto.Model,
            Type = dto.Type,
            Application = dto.Application,
            Cab = dto.Cab,
            Year = dto.Year

        };
    }

    public static void UpdateVehicle(this VehicleForUpdateDto dto, Vehicle vehicle)
    {
        vehicle.ChassisNo = dto.ChassisNo ?? vehicle.ChassisNo;
        vehicle.Model = dto.Model ?? vehicle.Model;
        vehicle.Type = dto.Type ?? vehicle.Type;
        vehicle.Application = dto.Application ?? vehicle.Application;
        vehicle.Cab = dto.Cab ?? vehicle.Cab;
        vehicle.Year = dto.Year ?? vehicle.Year;
    }
}