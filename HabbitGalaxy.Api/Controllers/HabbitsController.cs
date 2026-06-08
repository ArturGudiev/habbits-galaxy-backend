using HabbitGalaxy.Api.Data;
using HabbitGalaxy.Api.DTOs;
using HabbitGalaxy.Api.Models;
using HabbitGalaxy.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HabbitGalaxy.Api.Controllers;

[ApiController]
[Route("habbits")]
public class HabbitsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<HabbitDto>>> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] bool open = false,
        CancellationToken cancellationToken = default)
    {
        if (page < 1 || pageSize < 1)
        {
            return BadRequest("page and pageSize must be greater than 0.");
        }

        if (!open)
        {
            var query = db.Habbits.AsNoTracking().OrderBy(h => h.Description);

            var count = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(h => new HabbitDto(h.Id, h.Description, h.DaysToCheck))
                .ToListAsync(cancellationToken);

            return Ok(new PaginatedResponse<HabbitDto>
            {
                Count = count,
                Items = items
            });
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var candidates = await db.Habbits
            .AsNoTracking()
            .Select(h => new
            {
                h.Id,
                h.Description,
                h.DaysToCheck,
                LastCheck = h.Checks
                    .OrderByDescending(c => c.CheckTime)
                    .Select(c => (DateTimeOffset?)c.CheckTime)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        var openHabbits = candidates
            .Where(h => HabbitOpenFilter.IsOpen(h.DaysToCheck, h.LastCheck, today))
            .OrderBy(h => h.Description)
            .Select(h => new HabbitDto(h.Id, h.Description, h.DaysToCheck))
            .ToList();

        return Ok(new PaginatedResponse<HabbitDto>
        {
            Count = openHabbits.Count,
            Items = openHabbits
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList()
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<HabbitDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var habbit = await db.Habbits
            .AsNoTracking()
            .Where(h => h.Id == id)
            .Select(h => new HabbitDto(h.Id, h.Description, h.DaysToCheck))
            .FirstOrDefaultAsync(cancellationToken);

        return habbit is null ? NotFound() : Ok(habbit);
    }

    [HttpPost]
    public async Task<ActionResult<HabbitDto>> Create(
        [FromBody] CreateHabbitRequest request,
        CancellationToken cancellationToken)
    {
        var habbit = new Habbit
        {
            Description = request.Description,
            DaysToCheck = request.DaysToCheck
        };

        db.Habbits.Add(habbit);
        await db.SaveChangesAsync(cancellationToken);

        var dto = new HabbitDto(habbit.Id, habbit.Description, habbit.DaysToCheck);
        return CreatedAtAction(nameof(GetById), new { id = habbit.Id }, dto);
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult<HabbitDto>> Update(
        int id,
        [FromBody] UpdateHabbitRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Description is null && request.DaysToCheck is null)
        {
            return BadRequest("At least one field must be provided.");
        }

        var habbit = await db.Habbits.FirstOrDefaultAsync(h => h.Id == id, cancellationToken);
        if (habbit is null)
        {
            return NotFound();
        }

        if (request.Description is not null)
        {
            habbit.Description = request.Description;
        }

        if (request.DaysToCheck is not null)
        {
            habbit.DaysToCheck = request.DaysToCheck;
        }

        await db.SaveChangesAsync(cancellationToken);

        return Ok(new HabbitDto(habbit.Id, habbit.Description, habbit.DaysToCheck));
    }
}
