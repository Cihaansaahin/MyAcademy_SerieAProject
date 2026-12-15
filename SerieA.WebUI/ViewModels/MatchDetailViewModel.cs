namespace SerieA.WebUI.ViewModels
{
    // Maç detayı: MatchViewModel'in bütün alanları + olay listeleri
    public class MatchDetailViewModel : MatchViewModel
    {
        public List<MatchGoalViewModel> Goals { get; set; } = [];
        public List<MatchCardViewModel> Cards { get; set; } = [];
        public List<SubstitutionViewModel> Substitutions { get; set; } = [];



        
    // Gol kayıtları skorla tutarlı mı? (Sadece ayrıntılı girilmiş maçlarda devre skoru hesaplanabilir)
    public bool GoalsComplete => HasScore && Goals.Count == HomeScore + AwayScore;

    // İlk yarı skoru: 45. dakika ve öncesi (45+2 dahil)
    public int HalfTimeHome => Goals.Count(g => g.TeamId == HomeTeamId && g.Minute <= 45);
    public int HalfTimeAway => Goals.Count(g => g.TeamId == AwayTeamId && g.Minute <= 45);

        // Goller + kartlar + değişiklikler: dakikaya göre tek liste (zaman çizelgesi ve akış şeridi için)
        public List<MatchEventViewModel> Events
        {
            get
            {
                var events = new List<MatchEventViewModel>();

                events.AddRange(Goals.Select(g => new MatchEventViewModel
                {
                    Key = $"ev-goal-{g.Id}",
                    Type = "goal",
                    Css = "goal",
                    IsHome = g.TeamId == HomeTeamId,
                    Minute = g.Minute,
                    ExtraMinute = g.ExtraMinute,
                    Player = g.PlayerName,
                    Detail = g.AssistPlayerName is null ? "Gol" : $"Gol, asist: {g.AssistPlayerName}"
                }));

                events.AddRange(Cards.Select(c => new MatchEventViewModel
                {
                    Key = $"ev-card-{c.Id}",
                    Type = "card",
                    Css = c.CardType == "Red" ? "red" : "yellow",
                    IsHome = c.TeamId == HomeTeamId,
                    Minute = c.Minute,
                    ExtraMinute = c.ExtraMinute,
                    Player = c.PlayerName,
                    Detail = c.CardType == "Red" ? "Kırmızı kart" : "Sarı kart"
                }));

                events.AddRange(Substitutions.Select(s => new MatchEventViewModel
                {
                    Key = $"ev-sub-{s.Id}",
                    Type = "sub",
                    Css = "sub",
                    IsHome = s.TeamId == HomeTeamId,
                    Minute = s.Minute,
                    ExtraMinute = s.ExtraMinute,
                    Player = s.PlayerIn,
                    Detail = s.PlayerOut
                }));

                var ordered = events.OrderBy(e => e.Minute).ThenBy(e => e.ExtraMinute ?? 0).ToList();

                // Her golden sonraki ara skor: 1-0, 2-0, 2-1 ...
                int home = 0, away = 0;
                foreach (var e in ordered.Where(e => e.Type == "goal"))
                {
                    if (e.IsHome) home++; else away++;
                    e.Score = $"{home}-{away}";
                }

                return ordered;
            }
        }
    }
}
