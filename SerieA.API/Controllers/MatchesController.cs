using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs.MatchDtos;
using SerieA.API.Entities;

namespace SerieA.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MatchesController(SerieADbContext context, IMapper mapper) : ControllerBase
{
    // GET /api/matches?week=12&status=Finished&team=inter
    [HttpGet]
    public async Task<ActionResult<List<ResultMatchDetailDto>>> GetAll(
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
            .ProjectTo<ResultMatchDetailDto>(mapper.ConfigurationProvider)
            .ToListAsync();
    }

    // GET /api/matches/week/12
    [HttpGet("week/{week:int}")]
    public async Task<ActionResult<List<ResultMatchDetailDto>>> GetByWeek(int week)
    {
        if (week is < 1 or > 38)
            return BadRequest(Msg("Hafta 1 ile 38 arasında olmalı."));

        return await context.Matches
            .Where(m => m.Week == week)
            .OrderBy(m => m.MatchDate).ThenBy(m => m.Id)
            .ProjectTo<ResultMatchDetailDto>(mapper.ConfigurationProvider)
            .ToListAsync();
    }

    // GET /api/matches/13  -> yoksa 404
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ResultMatchDetailDto>> GetById(int id)
    {
        var match = await FindDtoAsync(id);
        return match is null ? NotFound(Msg($"{id} numaralı maç bulunamadı.")) : match;
    }

    // POST /api/matches  -> 201 / 400
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ResultMatchDetailDto>> Create(CreateMatchDto dto)
    {
        var error = await ValidateAsync(dto.HomeTeamId, dto.AwayTeamId, dto.Week, dto.Status, dto.HomeScore, dto.AwayScore);
        if (error is not null) return BadRequest(Msg(error));

        var match = mapper.Map<Match>(dto);
        await FillStadiumAsync(match);

        context.Matches.Add(match);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = match.Id }, await FindDtoAsync(match.Id));
    }

    // PUT /api/matches/13  -> 204 / 400 / 404
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateMatchDto dto)
    {
        var match = await context.Matches.FindAsync(id);
        if (match is null) return NotFound(Msg($"{id} numaralı maç bulunamadı."));

        var error = await ValidateAsync(dto.HomeTeamId, dto.AwayTeamId, dto.Week, dto.Status, dto.HomeScore, dto.AwayScore, id);
        if (error is not null) return BadRequest(Msg(error));

        mapper.Map(dto, match);
        await FillStadiumAsync(match);

        await context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/matches/13  -> 204 / 404 (golleri, kartları, değişiklikleri de silinir)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var match = await context.Matches.FindAsync(id);
        if (match is null) return NotFound(Msg($"{id} numaralı maç bulunamadı."));

        context.Matches.Remove(match);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // ---------- Yardımcılar ----------

    // İş kuralları. Hata varsa mesajı, yoksa null döner. matchId: güncellenen maç (kendisiyle çakışmasın diye)
    private async Task<string?> ValidateAsync(int homeId, int awayId, int week, MatchStatus status,
        int? homeScore, int? awayScore, int? matchId = null)
    {
        if (homeId == awayId)
            return "Ev sahibi ve deplasman takımı aynı olamaz.";

        if (await context.Teams.CountAsync(t => t.Id == homeId || t.Id == awayId) < 2)
            return "Seçilen takımlardan biri bulunamadı.";

        var busy = await context.Matches.AnyAsync(m =>
            m.Week == week &&
            (matchId == null || m.Id != matchId) &&
            (m.HomeTeamId == homeId || m.AwayTeamId == homeId || m.HomeTeamId == awayId || m.AwayTeamId == awayId));
        if (busy)
            return $"Takımlardan biri {week}. haftada zaten bir maç yapıyor.";

        var scored = status is MatchStatus.Finished or MatchStatus.Live;
        if (scored && (homeScore is null || awayScore is null))
            return "Canlı veya tamamlanmış maçta iki skor da girilmelidir.";
        if (!scored && (homeScore is not null || awayScore is not null))
            return "Başlamamış veya ertelenmiş maçta skor girilemez.";

        return null;
    }

    // Stadyum boşsa ev sahibinin stadını yaz
    private async Task FillStadiumAsync(Match match)
    {
        if (string.IsNullOrWhiteSpace(match.Stadium))
            match.Stadium = (await context.Teams.FindAsync(match.HomeTeamId))!.Stadium;
    }

    private Task<ResultMatchDetailDto?> FindDtoAsync(int id) =>
        context.Matches.Where(m => m.Id == id)
            .ProjectTo<ResultMatchDetailDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

    private static object Msg(string message) => new { message };
}