namespace Service.Contracts;

public interface IServiceManager
{
    IVehicleService VehicleService { get; }
    ICustomerService CustomerService { get; }
}