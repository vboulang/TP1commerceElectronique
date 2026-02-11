using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Tp1_AlexAubin_VincentBoulanger_CommerceElectronique.Migrations
{
    /// <inheritdoc />
    public partial class newBooks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "Description", "Image", "Price", "Title" },
                values: new object[,]
                {
                    { 3, "Alexandre Dumas", "Aventure", "Aventure et vengeance.", "/img/montecristo.jpg", 20.00m, "Le Comte de Monte-Cristo" },
                    { 4, "J.K. Rowling", "Fantastique", "Magie et aventures.", "/img/harrypotter1.jpg", 18.99m, "Harry Potter à l'école des sorciers" },
                    { 5, "Yuval Noah Harari", "Documentaire", "Histoire de l'humanité.", "/img/sapiens.jpg", 22.00m, "Sapiens" },
                    { 6, "J.R.R. Tolkien", "Fantastique", "Épopée fantastique.", "/img/seigneurdesanneaux.jpg", 30.00m, "Le Seigneur des Anneaux" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
