using System.ComponentModel.DataAnnotations.Schema;  // [InverseProperty] buradan gelir
namespace SerieA.API.Entities
{
    // Bir futbol takımı. Veritabanında "Teams" tablosuna karşılık gelir.
    public class Team
    {
        public int Id { get; set; }                              // Birincil anahtar (otomatik artar)

        public string Name { get; set; } = string.Empty;         // Inter, Milan...
        public string ShortName { get; set; } = string.Empty;    // INT, MIL (tasarımdaki rozet)
        public string City { get; set; } = string.Empty;         // Milano
        public string Stadium { get; set; } = string.Empty;      // San Siro
        public string? LogoUrl { get; set; }                     // Logo adresi, boş olabilir

        public string PrimaryColor { get; set; } = "#000000";    // Ana kulüp rengi
        public string SecondaryColor { get; set; } = "#FFFFFF";  // İkinci kulüp rengi


        // Takımın ev sahibi olduğu maçlar  ->  Match.HomeTeam ile eşleşir
        [InverseProperty(nameof(Match.HomeTeam))]
        public List<Match> HomeMatches { get; set; } = new();

        // Takımın deplasmanda olduğu maçlar  ->  Match.AwayTeam ile eşleşir
        [InverseProperty(nameof(Match.AwayTeam))]
        public List<Match> AwayMatches { get; set; } = new();
    }
}
