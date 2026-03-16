using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLTX.Migrations
{
    public partial class MigrateUsersToNguoiDungsAndDropUsers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1) Copy data from Users -> NguoiDungs
            // Notes:
            // - TenDangNhap maps from UserName
            // - MatKhau maps from PasswordHash (already hashed)
            // - HoTen is required in NguoiDungs, but Users doesn't have it -> set to UserName as a fallback
            // - VaiTro in NguoiDungs is stored as string via HasConversion<string>()
            //   so set "Admin"/"Customer" accordingly.
            migrationBuilder.Sql(@"
INSERT INTO dbo.NguoiDungs (TenDangNhap, MatKhau, HoTen, SDT, Email, CCCD, GiayPhepLaiXe, VaiTro)
SELECT
    u.UserName,
    u.PasswordHash,
    u.UserName,
    NULL,
    NULL,
    NULL,
    NULL,
    CASE WHEN u.[Role] = N'Admin' THEN N'Admin' ELSE N'Customer' END
FROM dbo.Users u
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.NguoiDungs nd WHERE nd.TenDangNhap = u.UserName
);
");

            // 2) Drop Users table (after migration)
            migrationBuilder.DropTable(name: "Users");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Recreate Users table (original schema from AddUser migration)
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            // Optional: Copy back (best-effort)
            migrationBuilder.Sql(@"
INSERT INTO dbo.Users (UserName, PasswordHash, [Role])
SELECT
    nd.TenDangNhap,
    nd.MatKhau,
    CASE WHEN nd.VaiTro = N'Admin' THEN N'Admin' ELSE N'User' END
FROM dbo.NguoiDungs nd
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Users u WHERE u.UserName = nd.TenDangNhap
);
");
        }
    }
}