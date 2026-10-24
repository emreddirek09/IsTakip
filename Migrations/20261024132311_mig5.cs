using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IsTakip.Migrations
{
    /// <inheritdoc />
    public partial class mig5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GelirKategorileri");

            migrationBuilder.RenameColumn(
                name: "Ad",
                table: "GiderKategorileri",
                newName: "GiderTuru");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GiderTuru",
                table: "GiderKategorileri",
                newName: "Ad");

            migrationBuilder.CreateTable(
                name: "GelirKategorileri",
                columns: table => new
                {
                    GelirKategoriId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GiderTuru = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GelirKategorileri", x => x.GelirKategoriId);
                });
        }
    }
}
