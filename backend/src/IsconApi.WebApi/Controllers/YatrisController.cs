using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using IsconApi.Application.DTOs;
using IsconApi.Application.Services;

namespace IsconApi.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class YatrisController : ControllerBase
{
    private readonly IYatriService _yatriService;

    public YatrisController(IYatriService yatriService)
    {
        _yatriService = yatriService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var yatris = await _yatriService.GetAllAsync(cancellationToken);
        return Ok(yatris);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id, CancellationToken cancellationToken)
    {
        var yatri = await _yatriService.GetByIdAsync(id, cancellationToken);
        if (yatri == null) return NotFound();
        return Ok(yatri);
    }

    [HttpPost]
    public async Task<IActionResult> Create(YatriDto dto, CancellationToken cancellationToken)
    {
        var created = await _yatriService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, YatriDto dto, CancellationToken cancellationToken)
    {
        var updated = await _yatriService.UpdateAsync(id, dto, cancellationToken);
        if (!updated) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        var deleted = await _yatriService.DeleteAsync(id, cancellationToken);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
