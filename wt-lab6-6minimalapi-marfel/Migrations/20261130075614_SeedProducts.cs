using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace wt_lab6_6minimalapi_marfel.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "Assignee", "CreatedAt", "IsCompleted", "Priority", "Title" },
                values: new object[,]
                {
                    { 1, "Иван", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "High", "Разработать API" },
                    { 2, "Анна", new DateTime(2026, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Medium", "Написать тесты" },
                    { 3, "Петр", new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "Low", "Обновить документацию" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
