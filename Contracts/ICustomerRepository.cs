using Entities.Models;
using Shared.RequestFeatures;

namespace Contracts;

public interface ICustomerRepository
{
    Task<IEnumerable<Customer>> GetAllAsync(CustomerParameters customerParameters);
    Task<Customer?> GetByIdAsync(string id);
}