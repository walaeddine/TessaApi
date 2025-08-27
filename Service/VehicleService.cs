using System.Net.Sockets;
using Contracts;
using Entities.Exceptions;
using Service.Contracts;
using Service.Mapping;
using Shared.DataTransferObjects;

namespace Service;

internal sealed class VehicleService : IVehicleService
{
    private IRepositoryManager _repository;

    public VehicleService(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<IEnumerable<VehicleDto>> GetAllAsync()
    {
        var vehicles = await _repository.Vehicle.GetAllAsync();
        return vehicles.AsDto();
    }

    public async Task<VehicleDto?> GetByIdAsync(string id)
    {
        var vehicle = await _repository.Vehicle.GetByIdAsync(id);
        if (vehicle is null) throw new VehicleNotFoundException(id);

        return vehicle.AsDto();
    }

    public async Task<VehicleDto> CreateAsync(VehicleForCreationDto dto)
    {
        var vehicle = dto.ToEntity();
        var created = await _repository.Vehicle.CreateAsync(vehicle);

        if (!created) return null!;

        return vehicle.AsDto();
    }

    public async Task<bool> DeleteByIdAsync(string id)
    {
        var vehicle = await _repository.Vehicle.GetByIdAsync(id);
        if (vehicle is null) throw new VehicleNotFoundException(id);

        return await _repository.Vehicle.DeleteByIdAsync(id);
    }

    public async Task<bool> UpdateAsync(string id, VehicleForUpdateDto dto)
    {
        var vehicle = await _repository.Vehicle.GetByIdAsync(id);
        if (vehicle is null) throw new VehicleNotFoundException(id);

        dto.UpdateVehicle(vehicle);

        return await _repository.Vehicle.UpdateAsync(vehicle);
    }
}