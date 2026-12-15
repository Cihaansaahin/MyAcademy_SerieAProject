namespace SerieA.WebUI.ViewModels
{
    public class MatchViewModel
    {
        public int Id { get; set; }
        public int Week { get; set; }
        public DateTime MatchDate { get; set; }
        public string Status { get; set; } = string.Empty; // "NotStarted" | "Live" | "Finished" | "Postponed"
        public string Stadium { get; set; } = string.Empty;
        public int? HomeScore { get; set; }
        public int? AwayScore { get; set; }

        // Ev sahibi takım
        public int HomeTeamId { get; set; }
        public string HomeTeamName { get; set; } = string.Empty;
        public string HomeTeamShortName { get; set; } = string.Empty;
        public string? HomeTeamLogoUrl { get; set; }
        public string HomeTeamPrimaryColor { get; set; } = string.Empty;
        public string HomeTeamSecondaryColor { get; set; } = string.Empty;

        // Deplasman takımı
        public int AwayTeamId { get; set; }
        public string AwayTeamName { get; set; } = string.Empty;
        public string AwayTeamShortName { get; set; } = string.Empty;
        public string? AwayTeamLogoUrl { get; set; }
        public string AwayTeamPrimaryColor { get; set; } = string.Empty;
        public string AwayTeamSecondaryColor { get; set; } = string.Empty;


        // Durumun Türkçe karşılığı (tek yerden yönetilir)
        public string StatusText => Status switch
        {
            "NotStarted" => "Başlamadı",
            "Live" => "Canlı",
            "Finished" => "Maç bitti",
            "Postponed" => "Ertelendi",
            _ => Status
        };

        // Skor gösterilir mi? Sadece biten / canlı maçta ve skor varsa
        public bool HasScore => Status is "Finished" or "Live" && HomeScore is not null && AwayScore is not null;
    }
}
