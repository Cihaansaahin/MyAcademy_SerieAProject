namespace SerieA.API.Entities
{    //Bir Macta Atılan Gol. "MatchGoals"  Tablosu
    public class MatchGoal
    {
        public int Id { get; set; }

        public int MatchId { get; set; }                 // Hangi maç
        public Match Match { get; set; } = null!;

        public int TeamId { get; set; }                  // Golü atan takım
        public Team Team { get; set; } = null!;

        public string PlayerName { get; set; } = string.Empty;   // Golü atan oyuncu
        public string? AssistPlayerName { get; set; }            // Asist yapan, olmayabilir

        public int Minute { get; set; }                  // 41
        public int? ExtraMinute { get; set; }            // 90+2 için 2, yoksa null
    }
}
