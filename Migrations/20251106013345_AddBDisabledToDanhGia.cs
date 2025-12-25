using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NganHangNhaTro.Migrations
{
    /// <inheritdoc />
    public partial class AddBDisabledToDanhGia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "bDisabled",
                table: "DanhGias",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "bDisabled",
                table: "DanhGias");
        }
    }
}
