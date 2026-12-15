using System.Net;
using Microsoft.AspNetCore.Mvc;
using SerieA.WebUI.ViewModels;

namespace SerieA.WebUI.Controllers;

public class MatchController(IHttpClientFactory httpClientFactory) : Controller
{
    // GET /Match/Detail/13
    public async Task<IActionResult> Detail(int id)
    {
        var client = httpClientFactory.CreateClient("SerieAApi");

        var response = await client.GetAsync($"api/matches/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
            return NotFound();

        response.EnsureSuccessStatusCode();

        var match = await response.Content.ReadFromJsonAsync<MatchDetailViewModel>();
        return match is null ? NotFound() : View(match);
    }
}