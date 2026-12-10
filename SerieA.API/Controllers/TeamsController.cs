using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs.TeamDtos;
using SerieA.API.Entities;

namespace SerieA.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamsController(SerieADbContext context, IMapper mapper) : ControllerBase
{
    // GET /api/teams
    [HttpGet]
    public async Task<ActionResult<List<ResultTeamDto>>> GetAll() =>
        await context.Teams
            .OrderBy(t => t.Name)
            .ProjectTo<ResultTeamDto>(mapper.ConfigurationProvider)
            .ToListAsync();

    // GET /api/teams/8  -> yoksa 404
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ResultTeamDto>> GetById(int id)
    {
        var team = await context.Teams.FindAsync(id);
        return team is null
            ? NotFound(new { message = $"{id} numaralı takım bulunamadı." })
            : mapper.Map<ResultTeamDto>(team);
    }

    [HttpPost]
    public async Task<ActionResult<ResultTeamDto>> Create(CreateTeamDto dto)
    {
        if (await context.Teams.AnyAsync(t => t.Name == dto.Name))
            return Conflict(Msg($"'{dto.Name}' adında bir takım zaten var."));

        var team = mapper.Map<Team>(dto);
        context.Teams.Add(team);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = team.Id }, mapper.Map<ResultTeamDto>(team));
    }


    // PUT /api/teams/8  -> 204 / 404 / 409
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateTeamDto dto)
    {
        var team = await context.Teams.FindAsync(id);
        if (team is null) return NotFound(Msg($"{id} numaralı takım bulunamadı."));

        if (await context.Teams.AnyAsync(t => t.Name == dto.Name && t.Id != id))
            return Conflict(Msg($"'{dto.Name}' adında başka bir takım var."));

        mapper.Map(dto, team);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/teams/8  -> 204 / 404 / 409 (maçı varsa)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var team = await context.Teams.FindAsync(id);
        if (team is null) return NotFound(Msg($"{id} numaralı takım bulunamadı."));

        if (await context.Matches.AnyAsync(m => m.HomeTeamId == id || m.AwayTeamId == id))
            return Conflict(Msg($"{team.Name} takımının maçları var; önce maçları silin."));

        context.Teams.Remove(team);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private static object Msg(string message) => new { message };
}
