using Api.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using Shared.RequestFeatures;

[ApiController]
public class CustomersController : ControllerBase
{
    private readonly IServiceManager _service;

    public CustomersController(IServiceManager service) => _service = service;

    [HttpGet(CustomersEndpoints.Customers.GetAll)]
    public async Task<IActionResult> GetAll([FromQuery] CustomerParameters customerParameters)
    {
        var customers = await _service.CustomerService.GetAllAsync(customerParameters);
        return Ok(customers);
    }

    [HttpGet(CustomersEndpoints.Customers.GetById)]
    public async Task<IActionResult> GetById([FromRoute] string id)
    {
        var customer = await _service.CustomerService.GetByIdAsync(id);
        return Ok(customer);
    }
}