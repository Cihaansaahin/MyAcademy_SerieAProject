namespace SerieA.WebUI.ViewModels;

// Admin > Maç Yönetimi sayfasının bütün verisi
public class AdminMatchesViewModel
{
    public List<MatchViewModel> Matches { get; set; } = [];   
    public int TotalCount { get; set; }                       
    public List<int> Weeks { get; set; } = [];           
    public List<TeamViewModel> Teams { get; set; } = [];      

    // Filtre kutularının o anki değerleri
    public string? Team { get; set; }
    public int? Week { get; set; }
    public string? Status { get; set; }
    public MatchFormViewModel Form { get; set; } = new();     // Ekle / düzenle penceresindeki form
}