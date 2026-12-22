using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AkilliOgrenciYonetimSistemi.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dersler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DersKodu = table.Column<string>(type: "TEXT", nullable: false),
                    DersAdi = table.Column<string>(type: "TEXT", nullable: false),
                    Kredi = table.Column<int>(type: "INTEGER", nullable: false),
                    OgretimGorevlisi = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dersler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ogrenciler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OgrenciNo = table.Column<string>(type: "TEXT", nullable: false),
                    Ad = table.Column<string>(type: "TEXT", nullable: false),
                    Soyad = table.Column<string>(type: "TEXT", nullable: false),
                    Bolum = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ogrenciler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OgrenciDersleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OgrenciId = table.Column<int>(type: "INTEGER", nullable: false),
                    DersId = table.Column<int>(type: "INTEGER", nullable: false),
                    Vize = table.Column<double>(type: "REAL", nullable: true),
                    Final = table.Column<double>(type: "REAL", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OgrenciDersleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OgrenciDersleri_Dersler_DersId",
                        column: x => x.DersId,
                        principalTable: "Dersler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OgrenciDersleri_Ogrenciler_OgrenciId",
                        column: x => x.OgrenciId,
                        principalTable: "Ogrenciler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Dersler",
                columns: new[] { "Id", "DersAdi", "DersKodu", "Kredi", "OgretimGorevlisi" },
                values: new object[,]
                {
                    { 1, "Algoritma ve Programlama", "BLM101", 4, "Dr. Mehmet Kaya" },
                    { 2, "Veri Tabanı Yönetim Sistemleri", "BLM202", 3, "Prof. Dr. Zeynep Çelik" }
                });

            migrationBuilder.InsertData(
                table: "Ogrenciler",
                columns: new[] { "Id", "Ad", "Bolum", "Email", "OgrenciNo", "Soyad" },
                values: new object[,]
                {
                    { 1, "Ahmet", "Bilgisayar Mühendisliği", "ahmet@ornek.com", "2026001", "Yılmaz" },
                    { 2, "Ayşe", "Yazılım Mühendisliği", "ayse@ornek.com", "2026002", "Demir" }
                });

            migrationBuilder.InsertData(
                table: "OgrenciDersleri",
                columns: new[] { "Id", "DersId", "Final", "OgrenciId", "Vize" },
                values: new object[,]
                {
                    { 1, 1, 90.0, 1, 80.0 },
                    { 2, 2, 85.0, 2, 70.0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OgrenciDersleri_DersId",
                table: "OgrenciDersleri",
                column: "DersId");

            migrationBuilder.CreateIndex(
                name: "IX_OgrenciDersleri_OgrenciId",
                table: "OgrenciDersleri",
                column: "OgrenciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OgrenciDersleri");

            migrationBuilder.DropTable(
                name: "Dersler");

            migrationBuilder.DropTable(
                name: "Ogrenciler");
        }
    }
}
