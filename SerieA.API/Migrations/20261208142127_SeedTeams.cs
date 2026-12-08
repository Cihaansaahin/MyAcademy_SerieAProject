using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SerieA.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedTeams : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Teams",
                columns: new[] { "Id", "City", "LogoUrl", "Name", "PrimaryColor", "SecondaryColor", "ShortName", "Stadium" },
                values: new object[,]
                {
                    { 1, "Bergamo", null, "Atalanta", "#1E6FB8", "#111111", "ATA", "Gewiss Stadium" },
                    { 2, "Bologna", null, "Bologna", "#1A2F5A", "#A21C26", "BOL", "Stadio Renato Dall'Ara" },
                    { 3, "Cagliari", null, "Cagliari", "#A5162B", "#0E2A56", "CAG", "Unipol Domus" },
                    { 4, "Como", null, "Como", "#0B3E91", "#FFFFFF", "COM", "Stadio Giuseppe Sinigaglia" },
                    { 5, "Firenze", null, "Fiorentina", "#5B2A86", "#FFFFFF", "FIO", "Stadio Artemio Franchi" },
                    { 6, "Frosinone", null, "Frosinone", "#1C4E9A", "#FFD200", "FRO", "Stadio Benito Stirpe" },
                    { 7, "Genova", null, "Genoa", "#A2172E", "#002B5C", "GEN", "Stadio Luigi Ferraris" },
                    { 8, "Milano", null, "Inter", "#0A4FA8", "#101418", "INT", "San Siro" },
                    { 9, "Torino", null, "Juventus", "#16181D", "#E8E8E8", "JUV", "Allianz Stadium" },
                    { 10, "Roma", null, "Lazio", "#8FD3F4", "#FFFFFF", "LAZ", "Stadio Olimpico" },
                    { 11, "Lecce", null, "Lecce", "#F6D000", "#D21F26", "LEC", "Stadio Via del Mare" },
                    { 12, "Milano", null, "Milan", "#C8141E", "#111111", "MIL", "San Siro" },
                    { 13, "Monza", null, "Monza", "#D2122E", "#FFFFFF", "MON", "U-Power Stadium" },
                    { 14, "Napoli", null, "Napoli", "#1E9BD7", "#0C3C78", "NAP", "Stadio Diego Armando Maradona" },
                    { 15, "Parma", null, "Parma", "#FFD200", "#1D3E8A", "PAR", "Stadio Ennio Tardini" },
                    { 16, "Roma", null, "Roma", "#8E1F2F", "#F0B323", "ROM", "Stadio Olimpico" },
                    { 17, "Reggio Emilia", null, "Sassuolo", "#00A651", "#111111", "SAS", "Mapei Stadium" },
                    { 18, "Torino", null, "Torino", "#7E1B1B", "#E9D9B0", "TOR", "Stadio Olimpico Grande Torino" },
                    { 19, "Udine", null, "Udinese", "#26282C", "#FFFFFF", "UDI", "Bluenergy Stadium" },
                    { 20, "Venezia", null, "Venezia", "#141414", "#F06A1A", "VEN", "Stadio Pier Luigi Penzo" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 20);
        }
    }
}
