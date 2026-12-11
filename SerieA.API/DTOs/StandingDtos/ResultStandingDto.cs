namespace SerieA.API.DTOs.StandingDtos
{
    public class ResultStandingDto
    {
        public int Position { get; set; }

        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string TeamShortName { get; set; } = string.Empty;
        public string? TeamLogoUrl { get; set; }
        public string TeamPrimaryColor { get; set; } = string.Empty;
        public string TeamSecondaryColor { get; set; } = string.Empty;

        public int Played { get; set; }        // O
        public int Won { get; set; }           // G
        public int Drawn { get; set; }         // B
        public int Lost { get; set; }          // M
        public int GoalsFor { get; set; }      // AG
        public int GoalsAgainst { get; set; }  // YG

        public int GoalDifference => GoalsFor - GoalsAgainst;   // AV
        public int Points => Won * 3 + Drawn;                    // Puan

        // Son 5 maç, eskiden yeniye: "G" galibiyet, "B" beraberlik, "M" mağlubiyet
        public List<string> Form { get; set; } = new();
    }
}
