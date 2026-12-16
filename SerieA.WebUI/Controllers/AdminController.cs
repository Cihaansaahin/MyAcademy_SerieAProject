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

    // ===================== MAÇLAR =====================

    // Geçerli durum değerleri (API'deki MatchStatus enum'u ile aynı)
    private static readonly string[] Statuses = ["NotStarted", "Live", "Finished", "Postponed"];

    // GET /Admin/Matches?team=inter&week=12&status=Finished
    public async Task<IActionResult> Matches(string? team, int? week, string? status)
        => View(await LoadMatchesPageAsync(team, week, status));

    // POST /Admin/CreateMatch
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMatch(MatchFormViewModel form)
    {
        if (ModelState.IsValid)
        {
            var response = await Api.PostAsJsonAsync("api/matches", ToApiBody(form));
            if (response.IsSuccessStatusCode)
                return RedirectWithToast("Maç eklendi.", nameof(Matches));

            await AddApiErrorsAsync(response);
        }
        return await MatchesWithFormAsync(form);
    }

    // POST /Admin/EditMatch
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditMatch(MatchFormViewModel form)
    {
        if (form.Id is null) return BadRequest();

        if (ModelState.IsValid)
        {
            var response = await Api.PutAsJsonAsync($"api/matches/{form.Id}", ToApiBody(form));
            if (response.IsSuccessStatusCode)
                return RedirectWithToast("Maç güncellendi.", nameof(Matches));

            await AddApiErrorsAsync(response);
        }
        return await MatchesWithFormAsync(form);
    }

    // POST /Admin/DeleteMatch/31
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMatch(int id)
    {
        var response = await Api.DeleteAsync($"api/matches/{id}");
        return response.IsSuccessStatusCode
            ? RedirectWithToast("Maç silindi.", nameof(Matches))
            : RedirectWithToast(await ReadApiMessageAsync(response), nameof(Matches), "error");
    }

    // Formu API'nin beklediği gövdeye çevirir: tarih + saat birleşir, skorsuz durumda skor gönderilmez
    private static object ToApiBody(MatchFormViewModel form)
    {
        var hasScore = form.Status is "Live" or "Finished";
        return new
        {
            form.HomeTeamId,
            form.AwayTeamId,
            form.Week,
            MatchDate = form.Date!.Value.ToDateTime(form.Time!.Value),
            form.Status,
            HomeScore = hasScore ? form.HomeScore : null,
            AwayScore = hasScore ? form.AwayScore : null,
            Stadium = string.IsNullOrWhiteSpace(form.Stadium) ? null : form.Stadium.Trim()
        };
    }

    // Hatalı formu, pencere açık olacak şekilde maç sayfasına geri koyar
    private async Task<IActionResult> MatchesWithFormAsync(MatchFormViewModel form)
    {
        var model = await LoadMatchesPageAsync(null, null, null);
        model.Form = form;
        return View(nameof(Matches), model);
    }

    // Maç sayfasının modelini hazırlar
    private async Task<AdminMatchesViewModel> LoadMatchesPageAsync(string? team, int? week, string? status)
    {
        // Filtreleri API adresine çevir: api/matches?week=12&status=Finished&team=inter
        var filters = new List<string>();
        if (week is not null) filters.Add($"week={week}");
        if (status is not null && Statuses.Contains(status)) filters.Add($"status={status}");
        if (!string.IsNullOrWhiteSpace(team)) filters.Add($"team={Uri.EscapeDataString(team.Trim())}");

        var all = await Api.GetFromJsonAsync<List<MatchViewModel>>("api/matches") ?? [];
        var matches = filters.Count == 0
            ? all
            : await Api.GetFromJsonAsync<List<MatchViewModel>>("api/matches?" + string.Join("&", filters)) ?? [];
        var teams = await Api.GetFromJsonAsync<List<TeamViewModel>>("api/teams") ?? [];

        return new AdminMatchesViewModel
        {
            Matches = matches,
            TotalCount = all.Count,
            Weeks = all.Select(m => m.Week).Distinct().Order().ToList(),
            Teams = teams,
            Team = team,
            Week = week,
            Status = status
        };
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