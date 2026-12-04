using CampusDirectory.Api.Data;
using CampusDirectory.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusDirectory.Api.Controllers;

[ApiController]
[Route("api/breakfast-foods")]
public sealed class BreakfastFoodsController(CampusDirectoryContext database) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromQuery] int? id, CancellationToken cancellationToken)
    {
        var query = database.BreakfastFoods.AsNoTracking();
        if (id is null or 0)
        {
            return Ok(await query.OrderBy(item => item.Id).Take(5).ToListAsync(cancellationToken));
        }

        var item = await query.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [ProducesResponseType<BreakfastFood>(StatusCodes.Status201Created)]
    public async Task<ActionResult<BreakfastFood>> Create(BreakfastFoodInput input, CancellationToken cancellationToken)
    {
        var item = input.ToEntity();
        database.BreakfastFoods.Add(item);
        await database.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, BreakfastFoodInput input, CancellationToken cancellationToken)
    {
        var item = await database.BreakfastFoods.FindAsync(new object[] { id }, cancellationToken);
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
        var item = await database.BreakfastFoods.FindAsync(new object[] { id }, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        database.BreakfastFoods.Remove(item);
        await database.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
