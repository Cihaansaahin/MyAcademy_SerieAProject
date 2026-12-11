using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs.MatchDtos;
using SerieA.API.Entities;

namespace SerieA.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchesController(SerieADbContext context, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<ResultMatchDto>>> GetAll(
        [FromQuery] int? week, [FromQuery] MatchStatus? status, [FromQuery] string? team)
        {
            var query = context.Matches.AsQueryable();

            if (week is not null)
                query = query.Where(m => m.Week == week);

            if (status is not null)
                query = query.Where(m => m.Status == status);

            if (!string.IsNullOrWhiteSpace(team))
                query = query.Where(m => m.HomeTeam.Name.Contains(team) || m.AwayTeam.Name.Contains(team));

            return await query
                .OrderBy(m => m.Week).ThenBy(m => m.MatchDate).ThenBy(m => m.Id)
                .ProjectTo<ResultMatchDto>(mapper.ConfigurationProvider)
                .ToListAsync();
        }


        // GET /api/matches/week/12  -> o haftanın maçları, tarihe göre sıralı
        [HttpGet("week/{week:int}")]
        public async Task<ActionResult<List<ResultMatchDto>>> GetByWeek(int week)
        {
            if (week is < 1 or > 38)
                return BadRequest(Msg("Hafta 1 ile 38 arasında olmalı."));

            return await context.Matches
                .Where(m => m.Week == week)
                .OrderBy(m => m.MatchDate).ThenBy(m => m.Id)
                .ProjectTo<ResultMatchDto>(mapper.ConfigurationProvider)
                .ToListAsync();
        }

        // GET /api/matches/13  -> yoksa 404
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ResultMatchDto>> GetById(int id)
        {
            var match = await context.Matches
                .Where(m => m.Id == id)
                .ProjectTo<ResultMatchDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            return match is null ? NotFound(Msg($"{id} numaralı maç bulunamadı.")) : match;
        }

        private static object Msg(string message) => new { message };
    }
}
