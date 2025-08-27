namespace Contracts;

public interface IRepositoryManager
{
    IVehicleRepository Vehicle { get; }
    ICustomerRepository Customer { get; }
}