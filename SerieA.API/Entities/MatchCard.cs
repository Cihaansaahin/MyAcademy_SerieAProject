namespace SerieA.API.Entities
{     
    // Bir Macta Gösterilen Kart "MatchCards " Tablosu
    public class MatchCard
    {
        public int Id { get; set; }

        public int MatchId { get; set; }
        public Match Match { get; set; } = null!;

        public int TeamId { get; set; }                  // Kartı gören oyuncunun takımı
        public Team Team { get; set; } = null!;

        public string PlayerName { get; set; } = string.Empty;
        public CardType CardType { get; set; }           // Yellow veya Red (1.1'deki enum)

        public int Minute { get; set; }
        public int? ExtraMinute { get; set; }
    }
}
