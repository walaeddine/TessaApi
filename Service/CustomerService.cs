using Contracts;
using Entities.Exceptions;
using Service.Contracts;
using Service.Mapping;
using Shared.DataTransferObjects;
using Shared.RequestFeatures;

namespace Service;

internal sealed class CustomerService : ICustomerService
{
    private IRepositoryManager _repository;

    public CustomerService(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CustomerDto>> GetAllAsync(CustomerParameters customerParameters)
    {
        if (!customerParameters.ValidFleetSizeRange)
            throw new MaxFleetSizeRangeBadRequestException();

        var customers = await _repository.Customer.GetAllAsync(customerParameters);
        return customers.AsDto();
    }

    public async Task<CustomerDto?> GetByIdAsync(string id)
    {
        var customer = await _repository.Customer.GetByIdAsync(id);
        if (customer is null) throw new CustomerNotFoundException(id);

        return customer.AsDto();
    }
}