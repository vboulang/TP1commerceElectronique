using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Tp1_AlexAubin_VincentBoulanger_CommerceElectronique.Migrations
{
    /// <inheritdoc />
    public partial class cartItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "Description", "Image", "Price", "Title" },
                values: new object[,]
                {
                    { 1, "Antoine de Saint-Exupéry", "Roman", "Un classique de la littérature.", "/img/petitprince.jpg", 12.99m, "Le Petit Prince" },
                    { 2, "George Orwell", "Roman", "Dystopie célèbre.", "/img/1984.jpg", 15.50m, "1984" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
