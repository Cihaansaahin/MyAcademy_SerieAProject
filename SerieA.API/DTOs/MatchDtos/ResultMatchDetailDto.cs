using SerieA.API.DTOs.MatchCardDtos;
using SerieA.API.DTOs.MatchGoalDtos;
using SerieA.API.DTOs.SubstitutionDtos;

namespace SerieA.API.DTOs.MatchDtos;

// Maç detayı: ResultMatchDto'nun bütün alanları + olay listeleri
public class ResultMatchDetailDto : ResultMatchDto
{
    public List<ResultMatchGoalDto> Goals { get; set; } = new();
    public List<ResultMatchCardDto> Cards { get; set; } = new();
    public List<ResultSubstitutionDto> Substitutions { get; set; } = new();
}