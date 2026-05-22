using ChefRentalApi.Berles.Api;
using ChefRentalApi.Berles.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChefRentalApi.Berles.Api;

[ApiController]
[Route("api/berlesek")]

public class BerlesekController : ControllerBase

{
    private readonly BerlesService _service;

    public BerlesekController(BerlesService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BerlesResponseDto>>> GetAll(CancellationToken ct)
    {
        var items = await _service.GetAllAsync(ct);
        return Ok(items.Select(x => BerlesResponseDto.FromEntity(x)));

    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BerlesResponseDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _service.GetByIdAsync(id, ct);
        if (item is null) return NotFound();
        return Ok(BerlesResponseDto.FromEntity(item));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] BerlesCreateDto dto, CancellationToken ct)
    {
        var (ok, error, created) = await _service.CreateAsync(
            dto.Uid,
            dto.ChefId,
            dto.StartDate,
            dto.EndDate,
            dto.DailyRate,
            dto.BaseFee,
            ct);

        if (!ok)
        {
            return BadRequest(new ErrorDto { Error = error ?? "BadRequest" });
        }

        return CreatedAtAction(nameof(GetById), new { id = created!.Id }, BerlesResponseDto.FromEntity(created!));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _service.DeleteAsync(id, ct);
        if (!deleted) return NotFound();
        return NoContent();
    }
}

