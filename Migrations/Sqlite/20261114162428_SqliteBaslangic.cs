using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IsTakip.Migrations.Sqlite
{
    /// <inheritdoc />
    public partial class SqliteBaslangic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AracTipleri",
                columns: table => new
                {
                    AracTipiId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AracTipiName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AracTipleri", x => x.AracTipiId);
                });

            migrationBuilder.CreateTable(
                name: "GelirKategorileri",
                columns: table => new
                {
                    GelirKategoriId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GelirTuru = table.Column<string>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GelirKategorileri", x => x.GelirKategoriId);
                });

            migrationBuilder.CreateTable(
                name: "GiderKategorileri",
                columns: table => new
                {
                    GiderKategoriId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GiderTuru = table.Column<string>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiderKategorileri", x => x.GiderKategoriId);
                });

            migrationBuilder.CreateTable(
                name: "Giderler",
                columns: table => new
                {
                    GiderId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GiderKategoriId = table.Column<int>(type: "INTEGER", nullable: false),
                    GiderAciklama = table.Column<string>(type: "TEXT", nullable: false),
                    OdemeTipiId = table.Column<int>(type: "INTEGER", nullable: false),
                    Miktar = table.Column<decimal>(type: "TEXT", nullable: false),
                    Tarih = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Giderler", x => x.GiderId);
                });

            migrationBuilder.CreateTable(
                name: "MusteriBilgileri",
                columns: table => new
                {
                    MusteriBilgileriId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MusteriAdı = table.Column<string>(type: "TEXT", nullable: false),
                    MusteriTelefon = table.Column<string>(type: "TEXT", nullable: false),
                    MusteriAdres = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusteriBilgileri", x => x.MusteriBilgileriId);
                });

            migrationBuilder.CreateTable(
                name: "OdemeTipleri",
                columns: table => new
                {
                    OdemeTipiId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OdemeTipiName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OdemeTipleri", x => x.OdemeTipiId);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleName = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserName = table.Column<string>(type: "TEXT", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Gelirler",
                columns: table => new
                {
                    GelirId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Tutar = table.Column<decimal>(type: "TEXT", nullable: false),
                    AracTürüId = table.Column<int>(type: "INTEGER", nullable: false),
                    YapılanIslem = table.Column<string>(type: "TEXT", nullable: false),
                    OdemeYöntemiId = table.Column<int>(type: "INTEGER", nullable: false),
                    Plaka = table.Column<string>(type: "TEXT", nullable: false),
                    Tarih = table.Column<DateTime>(type: "TEXT", nullable: false),
                    MusteriId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gelirler", x => x.GelirId);
                    table.ForeignKey(
                        name: "FK_Gelirler_MusteriBilgileri_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "MusteriBilgileri",
                        principalColumn: "MusteriBilgileriId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MusteriHakkindalar",
                columns: table => new
                {
                    MusteriHakkindaId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MusteriHakkindaBilgi = table.Column<string>(type: "TEXT", nullable: false),
                    MusteriId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusteriHakkindalar", x => x.MusteriHakkindaId);
                    table.ForeignKey(
                        name: "FK_MusteriHakkindalar_MusteriBilgileri_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "MusteriBilgileri",
                        principalColumn: "MusteriBilgileriId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    RoleId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Gelirler_MusteriId",
                table: "Gelirler",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_MusteriHakkindalar_MusteriId",
                table: "MusteriHakkindalar",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_RoleName",
                table: "Roles",
                column: "RoleName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AracTipleri");

            migrationBuilder.DropTable(
                name: "GelirKategorileri");

            migrationBuilder.DropTable(
                name: "Gelirler");

            migrationBuilder.DropTable(
                name: "GiderKategorileri");

            migrationBuilder.DropTable(
                name: "Giderler");

            migrationBuilder.DropTable(
                name: "MusteriHakkindalar");

            migrationBuilder.DropTable(
                name: "OdemeTipleri");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "MusteriBilgileri");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
