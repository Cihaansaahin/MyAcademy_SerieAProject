using System.Text.Json;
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

    // POST /Admin/CreateTeam
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTeam(TeamFormViewModel form)
    {
        if (ModelState.IsValid)
        {
            var response = await Api.PostAsJsonAsync("api/teams", form);
            if (response.IsSuccessStatusCode)
                return RedirectWithToast($"{form.Name} eklendi.", nameof(Teams));

            await AddApiErrorsAsync(response);
        }
        return await TeamsWithFormAsync(form);
    }

    // POST /Admin/EditTeam
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditTeam(TeamFormViewModel form)
    {
        if (form.Id is null) return BadRequest();

        if (ModelState.IsValid)
        {
            var response = await Api.PutAsJsonAsync($"api/teams/{form.Id}", form);
            if (response.IsSuccessStatusCode)
                return RedirectWithToast($"{form.Name} güncellendi.", nameof(Teams));

            await AddApiErrorsAsync(response);
        }

        return await TeamsWithFormAsync(form);
    }

    // POST /Admin/DeleteTeam/22
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTeam(int id)
    {
        var response = await Api.DeleteAsync($"api/teams/{id}");
        return response.IsSuccessStatusCode
            ? RedirectWithToast("Takım silindi.", nameof(Teams))
            : RedirectWithToast(await ReadApiMessageAsync(response), nameof(Teams), "error");
    }

    // Takım sayfasının modelini hazırlar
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

    // Hatalı formu, pencere açık olacak şekilde takım sayfasına geri koyar
    private async Task<IActionResult> TeamsWithFormAsync(TeamFormViewModel form)
    {
        var model = await LoadTeamsPageAsync(null);
        model.Form = form;
        return View(nameof(Teams), model);
    }

    // ===================== ORTAK =====================

    // Başarı mesajını bir sonraki sayfaya taşır ve yönlendirir (Post/Redirect/Get)
    private IActionResult RedirectWithToast(string message, string action, string type = "success")
    {
        TempData["Toast"] = message;
        TempData["ToastType"] = type;
        return RedirectToAction(action);
    }

    // API'nin hata cevabını (400 / 404 / 409) ModelState'e Türkçe mesaj olarak ekler
    private async Task AddApiErrorsAsync(HttpResponseMessage response)
    {
        try
        {
            using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            var root = json.RootElement;

            if (root.TryGetProperty("errors", out var errors))           // 400: alan hataları
            {
                foreach (var field in errors.EnumerateObject())
                    foreach (var message in field.Value.EnumerateArray())
                        ModelState.AddModelError(field.Name, message.GetString() ?? "Geçersiz değer.");
                return;
            }

            if (root.TryGetProperty("message", out var msg))              // 404 / 409: genel mesaj
            {
                ModelState.AddModelError(string.Empty, msg.GetString() ?? "İşlem tamamlanamadı.");
                return;
            }
        }
        catch (JsonException)
        {
            // Cevap JSON değilse aşağıdaki genel mesaja düşer
        }

        ModelState.AddModelError(string.Empty, $"İşlem tamamlanamadı (HTTP {(int)response.StatusCode}).");
    }


    // API'nin hata cevabındaki "message" alanını okur (bildirimde göstermek için)
    private static async Task<string> ReadApiMessageAsync(HttpResponseMessage response)
    {
        try
        {
            using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            if (json.RootElement.TryGetProperty("message", out var msg) && msg.GetString() is string text)
                return text;
        }
        catch (JsonException)
        {
            // JSON değilse aşağıdaki genel mesaja düşer
        }
        return $"İşlem tamamlanamadı (HTTP {(int)response.StatusCode}).";
    }
}