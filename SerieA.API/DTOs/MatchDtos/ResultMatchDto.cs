using SerieA.API.Entities;
namespace SerieA.API.DTOs.MatchDtos
{
    public class ResultMatchDto
    {
        public int Id { get; set; }
        public int Week { get; set; }
        public DateTime MatchDate { get; set; }
        public MatchStatus Status { get; set; }
        public string Stadium { get; set; } = string.Empty;
        public int? HomeScore { get; set; }
        public int? AwayScore { get; set; }

        // Ev sahibi takım (AutoMapper HomeTeam.X -> HomeTeamX )
        public int HomeTeamId { get; set; }
        public string HomeTeamName { get; set; } = string.Empty;
        public string HomeTeamShortName { get; set; } = string.Empty;
        public string? HomeTeamLogoUrl { get; set; }
        public string HomeTeamPrimaryColor { get; set; } = string.Empty;
        public string HomeTeamSecondaryColor { get; set; } = string.Empty;

        // Deplasman takımı
        public int AwayTeamId { get; set; }
        public string AwayTeamName { get; set; } = string.Empty;
        public string AwayTeamShortName { get; set; } = string.Empty;
        public string? AwayTeamLogoUrl { get; set; }
        public string AwayTeamPrimaryColor { get; set; } = string.Empty;
        public string AwayTeamSecondaryColor { get; set; } = string.Empty;
    }
}
