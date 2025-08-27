using Entities.Models;
using Shared.DataTransferObjects;

namespace Service.Mapping;

public static class CustomerMapping
{
    public static CustomerDto AsDto(this Customer customer)
    {
        return new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Address = customer.Address,
            Country = customer.Country,
            FleetSize = customer.FleetSize
        };
    }

    public static IEnumerable<CustomerDto> AsDto(this IEnumerable<Customer> customers) =>
        customers.Select(AsDto);

    public static Customer ToEntity(this CustomerForCreationDto dto)
    {
        return new Customer
        {
            Id = Guid.NewGuid().ToString(),
            Name = dto.Name,
            Address = dto.Address,
            Country = dto.Country,
            FleetSize = dto.FleetSize
        };
    }

    public static void UpdateCustomer(this Customer customer, CustomerForUpdateDto dto)
    {
        customer.Name = dto.Name ?? customer.Name;
        customer.Address = dto.Address ?? customer.Address;
        customer.Country = dto.Country ?? customer.Country;
        customer.FleetSize = dto.FleetSize;
    }
}