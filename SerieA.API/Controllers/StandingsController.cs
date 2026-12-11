using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs.StandingDtos;
using SerieA.API.Entities;

namespace SerieA.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StandingsController(SerieADbContext context) : ControllerBase
    {
        // GET /api/standings          -> tüm tamamlanmış maçlara göre
        // GET /api/standings?week=11  -> 11. hafta sonundaki durum
        [HttpGet]
        public async Task<ActionResult<List<ResultStandingDto>>> Get([FromQuery] int? week)
        {
            if (week is < 1 or > 38)
                return BadRequest(new { message = "Hafta 1 ile 38 arasında olmalı." });

            // 1) Her takım için boş bir satır (hiç maç oynamamış takım da tabloda olsun)
            var table = await context.Teams.AsNoTracking()
                .ToDictionaryAsync(t => t.Id, t => new ResultStandingDto
                {
                    TeamId = t.Id,
                    TeamName = t.Name,
                    TeamShortName = t.ShortName,
                    TeamLogoUrl = t.LogoUrl,
                    TeamPrimaryColor = t.PrimaryColor,
                    TeamSecondaryColor = t.SecondaryColor
                });

            // 2) Sadece tamamlanmış maçlar, tarih sırasıyla (form eskiden yeniye dolsun)
            var matches = await context.Matches.AsNoTracking()
                .Where(m => m.Status == MatchStatus.Finished && (week == null || m.Week <= week))
                .OrderBy(m => m.MatchDate)
                .ToListAsync();

            // 3) Her maçı iki takımın satırına işle
            foreach (var m in matches)
            {
                AddResult(table[m.HomeTeamId], m.HomeScore!.Value, m.AwayScore!.Value);
                AddResult(table[m.AwayTeamId], m.AwayScore!.Value, m.HomeScore!.Value);
            }

            // 4) Sırala: Puan > Averaj > Atılan gol (eşitlikte ada göre, sıra her seferinde aynı çıksın)
            var standings = table.Values
                .OrderByDescending(s => s.Points)
                .ThenByDescending(s => s.GoalDifference)
                .ThenByDescending(s => s.GoalsFor)
                .ThenBy(s => s.TeamName)
                .ToList();

            // 5) Sıra numarası ver, formu son 5 maçla sınırla
            for (var i = 0; i < standings.Count; i++)
            {
                standings[i].Position = i + 1;
                standings[i].Form = standings[i].Form.TakeLast(5).ToList();
            }

            return standings;
        }

        // Bir takımın satırına tek maçın sonucunu ekler
        private static void AddResult(ResultStandingDto row, int scored, int conceded)
        {
            row.Played++;
            row.GoalsFor += scored;
            row.GoalsAgainst += conceded;

            if (scored > conceded) { row.Won++; row.Form.Add("G"); }
            else if (scored < conceded) { row.Lost++; row.Form.Add("M"); }
            else { row.Drawn++; row.Form.Add("B"); }
        }
    }
}
