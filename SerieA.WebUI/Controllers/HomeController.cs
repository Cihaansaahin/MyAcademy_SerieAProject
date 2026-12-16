using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SerieA.WebUI.Models;

namespace SerieA.WebUI.Controllers;

public class HomeController(IWebHostEnvironment env) : Controller
{
    // GET /Home/Error          → exception sonrası (UseExceptionHandler)
    // GET /Home/Error?code=404 → içeriksiz hata kodu sonrası (UseStatusCodePagesWithReExecute)
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? code)
    {
        var exception = HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error;

        var model = exception switch
        {
            // API'ye hiç bağlanılamadı (kapalı) ya da cevap süresi doldu
            HttpRequestException { StatusCode: null } or TaskCanceledException => new ErrorViewModel
            {
                StatusCode = 503,
                Title = "Veri sunucusuna ulaşılamıyor",
                Message = "SerieA API şu anda yanıt vermiyor. API projesinin çalıştığından emin olup sayfayı yenileyin."
            },
            // Başka bir exception
            not null => new ErrorViewModel
            {
                StatusCode = 500,
                Title = "Beklenmeyen bir hata oluştu",
                Message = "İsteğiniz işlenirken bir sorun çıktı. Lütfen tekrar deneyin."
            },
            // Exception yok, sadece hata kodu var
            null when code == 404 => new ErrorViewModel
            {
                StatusCode = 404,
                Title = "Sayfa bulunamadı",
                Message = "Aradığınız sayfa ya da kayıt mevcut değil."
            },
            _ => new ErrorViewModel { StatusCode = code ?? 500 }
        };

        model.RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        model.Detail = env.IsDevelopment() ? exception?.Message : null;

        Response.StatusCode = model.StatusCode;
        return View(model);
    }
}