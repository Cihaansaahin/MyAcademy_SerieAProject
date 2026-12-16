using System.ComponentModel.DataAnnotations;

namespace SerieA.WebUI.ViewModels;

// Maç ekleme / düzenleme formu (kurallar API'deki CreateMatchDto ile aynı; tarih ve saat ayrı kutularda)
public class MatchFormViewModel
{
    public int? Id { get; set; }   // null → yeni maç, dolu → düzenleme

    [Required(ErrorMessage = "Hafta seçilmelidir.")]
    [Range(1, 38, ErrorMessage = "Hafta 1 ile 38 arasında olmalı.")]
    public int? Week { get; set; }

    [Required(ErrorMessage = "Ev sahibi takım seçilmelidir.")]
    public int? HomeTeamId { get; set; }

    [Required(ErrorMessage = "Deplasman takımı seçilmelidir.")]
    public int? AwayTeamId { get; set; }

    [Required(ErrorMessage = "Maç tarihi zorunludur.")]
    public DateOnly? Date { get; set; }

    [Required(ErrorMessage = "Maç saati zorunludur.")]
    public TimeOnly? Time { get; set; }

    public string Status { get; set; } = "NotStarted";   // "NotStarted" | "Live" | "Finished" | "Postponed"

    [StringLength(100, ErrorMessage = "Stadyum en fazla 100 karakter olabilir.")]
    public string? Stadium { get; set; }                 // Boşsa API ev sahibinin stadyumunu yazar

    [Range(0, 20, ErrorMessage = "Ev sahibi skoru 0 ile 20 arasında olmalı.")]
    public int? HomeScore { get; set; }

    [Range(0, 20, ErrorMessage = "Deplasman skoru 0 ile 20 arasında olmalı.")]
    public int? AwayScore { get; set; }
}