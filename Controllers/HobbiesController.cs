using FinalProject.Data;
using FinalProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HobbiesController(AppDbContext context) : ControllerBase
{
    // GET api/Hobbies?id=1
    // If id is null or zero, returns the first five rows.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Hobby>>> Get([FromQuery] int? id)
    {
        if (id is null or 0)
        {
            return await context.Hobbies.AsNoTracking().OrderBy(x => x.Id).Take(5).ToListAsync();
        }

        var item = await context.Hobbies.FindAsync(id.Value);
        if (item is null)
        {
            return NotFound();
        }

        return new List<Hobby> { item };
    }

    // POST api/Hobbies
    [HttpPost]
    public async Task<ActionResult<Hobby>> Create(Hobby item)
    {
        item.Id = 0; // the database assigns the id
        context.Hobbies.Add(item);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    // PUT api/Hobbies/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Hobby item)
    {
        var existing = await context.Hobbies.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        item.Id = id; // the id in the URL decides which row changes
        context.Entry(existing).CurrentValues.SetValues(item);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE api/Hobbies/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await context.Hobbies.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        context.Hobbies.Remove(existing);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
