using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class RemovePlanificationModuleUnifiedRdv : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM UserModules WHERE ModuleId = 10;");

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

            migrationBuilder.Sql("DELETE FROM [RoleModules] WHERE [Id] BETWEEN 10 AND 36;");

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.InsertData(
                table: "RoleModules",
                columns: new[] { "Id", "ModuleId", "RoleId" },
                values: new object[,]
                {
                    { 10, 11, 6 },
                    { 11, 1, 1 },
                    { 12, 2, 1 },
                    { 13, 3, 1 },
                    { 14, 4, 1 },
                    { 15, 5, 1 },
                    { 16, 6, 1 },
                    { 17, 7, 1 },
                    { 18, 8, 1 },
                    { 19, 9, 1 },
                    { 20, 11, 1 },
                    { 21, 6, 3 },
                    { 22, 7, 3 },
                    { 23, 9, 3 },
                    { 24, 11, 3 },
                    { 25, 1, 4 },
                    { 26, 5, 4 },
                    { 27, 7, 4 },
                    { 28, 9, 4 },
                    { 29, 1, 5 },
                    { 30, 7, 5 },
                    { 31, 11, 5 },
                    { 32, 5, 7 },
                    { 33, 3, 7 },
                    { 34, 2, 7 },
                    { 35, 1, 2 },
                    { 36, 2, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Name", "Route" },
                values: new object[] { 10, "Planification hospitalière", "/mod/planification" });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 10,
                column: "ModuleId",
                value: 10);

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
                column: "ModuleId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 20,
                column: "ModuleId",
                value: 9);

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
                column: "ModuleId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 24,
                column: "ModuleId",
                value: 7);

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
                column: "ModuleId",
                value: 1);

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
                column: "RoleId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 10, 4 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 7, 5 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 11, 5 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 5, 7 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 3, 7 });

            migrationBuilder.InsertData(
                table: "RoleModules",
                columns: new[] { "Id", "ModuleId", "RoleId" },
                values: new object[,]
                {
                    { 37, 2, 7 },
                    { 38, 1, 2 },
                    { 39, 2, 2 }
                });
        }
    }
}
