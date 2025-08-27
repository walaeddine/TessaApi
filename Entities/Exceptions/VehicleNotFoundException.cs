namespace Entities.Exceptions;

public sealed class VehicleNotFoundException : NotFoundException
{
    public VehicleNotFoundException(string id) : base($"The vehicle with id: {id} doesn't exist in the database.")
    {
    }
}

public sealed class CustomerNotFoundException : NotFoundException
{
    public CustomerNotFoundException(string id) : base($"The customer with id: {id} doesn't exist in the database.")
    {
    }
}