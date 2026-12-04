namespace SerieA.API.Entities
{
    // Oyuncu Değişikliği "Substitutions" Tablosu.
    public class Substitution
    {
        public int Id { get; set; }

        public int MatchId { get; set; }
        public Match Match { get; set; } = null!;

        public int TeamId { get; set; }
        public Team Team { get; set; } = null!;

        public string PlayerIn { get; set; } = string.Empty;    // Oyuna giren
        public string PlayerOut { get; set; } = string.Empty;   // Oyundan çıkan

        public int Minute { get; set; }
        public int? ExtraMinute { get; set; }
    }
}
