using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IsTakip.Migrations
{
    /// <inheritdoc />
    public partial class mig4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Ad",
                table: "Giderler",
                newName: "GiderAciklama");

            migrationBuilder.RenameColumn(
                name: "Ad",
                table: "GelirKategorileri",
                newName: "GiderTuru");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GiderAciklama",
                table: "Giderler",
                newName: "Ad");

            migrationBuilder.RenameColumn(
                name: "GiderTuru",
                table: "GelirKategorileri",
                newName: "Ad");
        }
    }
}
