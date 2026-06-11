using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ders_II.Migrations
{
    /// <inheritdoc />
    public partial class SplitIcecekTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IcecekId",
                table: "SiparisDetay",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "IcecekKategori",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KategoriAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IcecekKategori", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Icecek",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Baslik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fiyat = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Boyut = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResimYolu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KategoriId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Icecek", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Icecek_IcecekKategori_KategoriId",
                        column: x => x.KategoriId,
                        principalTable: "IcecekKategori",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SiparisDetay_IcecekId",
                table: "SiparisDetay",
                column: "IcecekId");

            migrationBuilder.CreateIndex(
                name: "IX_Icecek_KategoriId",
                table: "Icecek",
                column: "KategoriId");

            migrationBuilder.Sql("""
                SET IDENTITY_INSERT IcecekKategori ON;

                INSERT INTO IcecekKategori (Id, KategoriAdi, Aciklama)
                SELECT Id, KategoriAdi, Aciklama
                FROM KahveKategori
                WHERE LOWER(KategoriAdi) LIKE N'%içecek%' OR LOWER(KategoriAdi) LIKE N'%icecek%';

                SET IDENTITY_INSERT IcecekKategori OFF;
                """);

            migrationBuilder.Sql("""
                SET IDENTITY_INSERT Icecek ON;

                INSERT INTO Icecek (Id, Baslik, Aciklama, Fiyat, Boyut, ResimYolu, KategoriId)
                SELECT K.Id, K.Baslik, K.Aciklama, K.Fiyat, K.Boyut, K.ResimYolu, K.KategoriId
                FROM Kahve AS K
                INNER JOIN KahveKategori AS KK ON KK.Id = K.KategoriId
                WHERE LOWER(KK.KategoriAdi) LIKE N'%içecek%' OR LOWER(KK.KategoriAdi) LIKE N'%icecek%';

                SET IDENTITY_INSERT Icecek OFF;
                """);

            migrationBuilder.Sql("""
                UPDATE SD
                SET SD.IcecekId = SD.KahveId,
                    SD.KahveId = NULL
                FROM SiparisDetay AS SD
                INNER JOIN Icecek AS I ON I.Id = SD.KahveId;
                """);

            migrationBuilder.Sql("""
                DELETE K
                FROM Kahve AS K
                INNER JOIN Icecek AS I ON I.Id = K.Id;
                """);

            migrationBuilder.Sql("""
                DELETE KK
                FROM KahveKategori AS KK
                LEFT JOIN Kahve AS K ON K.KategoriId = KK.Id
                WHERE (LOWER(KK.KategoriAdi) LIKE N'%içecek%' OR LOWER(KK.KategoriAdi) LIKE N'%icecek%')
                  AND K.Id IS NULL;
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_SiparisDetay_Icecek_IcecekId",
                table: "SiparisDetay",
                column: "IcecekId",
                principalTable: "Icecek",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                SET IDENTITY_INSERT KahveKategori ON;

                INSERT INTO KahveKategori (Id, KategoriAdi, Aciklama)
                SELECT IK.Id, IK.KategoriAdi, IK.Aciklama
                FROM IcecekKategori AS IK
                WHERE NOT EXISTS (SELECT 1 FROM KahveKategori AS KK WHERE KK.Id = IK.Id);

                SET IDENTITY_INSERT KahveKategori OFF;
                """);

            migrationBuilder.Sql("""
                SET IDENTITY_INSERT Kahve ON;

                INSERT INTO Kahve (Id, Baslik, Aciklama, Fiyat, Boyut, KategoriId, ResimYolu)
                SELECT I.Id, I.Baslik, I.Aciklama, I.Fiyat, I.Boyut, I.KategoriId, I.ResimYolu
                FROM Icecek AS I
                WHERE NOT EXISTS (SELECT 1 FROM Kahve AS K WHERE K.Id = I.Id);

                SET IDENTITY_INSERT Kahve OFF;
                """);

            migrationBuilder.Sql("""
                UPDATE SiparisDetay
                SET KahveId = IcecekId,
                    IcecekId = NULL
                WHERE IcecekId IS NOT NULL AND KahveId IS NULL;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_SiparisDetay_Icecek_IcecekId",
                table: "SiparisDetay");

            migrationBuilder.DropTable(
                name: "Icecek");

            migrationBuilder.DropTable(
                name: "IcecekKategori");

            migrationBuilder.DropIndex(
                name: "IX_SiparisDetay_IcecekId",
                table: "SiparisDetay");

            migrationBuilder.DropColumn(
                name: "IcecekId",
                table: "SiparisDetay");
        }
    }
}
