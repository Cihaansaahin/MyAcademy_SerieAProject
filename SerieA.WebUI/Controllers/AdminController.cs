using Microsoft.AspNetCore.Mvc;
using SerieA.WebUI.ViewModels;

namespace SerieA.WebUI.Controllers;

public class AdminController(IHttpClientFactory httpClientFactory) : Controller
{
    // Her kullanımda API istemcisini verir
    private HttpClient Api => httpClientFactory.CreateClient("SerieAApi");

    // GET /Admin  →  Maç Yönetimi'ne yönlendir
    public IActionResult Index() => RedirectToAction("Matches");

    // ===================== TAKIMLAR =====================

    // GET /Admin/Teams?q=mil
    public async Task<IActionResult> Teams(string? q)
        => View(await LoadTeamsPageAsync(q));

    // Takım sayfasının modelini hazırlar (POST hatalarında da tekrar kullanılacak)
    private async Task<AdminTeamsViewModel> LoadTeamsPageAsync(string? q)
    {
        var all = await Api.GetFromJsonAsync<List<TeamViewModel>>("api/teams") ?? [];

        var teams = string.IsNullOrWhiteSpace(q)
            ? all
            : all.Where(t => new[] { t.Name, t.ShortName, t.City, t.Stadium }
                     .Any(v => v.Contains(q.Trim(), StringComparison.OrdinalIgnoreCase)))
                 .ToList();

        return new AdminTeamsViewModel { AllTeams = all, Teams = teams, Query = q };
    }
}