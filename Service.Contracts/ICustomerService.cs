using Shared.DataTransferObjects;
using Shared.RequestFeatures;

namespace Service.Contracts;

public interface ICustomerService
{
    Task<IEnumerable<CustomerDto>> GetAllAsync(CustomerParameters customerParameters);
    Task<CustomerDto?> GetByIdAsync(string id);
}