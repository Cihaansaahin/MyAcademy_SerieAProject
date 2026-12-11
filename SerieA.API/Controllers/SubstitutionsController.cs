using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs.SubstitutionDtos;
using SerieA.API.Entities;

namespace SerieA.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubstitutionsController(SerieADbContext context, IMapper mapper) : ControllerBase
    {
        private const int MaxSubstitutions = 5;

        // GET /api/substitutions?matchId=13
        [HttpGet]
        public async Task<ActionResult<List<ResultSubstitutionDto>>> GetAll([FromQuery] int? matchId)
        {
            var query = context.Substitutions.AsQueryable();
            if (matchId is not null)
                query = query.Where(s => s.MatchId == matchId);

            return await query
                .OrderBy(s => s.MatchId).ThenBy(s => s.Minute).ThenBy(s => s.ExtraMinute)
                .ProjectTo<ResultSubstitutionDto>(mapper.ConfigurationProvider)
                .ToListAsync();
        }

        // GET /api/substitutions/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ResultSubstitutionDto>> GetById(int id)
        {
            var sub = await FindDtoAsync(id);
            return sub is null ? NotFound(Msg($"{id} numaralı değişiklik bulunamadı.")) : sub;
        }

        // POST /api/substitutions  -> 201 / 400
        [HttpPost]
        public async Task<ActionResult<ResultSubstitutionDto>> Create(CreateSubstitutionDto dto)
        {
            var error = await ValidateAsync(dto.MatchId, dto.TeamId, dto.PlayerIn, dto.PlayerOut, dto.Minute, dto.ExtraMinute);
            if (error is not null) return BadRequest(Msg(error));

            var sub = mapper.Map<Substitution>(dto);
            context.Substitutions.Add(sub);
            await context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = sub.Id }, await FindDtoAsync(sub.Id));
        }

        // PUT /api/substitutions/1  -> 204 / 400 / 404
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateSubstitutionDto dto)
        {
            var sub = await context.Substitutions.FindAsync(id);
            if (sub is null) return NotFound(Msg($"{id} numaralı değişiklik bulunamadı."));

            var error = await ValidateAsync(dto.MatchId, dto.TeamId, dto.PlayerIn, dto.PlayerOut, dto.Minute, dto.ExtraMinute, id);
            if (error is not null) return BadRequest(Msg(error));

            mapper.Map(dto, sub);
            await context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/substitutions/1  -> 204 / 404
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var sub = await context.Substitutions.FindAsync(id);
            if (sub is null) return NotFound(Msg($"{id} numaralı değişiklik bulunamadı."));

            context.Substitutions.Remove(sub);
            await context.SaveChangesAsync();
            return NoContent();
        }

        // ---------- Yardımcılar ----------

        // Değişiklik kuralları. subId: güncellenen kayıt (kendisi sayılmasın diye)
        private async Task<string?> ValidateAsync(int matchId, int teamId, string playerIn, string playerOut,
            int minute, int? extraMinute, int? subId = null)
        {
            var match = await context.Matches.FindAsync(matchId);
            if (match is null)
                return $"{matchId} numaralı maç bulunamadı.";

            if (teamId != match.HomeTeamId && teamId != match.AwayTeamId)
                return "Değişiklik yapan takım bu maçta oynamıyor.";

            if (match.Status is not (MatchStatus.Live or MatchStatus.Finished))
                return "Değişiklik sadece canlı veya tamamlanmış maça eklenebilir.";

            if (extraMinute is not null && minute is not (45 or 90))
                return "Uzatma dakikası sadece 45. veya 90. dakikaya eklenebilir.";

            if (Same(playerIn, playerOut))
                return "Oyuna giren ve oyundan çıkan oyuncu aynı olamaz.";

            // Takımın bu maçtaki diğer değişiklikleri
            var teamSubs = await context.Substitutions
                .Where(s => s.MatchId == matchId && s.TeamId == teamId && (subId == null || s.Id != subId))
                .ToListAsync();

            if (teamSubs.Count >= MaxSubstitutions)
                return $"Bir takım bir maçta en fazla {MaxSubstitutions} değişiklik yapabilir.";

            if (teamSubs.Any(s => Same(s.PlayerOut, playerIn)))
                return $"{playerIn} oyundan çıktı, tekrar oyuna giremez.";

            if (teamSubs.Any(s => Same(s.PlayerIn, playerIn)))
                return $"{playerIn} zaten oyuna girdi.";

            if (teamSubs.Any(s => Same(s.PlayerOut, playerOut)))
                return $"{playerOut} zaten oyundan çıktı.";

            return null;
        }

        private static bool Same(string a, string b) =>
            string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

        private Task<ResultSubstitutionDto?> FindDtoAsync(int id) =>
            context.Substitutions.Where(s => s.Id == id)
                .ProjectTo<ResultSubstitutionDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

        private static object Msg(string message) => new { message };
    }
}
