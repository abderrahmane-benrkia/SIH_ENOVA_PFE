using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class OfficialModulesCatalogSync : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE FROM UserModules WHERE ModuleId IN (12, 13, 14, 15, 16, 17, 18);
                DELETE FROM RoleModules;
                """);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Tableau de bord BI");

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Gestion de Facturation");

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 6,
                column: "Name",
                value: "Dossier de Consultation");

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 8,
                column: "Name",
                value: "Bloc Opératoire");

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 9,
                column: "Name",
                value: "Planification Hospitalière (Gestion RDV)");

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 11,
                column: "Name",
                value: "Urgence");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Tableau de bord");

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Gestion de facturation");

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 6,
                column: "Name",
                value: "Dossier de Consultation Médicale (DMC)");

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 8,
                column: "Name",
                value: "Bloc opératoire");

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 9,
                column: "Name",
                value: "Gestion RDV");

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 11,
                column: "Name",
                value: "Urgences");

            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Name", "Route" },
                values: new object[,]
                {
                    { 12, "Gestion des patients", "/patients" },
                    { 13, "Admissions", "/mod/admissions" },
                    { 14, "Bilans", "/mod/bilans" },
                    { 15, "Ordonnances", "/mod/ordonnances" },
                    { 16, "Avis spécialisés", "/mod/avis-specialises" },
                    { 17, "Dossier anesthésie", "/mod/dossier-anesthesie" },
                    { 18, "Comptes rendus opératoires", "/mod/comptes-rendus-operatoires" }
                });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 2,
                column: "ModuleId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 3,
                column: "ModuleId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 4,
                column: "ModuleId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 5,
                column: "ModuleId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 6,
                column: "ModuleId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 7,
                column: "ModuleId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 8,
                column: "ModuleId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 9,
                column: "ModuleId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 10,
                column: "ModuleId",
                value: 11);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 12, 6 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 13, 6 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 14, 6 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 15, 6 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 16, 6 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 17, 6 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 18, 6 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 18,
                column: "ModuleId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 19,
                column: "ModuleId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 20,
                column: "ModuleId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 4, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 5, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 6, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 7, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 8, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 9, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 11, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 12, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 13, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 14, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 15, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 16, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 17, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 18, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 6, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 7, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 12, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 14, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 15, 3 });

            migrationBuilder.InsertData(
                table: "RoleModules",
                columns: new[] { "Id", "ModuleId", "RoleId" },
                values: new object[,]
                {
                    { 44, 1, 4 },
                    { 45, 5, 4 },
                    { 46, 7, 4 },
                    { 47, 9, 4 },
                    { 48, 1, 5 },
                    { 49, 7, 5 },
                    { 50, 11, 5 },
                    { 51, 5, 7 },
                    { 52, 3, 7 },
                    { 53, 2, 7 },
                    { 54, 1, 2 },
                    { 41, 16, 3 },
                    { 42, 17, 3 },
                    { 43, 18, 3 },
                    { 55, 12, 2 },
                    { 56, 13, 2 }
                });
        }
    }
}
