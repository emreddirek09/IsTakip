using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IsTakip.Migrations
{
    /// <inheritdoc />
    public partial class mig2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MusteriHakkindalar_MusteriId",
                table: "MusteriHakkindalar");

            migrationBuilder.CreateIndex(
                name: "IX_MusteriHakkindalar_MusteriId",
                table: "MusteriHakkindalar",
                column: "MusteriId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MusteriHakkindalar_MusteriId",
                table: "MusteriHakkindalar");

            migrationBuilder.CreateIndex(
                name: "IX_MusteriHakkindalar_MusteriId",
                table: "MusteriHakkindalar",
                column: "MusteriId",
                unique: true);
        }
    }
}
