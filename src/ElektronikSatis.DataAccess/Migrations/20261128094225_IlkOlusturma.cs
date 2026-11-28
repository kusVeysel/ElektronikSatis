using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ElektronikSatis.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261128094225_IlkOlusturma : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Kategoriler",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                KategoriAd = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Aciklama = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                AktifMi = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Kategoriler", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Musteriler",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Soyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Adres = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                AktifMi = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Musteriler", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Roller",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RolAd = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                AktifMi = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Roller", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Urunler",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                KategoriId = table.Column<int>(type: "int", nullable: false),
                UrunAd = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Marka = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                Fiyat = table.Column<double>(type: "float", nullable: false),
                StokAdedi = table.Column<int>(type: "int", nullable: false),
                Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                GorselUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                AktifMi = table.Column<bool>(type: "bit", nullable: false),
                EklenmeTarihi = table.Column<DateTime>(type: "datetime", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Urunler", x => x.Id);
                table.ForeignKey(
                    name: "FK_Urunler_Kategoriler_KategoriId",
                    column: x => x.KategoriId,
                    principalTable: "Kategoriler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Adminler",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RolId = table.Column<int>(type: "int", nullable: false),
                Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Soyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                KullaniciAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                SifreHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                AktifMi = table.Column<bool>(type: "bit", nullable: false),
                SonGirisTarihi = table.Column<DateTime>(type: "datetime", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Adminler", x => x.Id);
                table.ForeignKey(
                    name: "FK_Adminler_Roller_RolId",
                    column: x => x.RolId,
                    principalTable: "Roller",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Yoneticiler",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RolId = table.Column<int>(type: "int", nullable: false),
                Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Soyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                SifreHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                AktifMi = table.Column<bool>(type: "bit", nullable: false),
                OlusturulmaTarihi = table.Column<DateTime>(type: "datetime", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Yoneticiler", x => x.Id);
                table.ForeignKey(
                    name: "FK_Yoneticiler_Roller_RolId",
                    column: x => x.RolId,
                    principalTable: "Roller",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Siparisler",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MusteriId = table.Column<int>(type: "int", nullable: false),
                SiparisKodu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                SiparisTarihi = table.Column<DateTime>(type: "datetime", nullable: false),
                ToplamTutar = table.Column<double>(type: "float", nullable: false),
                SiparisDurumu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                DuzenleyenYoneticiId = table.Column<int>(type: "int", nullable: true),
                GuncellenmeTarihi = table.Column<DateTime>(type: "datetime", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Siparisler", x => x.Id);
                table.ForeignKey(
                    name: "FK_Siparisler_Musteriler_MusteriId",
                    column: x => x.MusteriId,
                    principalTable: "Musteriler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Siparisler_Yoneticiler_DuzenleyenYoneticiId",
                    column: x => x.DuzenleyenYoneticiId,
                    principalTable: "Yoneticiler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "SiparisDetaylari",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SiparisId = table.Column<int>(type: "int", nullable: false),
                UrunId = table.Column<int>(type: "int", nullable: false),
                Adet = table.Column<int>(type: "int", nullable: false),
                BirimFiyat = table.Column<double>(type: "float", nullable: false),
                AraToplam = table.Column<double>(type: "float", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SiparisDetaylari", x => x.Id);
                table.ForeignKey(
                    name: "FK_SiparisDetaylari_Siparisler_SiparisId",
                    column: x => x.SiparisId,
                    principalTable: "Siparisler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_SiparisDetaylari_Urunler_UrunId",
                    column: x => x.UrunId,
                    principalTable: "Urunler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "Roller",
            columns: new[] { "Id", "AktifMi", "RolAd" },
            values: new object[,]
            {
                { 1, true, "Admin" },
                { 2, true, "Yonetici" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Adminler_KullaniciAdi",
            table: "Adminler",
            column: "KullaniciAdi",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Adminler_RolId",
            table: "Adminler",
            column: "RolId");

        migrationBuilder.CreateIndex(
            name: "IX_Musteriler_Email",
            table: "Musteriler",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Roller_RolAd",
            table: "Roller",
            column: "RolAd",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SiparisDetaylari_SiparisId",
            table: "SiparisDetaylari",
            column: "SiparisId");

        migrationBuilder.CreateIndex(
            name: "IX_SiparisDetaylari_UrunId",
            table: "SiparisDetaylari",
            column: "UrunId");

        migrationBuilder.CreateIndex(
            name: "IX_Siparisler_DuzenleyenYoneticiId",
            table: "Siparisler",
            column: "DuzenleyenYoneticiId");

        migrationBuilder.CreateIndex(
            name: "IX_Siparisler_MusteriId",
            table: "Siparisler",
            column: "MusteriId");

        migrationBuilder.CreateIndex(
            name: "IX_Siparisler_SiparisKodu",
            table: "Siparisler",
            column: "SiparisKodu",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Urunler_KategoriId",
            table: "Urunler",
            column: "KategoriId");

        migrationBuilder.CreateIndex(
            name: "IX_Yoneticiler_Email",
            table: "Yoneticiler",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Yoneticiler_RolId",
            table: "Yoneticiler",
            column: "RolId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Adminler");

        migrationBuilder.DropTable(
            name: "SiparisDetaylari");

        migrationBuilder.DropTable(
            name: "Siparisler");

        migrationBuilder.DropTable(
            name: "Urunler");

        migrationBuilder.DropTable(
            name: "Musteriler");

        migrationBuilder.DropTable(
            name: "Yoneticiler");

        migrationBuilder.DropTable(
            name: "Kategoriler");

        migrationBuilder.DropTable(
            name: "Roller");
    }
}
