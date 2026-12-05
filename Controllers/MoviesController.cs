using FinalProject.Data;
using FinalProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController(AppDbContext context) : ControllerBase
{
    // GET api/Movies?id=1
    // If id is null or zero, returns the first five rows.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Movie>>> Get([FromQuery] int? id)
    {
        if (id is null or 0)
        {
            return await context.Movies.AsNoTracking().OrderBy(x => x.Id).Take(5).ToListAsync();
        }

        var item = await context.Movies.FindAsync(id.Value);
        if (item is null)
        {
            return NotFound();
        }

        return new List<Movie> { item };
    }

    // POST api/Movies
    [HttpPost]
    public async Task<ActionResult<Movie>> Create(Movie item)
    {
        item.Id = 0; // the database assigns the id
        context.Movies.Add(item);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    // PUT api/Movies/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Movie item)
    {
        var existing = await context.Movies.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        item.Id = id; // the id in the URL decides which row changes
        context.Entry(existing).CurrentValues.SetValues(item);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE api/Movies/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await context.Movies.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        context.Movies.Remove(existing);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
