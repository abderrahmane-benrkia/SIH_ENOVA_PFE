using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class OfficialModulesPlanificationUrgenceV10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Name", "Route" },
                values: new object[,]
                {
                    { 10, "Planification hospitalière", "/mod/planification" },
                    { 11, "Urgences", "/mod/urgence" }
                });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 10, 6 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 11, 6 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 12,
                column: "ModuleId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 13,
                column: "ModuleId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 14,
                column: "ModuleId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 15,
                column: "ModuleId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 16,
                column: "ModuleId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 17,
                column: "ModuleId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 18,
                column: "ModuleId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 8, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 9, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 10, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 11, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 6, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 24,
                column: "RoleId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 9, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 10, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 11, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 5, 4 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 7, 4 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 10, 4 });

            migrationBuilder.InsertData(
                table: "RoleModules",
                columns: new[] { "Id", "ModuleId", "RoleId" },
                values: new object[,]
                {
                    { 32, 1, 5 },
                    { 33, 7, 5 },
                    { 35, 5, 7 },
                    { 36, 3, 7 },
                    { 37, 2, 7 },
                    { 38, 1, 2 },
                    { 39, 2, 2 },
                    { 34, 11, 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 12,
                column: "ModuleId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 13,
                column: "ModuleId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 14,
                column: "ModuleId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 15,
                column: "ModuleId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 16,
                column: "ModuleId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 17,
                column: "ModuleId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 18,
                column: "ModuleId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 6, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 7, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 9, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 5, 4 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 24,
                column: "RoleId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 7, 5 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 5, 7 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 2, 2 });
        }
    }
}
