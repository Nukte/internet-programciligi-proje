using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    SifreHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    KotaMB = table.Column<int>(type: "int", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IslemLoglari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Islem = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IslemLoglari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IslemLoglari_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Klasorler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UstKlasorId = table.Column<int>(type: "int", nullable: true),
                    KullaniciId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Klasorler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Klasorler_Klasorler_UstKlasorId",
                        column: x => x.UstKlasorId,
                        principalTable: "Klasorler",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Klasorler_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Dosyalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrijinalAd = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    KayitliAd = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Uzanti = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IcerikTipi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    BoyutByte = table.Column<long>(type: "bigint", nullable: false),
                    YuklenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SilindiMi = table.Column<bool>(type: "bit", nullable: false),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KlasorId = table.Column<int>(type: "int", nullable: true),
                    KullaniciId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dosyalar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dosyalar_Klasorler_KlasorId",
                        column: x => x.KlasorId,
                        principalTable: "Klasorler",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Dosyalar_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Paylasimlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Token = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IndirmeSayisi = table.Column<int>(type: "int", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    DosyaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paylasimlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Paylasimlar_Dosyalar_DosyaId",
                        column: x => x.DosyaId,
                        principalTable: "Dosyalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dosyalar_KlasorId",
                table: "Dosyalar",
                column: "KlasorId");

            migrationBuilder.CreateIndex(
                name: "IX_Dosyalar_KullaniciId",
                table: "Dosyalar",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_IslemLoglari_KullaniciId",
                table: "IslemLoglari",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Klasorler_KullaniciId",
                table: "Klasorler",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Klasorler_UstKlasorId",
                table: "Klasorler",
                column: "UstKlasorId");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_Email",
                table: "Kullanicilar",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Paylasimlar_DosyaId",
                table: "Paylasimlar",
                column: "DosyaId");

            migrationBuilder.CreateIndex(
                name: "IX_Paylasimlar_Token",
                table: "Paylasimlar",
                column: "Token",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IslemLoglari");

            migrationBuilder.DropTable(
                name: "Paylasimlar");

            migrationBuilder.DropTable(
                name: "Dosyalar");

            migrationBuilder.DropTable(
                name: "Klasorler");

            migrationBuilder.DropTable(
                name: "Kullanicilar");
        }
    }
}
