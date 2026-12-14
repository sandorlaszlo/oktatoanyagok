using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Konyvtar.Migrations
{
    /// <inheritdoc />
    public partial class IsbnHozzaadasa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Isbn",
                table: "konyvek",
                type: "varchar(17)",
                maxLength: 17,
                nullable: true,
                collation: "utf8mb4_hungarian_ci");

            migrationBuilder.UpdateData(
                table: "konyvek",
                keyColumn: "Id",
                keyValue: 1,
                column: "Isbn",
                value: null);

            migrationBuilder.UpdateData(
                table: "konyvek",
                keyColumn: "Id",
                keyValue: 2,
                column: "Isbn",
                value: null);

            migrationBuilder.UpdateData(
                table: "konyvek",
                keyColumn: "Id",
                keyValue: 3,
                column: "Isbn",
                value: null);

            migrationBuilder.UpdateData(
                table: "konyvek",
                keyColumn: "Id",
                keyValue: 4,
                column: "Isbn",
                value: null);

            migrationBuilder.UpdateData(
                table: "konyvek",
                keyColumn: "Id",
                keyValue: 5,
                column: "Isbn",
                value: null);

            migrationBuilder.UpdateData(
                table: "konyvek",
                keyColumn: "Id",
                keyValue: 6,
                column: "Isbn",
                value: null);

            migrationBuilder.UpdateData(
                table: "konyvek",
                keyColumn: "Id",
                keyValue: 7,
                column: "Isbn",
                value: null);

            migrationBuilder.UpdateData(
                table: "konyvek",
                keyColumn: "Id",
                keyValue: 8,
                column: "Isbn",
                value: null);

            migrationBuilder.UpdateData(
                table: "konyvek",
                keyColumn: "Id",
                keyValue: 9,
                column: "Isbn",
                value: null);

            migrationBuilder.UpdateData(
                table: "konyvek",
                keyColumn: "Id",
                keyValue: 10,
                column: "Isbn",
                value: null);

            migrationBuilder.UpdateData(
                table: "konyvek",
                keyColumn: "Id",
                keyValue: 11,
                column: "Isbn",
                value: null);

            migrationBuilder.UpdateData(
                table: "konyvek",
                keyColumn: "Id",
                keyValue: 12,
                column: "Isbn",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Isbn",
                table: "konyvek");
        }
    }
}
