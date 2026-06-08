using HabbitGalaxy.Api.Data;
using HabbitGalaxy.Api.DTOs;
using HabbitGalaxy.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HabbitGalaxy.Api.Controllers;

[ApiController]
[Route("habbit-records")]
public class HabbitRecordsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<HabbitCheckDto>>> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] int? habbitId = null,
        CancellationToken cancellationToken = default)
    {
        if (page < 1 || pageSize < 1)
        {
            return BadRequest("page and pageSize must be greater than 0.");
        }

        var query = db.HabbitChecks.AsNoTracking();

        if (habbitId is not null)
        {
            query = query.Where(c => c.HabbitId == habbitId);
        }

        query = query.OrderByDescending(c => c.CheckTime);

        var count = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new HabbitCheckDto(c.Id, c.HabbitId, c.IsSuccess, c.CheckTime))
            .ToListAsync(cancellationToken);

        return Ok(new PaginatedResponse<HabbitCheckDto>
        {
            Count = count,
            Items = items
        });
    }

    [HttpPost]
    public async Task<ActionResult<HabbitCheckDto>> Create(
        [FromBody] CreateHabbitCheckRequest request,
        CancellationToken cancellationToken)
    {
        var habbitExists = await db.Habbits
            .AnyAsync(h => h.Id == request.HabbitId, cancellationToken);

        if (!habbitExists)
        {
            return BadRequest($"Habbit with id '{request.HabbitId}' was not found.");
        }

        var record = new HabbitCheck
        {
            Id = Guid.NewGuid(),
            HabbitId = request.HabbitId,
            IsSuccess = request.IsSuccess,
            CheckTime = request.CheckTime
        };

        db.HabbitChecks.Add(record);
        await db.SaveChangesAsync(cancellationToken);

        var dto = new HabbitCheckDto(record.Id, record.HabbitId, record.IsSuccess, record.CheckTime);
        return CreatedAtAction(nameof(List), new { habbitId = record.HabbitId }, dto);
    }
}
