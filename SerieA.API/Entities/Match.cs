namespace SerieA.API.Entities
{
    public class Match
    {
        public int Id { get; set; }

        // Ev sahibi takım: sayı (FK) + nesne (navigation)
        public int HomeTeamId { get; set; }
        public Team HomeTeam { get; set; } = null!;

        // Deplasman takımı
        public int AwayTeamId { get; set; }
        public Team AwayTeam { get; set; } = null!;

        public int Week { get; set; }                  // Hafta: 1-38
        public DateTime MatchDate { get; set; }        // Tarih ve saat birlikte

        public int? HomeScore { get; set; }            // Oynanmadıysa null
        public int? AwayScore { get; set; }

        public MatchStatus Status { get; set; } = MatchStatus.NotStarted;
        public string Stadium { get; set; } = string.Empty;   // Genelde ev sahibinin stadı


        // Bu maçın olayları (bire-çok ilişkinin "çok" tarafı)
        public List<MatchGoal> Goals { get; set; } = new();
        public List<MatchCard> Cards { get; set; } = new();
        public List<Substitution> Substitutions { get; set; } = new();
    }
}
