using Contracts;

namespace Repository;

public sealed class RepositoryManager : IRepositoryManager
{
    private readonly IDbConnectionFactory _dbConnectionFactory;
    private readonly Lazy<IVehicleRepository> _vehicleRepository;
    private readonly Lazy<ICustomerRepository> _customerRepository;

    public RepositoryManager(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
        _vehicleRepository = new Lazy<IVehicleRepository>(() => new VehicleRepository(_dbConnectionFactory));
        _customerRepository = new Lazy<ICustomerRepository>(() => new CustomerRepository(_dbConnectionFactory));
    }

    public IVehicleRepository Vehicle => _vehicleRepository.Value;
    public ICustomerRepository Customer => _customerRepository.Value;
}
