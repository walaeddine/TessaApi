using Shared.DataTransferObjects;

namespace Service.Contracts;

public interface IVehicleService
{
    Task<IEnumerable<VehicleDto>> GetAllAsync();
    Task<VehicleDto?> GetByIdAsync(string id);
    Task<VehicleDto> CreateAsync(VehicleForCreationDto vehicle);
    Task<bool> DeleteByIdAsync(string id);
    Task<bool> UpdateAsync(string id, VehicleForUpdateDto vehicle);
}