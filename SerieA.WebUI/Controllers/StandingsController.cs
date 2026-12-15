using Microsoft.AspNetCore.Mvc;
using SerieA.WebUI.ViewModels;

namespace SerieA.WebUI.Controllers
{
    public class StandingsController(IHttpClientFactory httpClientFactory) : Controller
    { // GET /Standings          -> güncel puan durumu
      // GET /Standings?week=11  -> 11. hafta sonundaki durum
        public async Task<IActionResult> Index(int? week)
        {
            var client = httpClientFactory.CreateClient("SerieAApi");
            var url = week is null ? "api/standings" : $"api/standings?week={week}";

            var standings = await client.GetFromJsonAsync<List<StandingViewModel>>(url) ?? [];

            return View(standings);
        }
    }
}
