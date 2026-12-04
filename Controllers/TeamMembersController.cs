using CampusDirectory.Api.Data;
using CampusDirectory.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusDirectory.Api.Controllers;

[ApiController]
[Route("api/team-members")]
public sealed class TeamMembersController(CampusDirectoryContext database) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromQuery] int? id, CancellationToken cancellationToken)
    {
        var query = database.TeamMembers.AsNoTracking();
        if (id is null or 0)
        {
            return Ok(await query.OrderBy(item => item.Id).Take(5).ToListAsync(cancellationToken));
        }

        var item = await query.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [ProducesResponseType<TeamMember>(StatusCodes.Status201Created)]
    public async Task<ActionResult<TeamMember>> Create(TeamMemberInput input, CancellationToken cancellationToken)
    {
        var item = input.ToEntity();
        database.TeamMembers.Add(item);
        await database.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, TeamMemberInput input, CancellationToken cancellationToken)
    {
        var item = await database.TeamMembers.FindAsync(new object[] { id }, cancellationToken);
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
        var item = await database.TeamMembers.FindAsync(new object[] { id }, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        database.TeamMembers.Remove(item);
        await database.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
