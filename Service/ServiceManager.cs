using Contracts;
using Service.Contracts;

namespace Service;

public class ServiceManager : IServiceManager
{
    private readonly Lazy<IVehicleService> _vehicleService;
    private readonly Lazy<ICustomerService> _customerService;
    public ServiceManager(IRepositoryManager repository)
    {
        _vehicleService = new Lazy<IVehicleService>(() => new VehicleService(repository));
        _customerService = new Lazy<ICustomerService>(() => new CustomerService(repository));
    }
    public IVehicleService VehicleService => _vehicleService.Value;
    public ICustomerService CustomerService => _customerService.Value;

}
