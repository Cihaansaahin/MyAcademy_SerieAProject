namespace SerieA.WebUI.Models;


public class ErrorViewModel
{
    public int StatusCode { get; set; } = 500;
    public string Title { get; set; } = "Bir hata oluştu";
    public string Message { get; set; } = "İsteğiniz tamamlanamadı.";
    public string? Detail { get; set; }        //  asıl hata mesajı
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}