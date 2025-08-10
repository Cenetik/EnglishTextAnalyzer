using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EnglishTextAnalyzer.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Settings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Key = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Value = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Settings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Words",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Word = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Frequency = table.Column<int>(type: "INTEGER", nullable: false),
                    Translation = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    WordForms = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Words", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Settings",
                columns: new[] { "Id", "Key", "UpdatedDate", "Value" },
                values: new object[,]
                {
                    { 1, "WindowWidth", new DateTime(2025, 8, 7, 2, 18, 33, 642, DateTimeKind.Utc).AddTicks(5522), "1200" },
                    { 2, "WindowHeight", new DateTime(2025, 8, 7, 2, 18, 33, 642, DateTimeKind.Utc).AddTicks(5525), "800" },
                    { 3, "WindowX", new DateTime(2025, 8, 7, 2, 18, 33, 642, DateTimeKind.Utc).AddTicks(5526), "100" },
                    { 4, "WindowY", new DateTime(2025, 8, 7, 2, 18, 33, 642, DateTimeKind.Utc).AddTicks(5527), "100" },
                    { 5, "DefaultTranslator", new DateTime(2025, 8, 7, 2, 18, 33, 642, DateTimeKind.Utc).AddTicks(5528), "Cambridge Dictionary" },
                    { 6, "SortMode", new DateTime(2025, 8, 7, 2, 18, 33, 642, DateTimeKind.Utc).AddTicks(5529), "Alphabetical" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Settings_Key",
                table: "Settings",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Words_CreatedDate",
                table: "Words",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_Words_Frequency",
                table: "Words",
                column: "Frequency");

            migrationBuilder.CreateIndex(
                name: "IX_Words_Word",
                table: "Words",
                column: "Word",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Settings");

            migrationBuilder.DropTable(
                name: "Words");
        }
    }
}
