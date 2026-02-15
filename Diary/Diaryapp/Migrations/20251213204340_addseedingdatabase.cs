using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Diaryapp.Migrations
{
    /// <inheritdoc />
    public partial class addseedingdatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Diaries",
                columns: new[] { "Id", "Content", "CreatedAt", "Title" },
                values: new object[,]
                {
                    { 1, "shopping with my sister", new DateTime(2025, 12, 14, 0, 13, 39, 341, DateTimeKind.Local).AddTicks(5925), "go shopping" },
                    { 2, "hiking with my sister", new DateTime(2025, 12, 14, 0, 13, 39, 341, DateTimeKind.Local).AddTicks(6346), "go hiking" },
                    { 3, "studing for exam", new DateTime(2025, 12, 14, 0, 13, 39, 341, DateTimeKind.Local).AddTicks(6348), "studing" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Diaries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Diaries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Diaries",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
