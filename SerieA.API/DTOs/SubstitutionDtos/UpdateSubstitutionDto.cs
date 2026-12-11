using System.ComponentModel.DataAnnotations;

namespace SerieA.API.DTOs.SubstitutionDtos
{
    public class UpdateSubstitutionDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Maç seçilmelidir.")]
        public int MatchId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Takım seçilmelidir.")]
        public int TeamId { get; set; }

        [Required(ErrorMessage = "Oyuna giren oyuncu zorunludur.")]
        [StringLength(100, ErrorMessage = "Oyuncu adı en fazla 100 karakter olabilir.")]
        public string PlayerIn { get; set; } = string.Empty;

        [Required(ErrorMessage = "Oyundan çıkan oyuncu zorunludur.")]
        [StringLength(100, ErrorMessage = "Oyuncu adı en fazla 100 karakter olabilir.")]
        public string PlayerOut { get; set; } = string.Empty;

        [Range(1, 90, ErrorMessage = "Dakika 1 ile 90 arasında olmalı.")]
        public int Minute { get; set; }

        [Range(1, 15, ErrorMessage = "Uzatma dakikası 1 ile 15 arasında olmalı.")]
        public int? ExtraMinute { get; set; }
    }
}
