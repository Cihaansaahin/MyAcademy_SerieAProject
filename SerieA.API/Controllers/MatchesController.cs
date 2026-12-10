using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs.MatchDtos;

namespace SerieA.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchesController(SerieADbContext context, IMapper mapper) : ControllerBase
    {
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
