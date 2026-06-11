using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ders_II.Migrations
{
    /// <inheritdoc />
    public partial class AddSiparisTeslimatAlanlari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TeslimatKisi",
                table: "Siparis",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeslimatTelefonu",
                table: "Siparis",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TeslimatKisi",
                table: "Siparis");

            migrationBuilder.DropColumn(
                name: "TeslimatTelefonu",
                table: "Siparis");
        }
    }
}
