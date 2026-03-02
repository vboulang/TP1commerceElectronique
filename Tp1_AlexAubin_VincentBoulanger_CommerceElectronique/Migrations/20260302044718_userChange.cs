using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tp1_AlexAubin_VincentBoulanger_CommerceElectronique.Migrations
{
    /// <inheritdoc />
    public partial class userChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VendorId",
                table: "Books",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VendorId",
                table: "Books");
        }
    }
}
