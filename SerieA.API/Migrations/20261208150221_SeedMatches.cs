using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SerieA.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedMatches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Matches",
                columns: new[] { "Id", "AwayScore", "AwayTeamId", "HomeScore", "HomeTeamId", "MatchDate", "Stadium", "Status", "Week" },
                values: new object[,]
                {
                    { 1, 1, 10, 1, 18, new DateTime(2026, 10, 31, 15, 0, 0, 0, DateTimeKind.Unspecified), "Stadio Olimpico Grande Torino", 2, 11 },
                    { 2, 2, 8, 1, 16, new DateTime(2026, 10, 31, 18, 0, 0, 0, DateTimeKind.Unspecified), "Stadio Olimpico", 2, 11 },
                    { 3, 0, 1, 2, 14, new DateTime(2026, 10, 31, 20, 45, 0, 0, DateTimeKind.Unspecified), "Stadio Diego Armando Maradona", 2, 11 },
                    { 4, 2, 9, 0, 5, new DateTime(2026, 11, 1, 12, 30, 0, 0, DateTimeKind.Unspecified), "Stadio Artemio Franchi", 2, 11 },
                    { 5, 3, 12, 1, 2, new DateTime(2026, 11, 1, 15, 0, 0, 0, DateTimeKind.Unspecified), "Stadio Renato Dall'Ara", 2, 11 },
                    { 6, 1, 4, 0, 7, new DateTime(2026, 11, 1, 15, 0, 0, 0, DateTimeKind.Unspecified), "Stadio Luigi Ferraris", 2, 11 },
                    { 7, 2, 19, 2, 15, new DateTime(2026, 11, 1, 18, 0, 0, 0, DateTimeKind.Unspecified), "Stadio Ennio Tardini", 2, 11 },
                    { 8, 0, 11, 1, 3, new DateTime(2026, 11, 1, 20, 45, 0, 0, DateTimeKind.Unspecified), "Unipol Domus", 2, 11 },
                    { 9, 1, 6, 1, 13, new DateTime(2026, 11, 2, 18, 30, 0, 0, DateTimeKind.Unspecified), "U-Power Stadium", 2, 11 },
                    { 10, 2, 17, 1, 20, new DateTime(2026, 11, 2, 20, 45, 0, 0, DateTimeKind.Unspecified), "Stadio Pier Luigi Penzo", 2, 11 },
                    { 11, 1, 10, 3, 1, new DateTime(2026, 11, 7, 15, 0, 0, 0, DateTimeKind.Unspecified), "Gewiss Stadium", 2, 12 },
                    { 12, 1, 14, 1, 9, new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified), "Allianz Stadium", 2, 12 },
                    { 13, 1, 16, 2, 12, new DateTime(2026, 11, 7, 20, 45, 0, 0, DateTimeKind.Unspecified), "San Siro", 2, 12 },
                    { 14, 1, 5, 2, 8, new DateTime(2026, 11, 8, 12, 30, 0, 0, DateTimeKind.Unspecified), "San Siro", 2, 12 },
                    { 15, 0, 2, 1, 18, new DateTime(2026, 11, 8, 15, 0, 0, 0, DateTimeKind.Unspecified), "Stadio Olimpico Grande Torino", 2, 12 },
                    { 16, 0, 15, 2, 4, new DateTime(2026, 11, 8, 15, 0, 0, 0, DateTimeKind.Unspecified), "Stadio Giuseppe Sinigaglia", 2, 12 },
                    { 17, 1, 7, 1, 19, new DateTime(2026, 11, 8, 20, 45, 0, 0, DateTimeKind.Unspecified), "Bluenergy Stadium", 2, 12 },
                    { 18, 1, 3, 0, 17, new DateTime(2026, 11, 9, 18, 30, 0, 0, DateTimeKind.Unspecified), "Mapei Stadium", 2, 12 },
                    { 19, null, 13, null, 11, new DateTime(2026, 11, 9, 20, 45, 0, 0, DateTimeKind.Unspecified), "Stadio Via del Mare", 3, 12 },
                    { 20, 1, 20, 2, 6, new DateTime(2026, 11, 9, 20, 45, 0, 0, DateTimeKind.Unspecified), "Stadio Benito Stirpe", 2, 12 },
                    { 21, null, 4, null, 16, new DateTime(2026, 11, 14, 15, 0, 0, 0, DateTimeKind.Unspecified), "Stadio Olimpico", 0, 13 },
                    { 22, null, 12, null, 14, new DateTime(2026, 11, 14, 18, 0, 0, 0, DateTimeKind.Unspecified), "Stadio Diego Armando Maradona", 0, 13 },
                    { 23, null, 9, null, 8, new DateTime(2026, 11, 14, 20, 45, 0, 0, DateTimeKind.Unspecified), "San Siro", 0, 13 },
                    { 24, null, 2, null, 10, new DateTime(2026, 11, 15, 12, 30, 0, 0, DateTimeKind.Unspecified), "Stadio Olimpico", 0, 13 },
                    { 25, null, 1, null, 5, new DateTime(2026, 11, 15, 15, 0, 0, 0, DateTimeKind.Unspecified), "Stadio Artemio Franchi", 0, 13 },
                    { 26, null, 18, null, 7, new DateTime(2026, 11, 15, 15, 0, 0, 0, DateTimeKind.Unspecified), "Stadio Luigi Ferraris", 0, 13 },
                    { 27, null, 19, null, 3, new DateTime(2026, 11, 15, 18, 0, 0, 0, DateTimeKind.Unspecified), "Unipol Domus", 0, 13 },
                    { 28, null, 11, null, 15, new DateTime(2026, 11, 15, 20, 45, 0, 0, DateTimeKind.Unspecified), "Stadio Ennio Tardini", 0, 13 },
                    { 29, null, 13, null, 20, new DateTime(2026, 11, 16, 18, 30, 0, 0, DateTimeKind.Unspecified), "Stadio Pier Luigi Penzo", 0, 13 },
                    { 30, null, 6, null, 17, new DateTime(2026, 11, 16, 20, 45, 0, 0, DateTimeKind.Unspecified), "Mapei Stadium", 0, 13 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 30);
        }
    }
}
