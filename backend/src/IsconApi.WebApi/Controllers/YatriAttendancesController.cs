using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using IsconApi.Application.DTOs;
using IsconApi.Application.Services;

namespace IsconApi.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class YatriAttendancesController : ControllerBase
{
    private readonly IYatriAttendanceService _service;

    public YatriAttendancesController(IYatriAttendanceService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _service.GetAllAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("{yatriId}/{checkpointId}")]
    public async Task<IActionResult> GetByIds(string yatriId, string checkpointId, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdsAsync(yatriId, checkpointId, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(YatriAttendanceDto dto, CancellationToken cancellationToken)
    {
        var created = await _service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetByIds), new { yatriId = created.YatriId, checkpointId = created.CheckpointId }, created);
    }

    [HttpPut("{yatriId}/{checkpointId}")]
    public async Task<IActionResult> Update(string yatriId, string checkpointId, YatriAttendanceDto dto, CancellationToken cancellationToken)
    {
        await _service.UpdateAsync(yatriId, checkpointId, dto, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{yatriId}/{checkpointId}")]
    public async Task<IActionResult> Delete(string yatriId, string checkpointId, CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(yatriId, checkpointId, cancellationToken);
        return NoContent();
    }
}
