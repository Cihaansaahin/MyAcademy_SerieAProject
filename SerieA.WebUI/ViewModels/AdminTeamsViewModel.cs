namespace SerieA.WebUI.ViewModels;

// Admin > Takım Yönetimi sayfasının bütün verisi
public class AdminTeamsViewModel
{
    public List<TeamViewModel> AllTeams { get; set; } = [];   // Bütün takımlar (lig şeridi sayıları için)
    public List<TeamViewModel> Teams { get; set; } = [];      // Aramaya göre süzülmüş liste (tablo için)
    public string? Query { get; set; }                        // Arama kutusundaki metin
    public TeamFormViewModel Form { get; set; } = new();       // Ekle / düzenle penceresindeki form
}