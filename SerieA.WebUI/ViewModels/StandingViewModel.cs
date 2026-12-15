namespace SerieA.WebUI.ViewModels
{
    // API'deki ResultStandingDto'nun WebUI karşılığı.
    // Alan adları JSON'daki adlarla aynı olmalı ("teamName" -> TeamName).
    public class StandingViewModel
    {
        public int Position { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string TeamShortName { get; set; } = string.Empty;
        public string? TeamLogoUrl { get; set; }
        public string TeamPrimaryColor { get; set; } = string.Empty;
        public string TeamSecondaryColor { get; set; } = string.Empty;
        public int Played { get; set; }
        public int Won { get; set; }
        public int Drawn { get; set; }
        public int Lost { get; set; }
        public int GoalsFor { get; set; }
        public int GoalsAgainst { get; set; }
        public int GoalDifference { get; set; }
        public int Points { get; set; }
        public List<string> Form { get; set; } = [];
    }
}
