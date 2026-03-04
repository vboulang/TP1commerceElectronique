using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tp1_AlexAubin_VincentBoulanger_CommerceElectronique.Migrations
{
    /// <inheritdoc />
    public partial class updatedproduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductId",
                table: "OrderItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "OrderItems");
        }
    }
}
