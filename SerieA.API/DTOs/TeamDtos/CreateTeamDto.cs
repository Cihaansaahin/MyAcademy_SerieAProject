using System.ComponentModel.DataAnnotations;

namespace SerieA.API.DTOs.TeamDtos
{
    public class CreateTeamDto
    {
        [Required(ErrorMessage = "Takım adı zorunludur."), StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kısa ad zorunludur."), StringLength(5, MinimumLength = 2)]
        public string ShortName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şehir zorunludur."), StringLength(50)]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Stadyum zorunludur."), StringLength(100)]
        public string Stadium { get; set; } = string.Empty;

        [StringLength(300)]
        public string? LogoUrl { get; set; }

        [RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Renk #RRGGBB biçiminde olmalı.")]
        public string PrimaryColor { get; set; } = "#000000";

        [RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Renk #RRGGBB biçiminde olmalı.")]
        public string SecondaryColor { get; set; } = "#FFFFFF";


    }
}
