using Microsoft.AspNetCore.Mvc;
using SerieA.WebUI.ViewModels;

namespace SerieA.WebUI.Controllers;

public class FixturesController(IHttpClientFactory httpClientFactory) : Controller
{
    // GET /Fixtures          -> güncel hafta
    // GET /Fixtures?week=11  -> 11. hafta
    public async Task<IActionResult> Index(int? week)
    {
        var client = httpClientFactory.CreateClient("SerieAApi");

        // 1) Bütün maçlar: hangi haftalar var, tarih aralıkları, güncel hafta
        var all = await client.GetFromJsonAsync<List<MatchViewModel>>("api/matches") ?? [];

        var weeks = all
            .GroupBy(m => m.Week)
            .OrderBy(g => g.Key)
            .Select(g => new WeekOption(g.Key, g.Min(m => m.MatchDate), g.Max(m => m.MatchDate)))
            .ToList();

        // Güncel hafta: içinde biten maç olan en son hafta (hiç yoksa ilk hafta)
        var firstWeek = weeks.Count > 0 ? weeks[0].Week : 1;
        var currentWeek = all.Where(m => m.Status == "Finished")
                             .Select(m => m.Week)
                             .DefaultIfEmpty(firstWeek)
                             .Max();

        // İstenen hafta listede yoksa güncel haftayı aç
        var selected = week is int w && weeks.Any(x => x.Week == w) ? w : currentWeek;

        // 2) Seçili haftanın maçları (case'teki endpoint)
        var matches = await client.GetFromJsonAsync<List<MatchViewModel>>($"api/matches/week/{selected}") ?? [];

        var model = new FixturesViewModel
        {
            Week = selected,
            CurrentWeek = currentWeek,
            TeamCount = all.SelectMany(m => new[] { m.HomeTeamId, m.AwayTeamId }).Distinct().Count(),
            Weeks = weeks,
            Matches = matches.OrderBy(m => m.MatchDate).ThenBy(m => m.Id).ToList()
        };

        return View(model);
    }
}