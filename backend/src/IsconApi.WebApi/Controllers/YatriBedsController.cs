using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using IsconApi.Application.DTOs;
using IsconApi.Application.Services;

namespace IsconApi.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class YatriBedsController : ControllerBase
{
    private readonly IYatriBedService _service;

    public YatriBedsController(IYatriBedService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _service.GetAllAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("{roomAllocationId}/{bedIndex:int}")]
    public async Task<IActionResult> GetByIds(string roomAllocationId, int bedIndex, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdsAsync(roomAllocationId, bedIndex, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(YatriBedDto dto, CancellationToken cancellationToken)
    {
        var created = await _service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetByIds), new { roomAllocationId = created.RoomAllocationId, bedIndex = created.BedIndex }, created);
    }

    [HttpDelete("{roomAllocationId}/{bedIndex:int}")]
    public async Task<IActionResult> Delete(string roomAllocationId, int bedIndex, CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(roomAllocationId, bedIndex, cancellationToken);
        return NoContent();
    }
}
