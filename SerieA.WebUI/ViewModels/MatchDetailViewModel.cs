namespace SerieA.WebUI.ViewModels
{
    // Maç detayı: MatchViewModel'in bütün alanları + olay listeleri
    public class MatchDetailViewModel : MatchViewModel
    {
        public List<MatchGoalViewModel> Goals { get; set; } = [];
        public List<MatchCardViewModel> Cards { get; set; } = [];
        public List<SubstitutionViewModel> Substitutions { get; set; } = [];
    }
}
