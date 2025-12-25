using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NganHangNhaTro.Migrations
{
    /// <inheritdoc />
    public partial class AddRatingColumnsToNhaTro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AverageRating",
                table: "NhaTros",
                type: "decimal(3, 2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "RatingCount",
                table: "NhaTros",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AverageRating",
                table: "NhaTros");

            migrationBuilder.DropColumn(
                name: "RatingCount",
                table: "NhaTros");
        }
    }
}
