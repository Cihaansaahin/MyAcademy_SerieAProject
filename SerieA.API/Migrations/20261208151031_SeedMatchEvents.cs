using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SerieA.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedMatchEvents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MatchCards",
                columns: new[] { "Id", "CardType", "ExtraMinute", "MatchId", "Minute", "PlayerName", "TeamId" },
                values: new object[,]
                {
                    { 1, 0, null, 13, 27, "Paulo Dybala", 16 },
                    { 2, 0, null, 13, 54, "Bryan Cristante", 16 },
                    { 3, 0, null, 13, 67, "Fikayo Tomori", 12 },
                    { 4, 0, null, 13, 74, "Gianluca Mancini", 16 },
                    { 5, 0, null, 13, 83, "Theo Hernández", 12 },
                    { 6, 1, 2, 13, 90, "Diego Llorente", 16 },
                    { 7, 0, null, 2, 34, "Gianluca Mancini", 16 },
                    { 8, 0, null, 2, 58, "Nicolò Barella", 8 },
                    { 9, 0, null, 2, 80, "Bryan Cristante", 16 },
                    { 10, 0, null, 14, 30, "Luca Ranieri", 5 },
                    { 11, 0, null, 14, 61, "Alessandro Bastoni", 8 },
                    { 12, 0, null, 14, 88, "Rolando Mandragora", 5 }
                });

            migrationBuilder.InsertData(
                table: "MatchGoals",
                columns: new[] { "Id", "AssistPlayerName", "ExtraMinute", "MatchId", "Minute", "PlayerName", "TeamId" },
                values: new object[,]
                {
                    { 1, "Theo Hernández", null, 13, 14, "Rafael Leão", 12 },
                    { 2, "Rafael Leão", null, 13, 41, "Olivier Giroud", 12 },
                    { 3, "Lorenzo Pellegrini", null, 13, 72, "Tammy Abraham", 16 },
                    { 4, "Nicolò Barella", null, 2, 23, "Lautaro Martínez", 8 },
                    { 5, "Lorenzo Pellegrini", null, 2, 51, "Paulo Dybala", 16 },
                    { 6, "Federico Dimarco", null, 2, 67, "Marcus Thuram", 8 },
                    { 7, "Hakan Çalhanoğlu", null, 14, 9, "Lautaro Martínez", 8 },
                    { 8, "Albert Gudmundsson", null, 14, 55, "Moise Kean", 5 },
                    { 9, null, 1, 14, 90, "Hakan Çalhanoğlu", 8 }
                });

            migrationBuilder.InsertData(
                table: "Substitutions",
                columns: new[] { "Id", "ExtraMinute", "MatchId", "Minute", "PlayerIn", "PlayerOut", "TeamId" },
                values: new object[,]
                {
                    { 1, null, 13, 58, "Lorenzo Pellegrini", "Stephan El Shaarawy", 16 },
                    { 2, null, 13, 64, "Christian Pulisic", "Samuel Chukwueze", 12 },
                    { 3, null, 13, 78, "Yunus Musah", "Ruben Loftus-Cheek", 12 },
                    { 4, null, 13, 79, "Andrea Belotti", "Tammy Abraham", 16 },
                    { 5, null, 13, 88, "Noah Okafor", "Rafael Leão", 12 },
                    { 6, null, 2, 62, "Andrea Belotti", "Tammy Abraham", 16 },
                    { 7, null, 2, 70, "Davide Frattesi", "Henrikh Mkhitaryan", 8 },
                    { 8, null, 2, 85, "Marko Arnautović", "Marcus Thuram", 8 },
                    { 9, null, 14, 70, "Lucas Beltrán", "Albert Gudmundsson", 5 },
                    { 10, null, 14, 75, "Davide Frattesi", "Nicolò Barella", 8 },
                    { 11, null, 14, 80, "Mehdi Taremi", "Marcus Thuram", 8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MatchCards",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MatchCards",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MatchCards",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MatchCards",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "MatchCards",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "MatchCards",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "MatchCards",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "MatchCards",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "MatchCards",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "MatchCards",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "MatchCards",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "MatchCards",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "MatchGoals",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MatchGoals",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MatchGoals",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MatchGoals",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "MatchGoals",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "MatchGoals",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "MatchGoals",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "MatchGoals",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "MatchGoals",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Substitutions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Substitutions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Substitutions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Substitutions",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Substitutions",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Substitutions",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Substitutions",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Substitutions",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Substitutions",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Substitutions",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Substitutions",
                keyColumn: "Id",
                keyValue: 11);
        }
    }
}
