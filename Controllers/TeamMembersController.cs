using FinalProject.Data;
using FinalProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamMembersController(AppDbContext context) : ControllerBase
{
    // GET api/TeamMembers?id=1
    // If id is null or zero, returns the first five rows.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeamMember>>> Get([FromQuery] int? id)
    {
        if (id is null or 0)
        {
            return await context.TeamMembers.AsNoTracking().OrderBy(x => x.Id).Take(5).ToListAsync();
        }

        var item = await context.TeamMembers.FindAsync(id.Value);
        if (item is null)
        {
            return NotFound();
        }

        return new List<TeamMember> { item };
    }

    // POST api/TeamMembers
    [HttpPost]
    public async Task<ActionResult<TeamMember>> Create(TeamMember item)
    {
        item.Id = 0; // the database assigns the id
        context.TeamMembers.Add(item);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    // PUT api/TeamMembers/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TeamMember item)
    {
        var existing = await context.TeamMembers.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        item.Id = id; // the id in the URL decides which row changes
        context.Entry(existing).CurrentValues.SetValues(item);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE api/TeamMembers/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await context.TeamMembers.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        context.TeamMembers.Remove(existing);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
