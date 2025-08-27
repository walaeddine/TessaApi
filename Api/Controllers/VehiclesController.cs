using Api.ActionFilters;
using Api.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using Shared.DataTransferObjects;

[ApiController]
public class VehiclesController : ControllerBase
{
    private readonly IServiceManager _service;

    public VehiclesController(IServiceManager service)
    {
        _service = service;
    }

    [HttpGet(VehiclesEndpoints.Vehicles.GetAll)]
    public async Task<IActionResult> GetAll()
    {
        var vehicles = await _service.VehicleService.GetAllAsync();
        return Ok(vehicles);
    }

    [HttpGet(VehiclesEndpoints.Vehicles.GetById)]
    public async Task<IActionResult> GetById([FromRoute] string id)
    {
        var vehicle = await _service.VehicleService.GetByIdAsync(id);
        return Ok(vehicle);
    }

    [HttpPost(VehiclesEndpoints.Vehicles.Create)]
    [ServiceFilter(typeof(ValidationFilterAttribute))]
    public async Task<IActionResult> Create([FromBody] VehicleForCreationDto dto)
    {
        var createdVehicle = await _service.VehicleService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = createdVehicle.Id }, createdVehicle);
    }

    [HttpPut(VehiclesEndpoints.Vehicles.Update)]
    [ServiceFilter(typeof(ValidationFilterAttribute))]
    public async Task<IActionResult> Update([FromRoute] string id, [FromBody] VehicleForUpdateDto dto)
    {
        await _service.VehicleService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete(VehiclesEndpoints.Vehicles.Delete)]
    public async Task<IActionResult> Delete([FromRoute] string id)
    {
        await _service.VehicleService.DeleteByIdAsync(id);
        return NoContent();
    }
}