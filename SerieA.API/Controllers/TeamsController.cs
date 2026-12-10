using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs;

namespace SerieA.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamsController(SerieADbContext context, IMapper mapper) : ControllerBase
{
    // GET /api/teams
    [HttpGet]
    public async Task<ActionResult<List<TeamDto>>> GetAll() =>
        await context.Teams
            .OrderBy(t => t.Name)
            .ProjectTo<TeamDto>(mapper.ConfigurationProvider)
            .ToListAsync();

    // GET /api/teams/8  -> yoksa 404
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TeamDto>> GetById(int id)
    {
        var team = await context.Teams.FindAsync(id);
        return team is null
            ? NotFound(new { message = $"{id} numaralı takım bulunamadı." })
            : mapper.Map<TeamDto>(team);
    }
}