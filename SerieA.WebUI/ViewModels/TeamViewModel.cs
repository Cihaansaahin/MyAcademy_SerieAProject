using System.ComponentModel.DataAnnotations;

namespace SerieA.WebUI.ViewModels;

// Takım ekleme / düzenleme formu (kurallar API'deki CreateTeamDto ile aynı)
public class TeamFormViewModel
{
    public int? Id { get; set; }   // null → yeni takım, dolu → düzenleme

    [Required(ErrorMessage = "Takım adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Takım adı en fazla 50 karakter olabilir.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kısa ad zorunludur.")]
    [StringLength(5, MinimumLength = 2, ErrorMessage = "Kısa ad 2 ile 5 karakter arasında olmalı.")]
    public string ShortName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şehir zorunludur.")]
    [StringLength(50, ErrorMessage = "Şehir en fazla 50 karakter olabilir.")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Stadyum zorunludur.")]
    [StringLength(100, ErrorMessage = "Stadyum en fazla 100 karakter olabilir.")]
    public string Stadium { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Logo adresi en fazla 300 karakter olabilir.")]
    public string? LogoUrl { get; set; }

    [Required(ErrorMessage = "Ana renk zorunludur.")]
    [RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Ana renk #RRGGBB biçiminde olmalı.")]
    public string PrimaryColor { get; set; } = "#1E5BD8";

    [Required(ErrorMessage = "İkinci renk zorunludur.")]
    [RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "İkinci renk #RRGGBB biçiminde olmalı.")]
    public string SecondaryColor { get; set; } = "#FFFFFF";
}