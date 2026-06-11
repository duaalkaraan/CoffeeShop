using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ders_II.Migrations
{
    /// <inheritdoc />
    public partial class AddResimYolu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ResimYolu",
                table: "Tatli",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResimYolu",
                table: "Kahve",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResimYolu",
                table: "Tatli");

            migrationBuilder.DropColumn(
                name: "ResimYolu",
                table: "Kahve");
        }
    }
}
