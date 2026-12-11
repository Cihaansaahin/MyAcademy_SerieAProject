using System.ComponentModel.DataAnnotations;

namespace SerieA.API.DTOs.MatchGoalDtos
{
    public class CreateMatchGoalDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Maç seçilmelidir.")]
        public int MatchId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Takım seçilmelidir.")]
        public int TeamId { get; set; }

        [Required(ErrorMessage = "Golü atan oyuncu zorunludur.")]
        [StringLength(100, ErrorMessage = "Oyuncu adı en fazla 100 karakter olabilir.")]
        public string PlayerName { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Asist yapan oyuncu adı en fazla 100 karakter olabilir.")]
        public string? AssistPlayerName { get; set; }

        [Range(1, 90, ErrorMessage = "Dakika 1 ile 90 arasında olmalı.")]
        public int Minute { get; set; }

        [Range(1, 15, ErrorMessage = "Uzatma dakikası 1 ile 15 arasında olmalı.")]
        public int? ExtraMinute { get; set; }

    }
}
