namespace SerieA.WebUI.ViewModels
{
    public class MatchGoalViewModel
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string PlayerName { get; set; } = string.Empty;
        public string? AssistPlayerName { get; set; }
        public int Minute { get; set; }
        public int? ExtraMinute { get; set; }
        public string MinuteText => ExtraMinute is int extra ? $"{Minute}+{extra}'" : $"{Minute}'";
    }
}
