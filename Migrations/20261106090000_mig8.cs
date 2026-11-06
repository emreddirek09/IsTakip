using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IsTakip.Migrations
{
    /// <inheritdoc />
    public partial class mig8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Ayarlar ekranındaki gelir kategorisi yönetimi için tablo yeniden oluşturulur
            // (mig5 ile kaldırılmıştı). IsActive alanı ile aktif/pasif desteği eklenir.
            migrationBuilder.CreateTable(
                name: "GelirKategorileri",
                columns: table => new
                {
                    GelirKategoriId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GelirTuru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GelirKategorileri", x => x.GelirKategoriId);
                });

            // Mevcut gider kategorileri aktif kabul edilir.
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "GiderKategorileri",
                type: "bit",
                nullable: false,
                defaultValue: true);

            // Formda kullanıcı eklenebilmesi için en az bir rol gerekir.
            // Var olan roller korunur; yalnızca eksikse eklenir.
            migrationBuilder.Sql(
                "IF NOT EXISTS (SELECT 1 FROM [Roles] WHERE [RoleName] = N'Yönetici') " +
                "INSERT INTO [Roles] ([RoleName], [Description]) VALUES (N'Yönetici', N'Tüm ayarlara erişimi olan yönetici');");

            migrationBuilder.Sql(
                "IF NOT EXISTS (SELECT 1 FROM [Roles] WHERE [RoleName] = N'Kasiyer') " +
                "INSERT INTO [Roles] ([RoleName], [Description]) VALUES (N'Kasiyer', N'Günlük satış ve kayıt işlemleri');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "DELETE r FROM [Roles] r " +
                "WHERE r.[RoleName] IN (N'Yönetici', N'Kasiyer') " +
                "AND NOT EXISTS (SELECT 1 FROM [UserRoles] ur WHERE ur.[RoleId] = r.[RoleId]);");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "GiderKategorileri");

            migrationBuilder.DropTable(
                name: "GelirKategorileri");
        }
    }
}
