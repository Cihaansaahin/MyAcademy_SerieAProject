using SerieA.API.Entities;
using System.ComponentModel.DataAnnotations;

namespace SerieA.API.DTOs.MatchDtos
{
    public class CreateMatchDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Ev sahibi takım seçilmelidir.")]
        public int HomeTeamId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Deplasman takımı seçilmelidir.")]
        public int AwayTeamId { get; set; }

        [Range(1, 38, ErrorMessage = "Hafta 1 ile 38 arasında olmalı.")]
        public int Week { get; set; }

        [Required(ErrorMessage = "Maç tarihi ve saati zorunludur.")]
        public DateTime? MatchDate { get; set; }

        [EnumDataType(typeof(MatchStatus), ErrorMessage = "Geçersiz maç durumu.")]
        public MatchStatus Status { get; set; } = MatchStatus.NotStarted;

        [Range(0, 20, ErrorMessage = "Ev sahibi skoru 0 ile 20 arasında olmalı.")]
        public int? HomeScore { get; set; }

        [Range(0, 20, ErrorMessage = "Deplasman skoru 0 ile 20 arasında olmalı.")]
        public int? AwayScore { get; set; }

        [StringLength(100, ErrorMessage = "Stadyum en fazla 100 karakter olabilir.")]
        public string? Stadium { get; set; }   // Boş bırakılırsa ev sahibinin stadı kullanılır (5.5)
    }
}
