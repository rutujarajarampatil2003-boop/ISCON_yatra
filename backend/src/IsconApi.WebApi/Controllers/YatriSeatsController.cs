using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using IsconApi.Application.DTOs;
using IsconApi.Application.Services;

namespace IsconApi.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class YatriSeatsController : ControllerBase
{
    private readonly IYatriSeatService _service;

    public YatriSeatsController(IYatriSeatService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _service.GetAllAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("{vehicleTripId}/{seatNumber:int}")]
    public async Task<IActionResult> GetByIds(string vehicleTripId, int seatNumber, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdsAsync(vehicleTripId, seatNumber, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(YatriSeatDto dto, CancellationToken cancellationToken)
    {
        var created = await _service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetByIds), new { vehicleTripId = created.VehicleTripId, seatNumber = created.SeatNumber }, created);
    }

    [HttpDelete("{vehicleTripId}/{seatNumber:int}")]
    public async Task<IActionResult> Delete(string vehicleTripId, int seatNumber, CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(vehicleTripId, seatNumber, cancellationToken);
        return NoContent();
    }
}
