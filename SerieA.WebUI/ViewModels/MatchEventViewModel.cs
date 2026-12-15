namespace SerieA.WebUI.ViewModels;

// Zaman çizelgesi ve akış şeridindeki tek olay (gol, kart ya da değişiklik)
public class MatchEventViewModel
{
    public string Key { get; set; } = string.Empty;      // HTML id: "ev-goal-5"
    public string Type { get; set; } = string.Empty;     // Filtre türü: "goal" | "card" | "sub"
    public string Css { get; set; } = string.Empty;      // Görünüm: "goal" | "yellow" | "red" | "sub"
    public bool IsHome { get; set; }                     // Ev sahibi mi, deplasman mı?
    public int Minute { get; set; }
    public int? ExtraMinute { get; set; }
    public string Player { get; set; } = string.Empty;   // Gol atan / kart gören / oyuna giren
    public string Detail { get; set; } = string.Empty;   // "Gol, asist: X" / "Sarı kart" / oyundan çıkan
    public string? Score { get; set; }                   // Sadece gollerde: golden sonraki skor "1-0"

    public string MinuteText => ExtraMinute is int extra ? $"{Minute}+{extra}'" : $"{Minute}'";
}