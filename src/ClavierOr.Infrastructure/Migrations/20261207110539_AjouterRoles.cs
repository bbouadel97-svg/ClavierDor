using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClavierOr.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AjouterRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "AvantageSpecial", "BonusPoints", "Description", "MultiplicateurScore", "Nom" },
                values: new object[,]
                {
                    { 1, "Peut changer de question + bonus de fluidité UI", 3, "Spécialiste interface", 1.0, "Front-End" },
                    { 2, "Rattrapage automatique une fois + robustesse", 5, "Spécialiste logique serveur", 1.0, "Back-End" },
                    { 3, "Accès aux indices + multiplicateur léger", 2, "Spécialiste mobile", 1.05, "Mobile" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
