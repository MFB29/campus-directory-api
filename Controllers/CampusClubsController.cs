using CampusDirectory.Api.Data;
using CampusDirectory.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusDirectory.Api.Controllers;

[ApiController]
[Route("api/campus-clubs")]
public sealed class CampusClubsController(CampusDirectoryContext database) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromQuery] int? id, CancellationToken cancellationToken)
    {
        var query = database.CampusClubs.AsNoTracking();
        if (id is null or 0)
        {
            return Ok(await query.OrderBy(item => item.Id).Take(5).ToListAsync(cancellationToken));
        }

        var item = await query.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [ProducesResponseType<CampusClub>(StatusCodes.Status201Created)]
    public async Task<ActionResult<CampusClub>> Create(CampusClubInput input, CancellationToken cancellationToken)
    {
        var item = input.ToEntity();
        database.CampusClubs.Add(item);
        await database.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, CampusClubInput input, CancellationToken cancellationToken)
    {
        var item = await database.CampusClubs.FindAsync(new object[] { id }, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        input.ApplyTo(item);
        await database.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var item = await database.CampusClubs.FindAsync(new object[] { id }, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        database.CampusClubs.Remove(item);
        await database.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
