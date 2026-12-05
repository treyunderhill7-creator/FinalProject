using FinalProject.Data;
using FinalProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BreakfastFoodsController(AppDbContext context) : ControllerBase
{
    // GET api/BreakfastFoods?id=1
    // If id is null or zero, returns the first five rows.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BreakfastFood>>> Get([FromQuery] int? id)
    {
        if (id is null or 0)
        {
            return await context.BreakfastFoods.AsNoTracking().OrderBy(x => x.Id).Take(5).ToListAsync();
        }

        var item = await context.BreakfastFoods.FindAsync(id.Value);
        if (item is null)
        {
            return NotFound();
        }

        return new List<BreakfastFood> { item };
    }

    // POST api/BreakfastFoods
    [HttpPost]
    public async Task<ActionResult<BreakfastFood>> Create(BreakfastFood item)
    {
        item.Id = 0; // the database assigns the id
        context.BreakfastFoods.Add(item);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    // PUT api/BreakfastFoods/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BreakfastFood item)
    {
        var existing = await context.BreakfastFoods.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        item.Id = id; // the id in the URL decides which row changes
        context.Entry(existing).CurrentValues.SetValues(item);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE api/BreakfastFoods/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await context.BreakfastFoods.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        context.BreakfastFoods.Remove(existing);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
