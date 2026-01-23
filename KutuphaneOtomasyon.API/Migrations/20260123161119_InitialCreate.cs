using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KutuphaneOtomasyon.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kitaplar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Yazar = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ISBN = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SayfaSayisi = table.Column<int>(type: "int", nullable: false),
                    BasimYili = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    MevcutAdet = table.Column<int>(type: "int", nullable: false),
                    KitapTuru = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Yayinevi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KaydedenId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    GuncelleyenId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kitaplar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Uyeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Tc = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    Sifre = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KaydedenId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    GuncelleyenId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Uyeler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Yonetimler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Tc = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Sifre = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KaydedenId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    GuncelleyenId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Yonetimler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OduncIslemleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KitapId = table.Column<int>(type: "int", nullable: false),
                    UyeId = table.Column<int>(type: "int", nullable: false),
                    AlisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TeslimTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KaydedenId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    GuncelleyenId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OduncIslemleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OduncIslemleri_Kitaplar_KitapId",
                        column: x => x.KitapId,
                        principalTable: "Kitaplar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OduncIslemleri_Uyeler_UyeId",
                        column: x => x.UyeId,
                        principalTable: "Uyeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Kitaplar",
                columns: new[] { "Id", "Aciklama", "Ad", "BasimYili", "GuncellemeTarihi", "GuncelleyenId", "ISBN", "KaydedenId", "KayitTarihi", "KitapTuru", "MevcutAdet", "SayfaSayisi", "Yayinevi", "Yazar" },
                values: new object[,]
                {
                    { 1, "Klasik Roman", "Sefiller", 1862, null, null, "978-0451419439", "System", new DateTime(2024, 1, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), "Roman", 10, 1488, "İş Bankası", "Victor Hugo" },
                    { 2, "Psikolojik Roman", "Suç ve Ceza", 1866, null, null, "978-0451529145", "System", new DateTime(2024, 1, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), "Roman", 5, 672, "Can Yayınları", "Fyodor Dostoyevski" }
                });

            migrationBuilder.InsertData(
                table: "Uyeler",
                columns: new[] { "Id", "Ad", "Email", "GuncellemeTarihi", "GuncelleyenId", "KaydedenId", "KayitTarihi", "Sifre", "Soyad", "Tc", "Telefon" },
                values: new object[,]
                {
                    { 1, "Ali", "ali@example.com", null, null, "System", new DateTime(2024, 1, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), "123456", "Yılmaz", "11111111111", "5551112233" },
                    { 2, "Ayşe", "ayse@example.com", null, null, "System", new DateTime(2024, 1, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), "abcdef", "Demir", "22222222222", "5554445566" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OduncIslemleri_KitapId",
                table: "OduncIslemleri",
                column: "KitapId");

            migrationBuilder.CreateIndex(
                name: "IX_OduncIslemleri_UyeId",
                table: "OduncIslemleri",
                column: "UyeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OduncIslemleri");

            migrationBuilder.DropTable(
                name: "Yonetimler");

            migrationBuilder.DropTable(
                name: "Kitaplar");

            migrationBuilder.DropTable(
                name: "Uyeler");
        }
    }
}
