using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Konyvtar.Migrations
{
    /// <inheritdoc />
    public partial class Kezdeti : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "mufajok",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nev = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_hungarian_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mufajok", x => x.Id);
                })
                .Annotation("Relational:Collation", "utf8mb4_hungarian_ci");

            migrationBuilder.CreateTable(
                name: "konyvek",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    LeltariSzam = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false, collation: "utf8mb4_hungarian_ci"),
                    Cim = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_hungarian_ci"),
                    Szerzo = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_hungarian_ci"),
                    KiadasEve = table.Column<int>(type: "int", nullable: false),
                    Ar = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Beszerezve = table.Column<DateTime>(type: "date", nullable: false),
                    Kolcsonozve = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Megjegyzes = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, collation: "utf8mb4_hungarian_ci"),
                    MufajId = table.Column<int>(type: "int", nullable: true),
                    Borito = table.Column<string>(type: "mediumtext", nullable: true, collation: "utf8mb4_hungarian_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_konyvek", x => x.Id);
                    table.CheckConstraint("chk_ar", "Ar >= 0");
                    table.CheckConstraint("chk_kiadas", "KiadasEve BETWEEN 1450 AND 2100");
                    table.ForeignKey(
                        name: "FK_konyvek_mufajok_MufajId",
                        column: x => x.MufajId,
                        principalTable: "mufajok",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("Relational:Collation", "utf8mb4_hungarian_ci");

            migrationBuilder.InsertData(
                table: "konyvek",
                columns: new[] { "Id", "Ar", "Beszerezve", "Borito", "Cim", "KiadasEve", "Kolcsonozve", "LeltariSzam", "Megjegyzes", "MufajId", "Szerzo" },
                values: new object[] { 12, 2490m, new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A kis herceg", 1943, false, "K-0012", "Még nincs besorolva", null, "Antoine de Saint-Exupéry" });

            migrationBuilder.InsertData(
                table: "mufajok",
                columns: new[] { "Id", "Nev" },
                values: new object[,]
                {
                    { 1, "Regény" },
                    { 2, "Ifjúsági" },
                    { 3, "Fantasy" },
                    { 4, "Krimi" },
                    { 5, "Verses epika" },
                    { 6, "Ismeretterjesztő" }
                });

            migrationBuilder.InsertData(
                table: "konyvek",
                columns: new[] { "Id", "Ar", "Beszerezve", "Borito", "Cim", "KiadasEve", "Kolcsonozve", "LeltariSzam", "Megjegyzes", "MufajId", "Szerzo" },
                values: new object[,]
                {
                    { 1, 3490m, new DateTime(2024, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Egri csillagok", 1899, true, "K-0001", "Kötelező olvasmány", 1, "Gárdonyi Géza" },
                    { 2, 2990m, new DateTime(2024, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A Pál utcai fiúk", 1906, false, "K-0002", "Kötelező olvasmány", 2, "Molnár Ferenc" },
                    { 3, 3990m, new DateTime(2025, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Abigél", 1970, true, "K-0003", null, 2, "Szabó Magda" },
                    { 4, 3290m, new DateTime(2024, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Tüskevár", 1957, false, "K-0004", null, 2, "Fekete István" },
                    { 5, 4290m, new DateTime(2024, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A kőszívű ember fiai", 1869, false, "K-0005", "Két kötetben", 1, "Jókai Mór" },
                    { 6, 3890m, new DateTime(2025, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Az arany ember", 1872, false, "K-0006", null, 1, "Jókai Mór" },
                    { 7, 2790m, new DateTime(2024, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Légy jó mindhalálig", 1920, true, "K-0007", null, 1, "Móricz Zsigmond" },
                    { 8, 4490m, new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A hobbit", 1937, false, "K-0008", "Illusztrált kiadás", 3, "J. R. R. Tolkien" },
                    { 9, 4990m, new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Harry Potter és a bölcsek köve", 1997, true, "K-0009", null, 3, "J. K. Rowling" },
                    { 10, 3590m, new DateTime(2025, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Gyilkosság az Orient expresszen", 1934, false, "K-0010", null, 4, "Agatha Christie" },
                    { 11, 1990m, new DateTime(2024, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Toldi", 1846, false, "K-0011", "Kötelező olvasmány", 5, "Arany János" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_konyvek_LeltariSzam",
                table: "konyvek",
                column: "LeltariSzam",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_konyvek_MufajId",
                table: "konyvek",
                column: "MufajId");

            migrationBuilder.CreateIndex(
                name: "IX_mufajok_Nev",
                table: "mufajok",
                column: "Nev",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "konyvek");

            migrationBuilder.DropTable(
                name: "mufajok");
        }
    }
}
