namespace SerieA.WebUI.ViewModels;

// Fikstür sayfasının bütün verisi (tek model olarak View'a gider)
public class FixturesViewModel
{
    public int Week { get; set; }                               // Ekranda açık olan hafta
    public int CurrentWeek { get; set; }                        // "Güncel" etiketi alacak hafta
    public int TeamCount { get; set; }                          // Hero'daki takım sayısı
    public List<WeekOption> Weeks { get; set; } = [];           // Hafta seçicideki butonlar
    public List<MatchViewModel> Matches { get; set; } = [];     // Seçili haftanın maçları

    public MatchViewModel? FeaturedMatch { get; set; }          // Haftanın öne çıkan maçı
}

// Hafta seçicideki tek buton: hafta numarası ve tarih aralığı
public record WeekOption(int Week, DateTime Start, DateTime End);