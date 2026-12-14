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
                    Cim = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_hungarian_ci"),
                    Szerzo = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_hungarian_ci"),
                    KiadasEve = table.Column<int>(type: "int", nullable: false),
                    Ar = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Kolcsonozve = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Megjegyzes = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, collation: "utf8mb4_hungarian_ci"),
                    MufajId = table.Column<int>(type: "int", nullable: true)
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
                columns: new[] { "Id", "Ar", "Cim", "KiadasEve", "Kolcsonozve", "Megjegyzes", "MufajId", "Szerzo" },
                values: new object[] { 12, 2490m, "A kis herceg", 1943, false, "Még nincs besorolva", null, "Antoine de Saint-Exupéry" });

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
                columns: new[] { "Id", "Ar", "Cim", "KiadasEve", "Kolcsonozve", "Megjegyzes", "MufajId", "Szerzo" },
                values: new object[,]
                {
                    { 1, 3490m, "Egri csillagok", 1899, true, "Kötelező olvasmány", 1, "Gárdonyi Géza" },
                    { 2, 2990m, "A Pál utcai fiúk", 1906, false, "Kötelező olvasmány", 2, "Molnár Ferenc" },
                    { 3, 3990m, "Abigél", 1970, true, null, 2, "Szabó Magda" },
                    { 4, 3290m, "Tüskevár", 1957, false, null, 2, "Fekete István" },
                    { 5, 4290m, "A kőszívű ember fiai", 1869, false, "Két kötetben", 1, "Jókai Mór" },
                    { 6, 3890m, "Az arany ember", 1872, false, null, 1, "Jókai Mór" },
                    { 7, 2790m, "Légy jó mindhalálig", 1920, true, null, 1, "Móricz Zsigmond" },
                    { 8, 4490m, "A hobbit", 1937, false, "Illusztrált kiadás", 3, "J. R. R. Tolkien" },
                    { 9, 4990m, "Harry Potter és a bölcsek köve", 1997, true, null, 3, "J. K. Rowling" },
                    { 10, 3590m, "Gyilkosság az Orient expresszen", 1934, false, null, 4, "Agatha Christie" },
                    { 11, 1990m, "Toldi", 1846, false, "Kötelező olvasmány", 5, "Arany János" }
                });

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
