using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs.MatchGoalDtos;
using SerieA.API.Entities;

namespace SerieA.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchGoalsController(SerieADbContext context, IMapper mapper) : ControllerBase
    {
        // GET /api/matchgoals?matchId=13
        [HttpGet]
        public async Task<ActionResult<List<ResultMatchGoalDto>>> GetAll([FromQuery] int? matchId)
        {
            var query = context.MatchGoals.AsQueryable();
            if (matchId is not null)
                query = query.Where(g => g.MatchId == matchId);

            return await query
                .OrderBy(g => g.MatchId).ThenBy(g => g.Minute).ThenBy(g => g.ExtraMinute)
                .ProjectTo<ResultMatchGoalDto>(mapper.ConfigurationProvider)
                .ToListAsync();
        }

        // GET /api/matchgoals/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ResultMatchGoalDto>> GetById(int id)
        {
            var goal = await FindDtoAsync(id);
            return goal is null ? NotFound(Msg($"{id} numaralı gol bulunamadı.")) : goal;
        }

        // POST /api/matchgoals  -> 201 / 400
        [HttpPost]
        public async Task<ActionResult<ResultMatchGoalDto>> Create(CreateMatchGoalDto dto)
        {
            var error = await ValidateAsync(dto.MatchId, dto.TeamId, dto.PlayerName, dto.AssistPlayerName, dto.Minute, dto.ExtraMinute);
            if (error is not null) return BadRequest(Msg(error));

            var goal = mapper.Map<MatchGoal>(dto);
            context.MatchGoals.Add(goal);
            await context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = goal.Id }, await FindDtoAsync(goal.Id));
        }

        // PUT /api/matchgoals/1  -> 204 / 400 / 404
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateMatchGoalDto dto)
        {
            var goal = await context.MatchGoals.FindAsync(id);
            if (goal is null) return NotFound(Msg($"{id} numaralı gol bulunamadı."));

            var error = await ValidateAsync(dto.MatchId, dto.TeamId, dto.PlayerName, dto.AssistPlayerName, dto.Minute, dto.ExtraMinute, id);
            if (error is not null) return BadRequest(Msg(error));

            mapper.Map(dto, goal);
            await context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/matchgoals/1  -> 204 / 404
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var goal = await context.MatchGoals.FindAsync(id);
            if (goal is null) return NotFound(Msg($"{id} numaralı gol bulunamadı."));

            context.MatchGoals.Remove(goal);
            await context.SaveChangesAsync();
            return NoContent();
        }

        // ---------- Yardımcılar ----------

        // Gol kuralları. goalId: güncellenen gol (kendisi sayılmasın diye)
        private async Task<string?> ValidateAsync(int matchId, int teamId, string playerName, string? assist,
            int minute, int? extraMinute, int? goalId = null)
        {
            var match = await context.Matches.FindAsync(matchId);
            if (match is null)
                return $"{matchId} numaralı maç bulunamadı.";

            if (teamId != match.HomeTeamId && teamId != match.AwayTeamId)
                return "Golü atan takım bu maçta oynamıyor.";

            if (match.Status is not (MatchStatus.Live or MatchStatus.Finished))
                return "Gol sadece canlı veya tamamlanmış maça eklenebilir.";

            if (extraMinute is not null && minute is not (45 or 90))
                return "Uzatma dakikası sadece 45. veya 90. dakikaya eklenebilir.";

            if (assist is not null && string.Equals(assist.Trim(), playerName.Trim(), StringComparison.OrdinalIgnoreCase))
                return "Asist yapan oyuncu golü atan oyuncu olamaz.";

            // Gol kayıtları skoru geçemez
            var teamScore = teamId == match.HomeTeamId ? match.HomeScore : match.AwayScore;
            var goalCount = await context.MatchGoals.CountAsync(g =>
                g.MatchId == matchId && g.TeamId == teamId && (goalId == null || g.Id != goalId));
            if (goalCount + 1 > teamScore)
                return $"Bu takımın skoru {teamScore}, daha fazla gol kaydı eklenemez. Önce maçın skorunu güncelleyin.";

            return null;
        }

        private Task<ResultMatchGoalDto?> FindDtoAsync(int id) =>
            context.MatchGoals.Where(g => g.Id == id)
                .ProjectTo<ResultMatchGoalDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

        private static object Msg(string message) => new { message };
    }
}
