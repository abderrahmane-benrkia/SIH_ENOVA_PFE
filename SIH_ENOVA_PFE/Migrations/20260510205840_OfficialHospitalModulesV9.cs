using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class OfficialHospitalModulesV9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Les identifiants Modules 1–9 ont été réassignés à un nouveau référentiel : les anciennes lignes UserModules seraient fausses.
            migrationBuilder.Sql("DELETE FROM UserModules;");

            // Extensions historiques (cartographie locale / doublons) — hors référentiel officiel.
            for (var mid = 11; mid <= 17; mid++)
            {
                migrationBuilder.DeleteData(table: "Modules", keyColumn: "Id", keyValue: mid);
            }

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 18);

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

            // Module 10 supprimé après reseed RoleModules (FK + IX_RoleModules_RoleId_ModuleId).

            // IX_Modules_Name est unique : plusieurs UPDATE réutilisent des noms encore présents sur d'autres Ids
            // tant que tous les renommages ne sont pas terminés (ex. Id=9 « Recouvrement » puis Id=3 « Recouvrement »).
            migrationBuilder.Sql(
                "UPDATE [Modules] SET [Name] = CONCAT(N'_MIGR_', CAST([Id] AS nvarchar(10))), [Route] = CONCAT(N'/__migr/', CAST([Id] AS nvarchar(10))) WHERE [Id] BETWEEN 1 AND 9;");

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Tableau de bord", "/menu" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Gestion de facturation", "/mod/facturation" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Recouvrement", "/mod/recouvrement" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Régie", "/mod/regie" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Pharmacie", "/mod/pharmacie" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Dossier de Consultation Médicale (DMC)", "/mod/dossier-consultation" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Hospitalisation", "/mod/hospitalisation" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Bloc opératoire", "/mod/bloc-operatoire" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Gestion RDV", "/mod/rdv" });

            migrationBuilder.Sql("DELETE FROM [RoleModules] WHERE [Id] BETWEEN 10 AND 31;");

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.InsertData(
                table: "RoleModules",
                columns: new[] { "Id", "ModuleId", "RoleId" },
                values: new object[,]
                {
                    { 10, 1, 1 },
                    { 11, 2, 1 },
                    { 12, 3, 1 },
                    { 13, 4, 1 },
                    { 14, 5, 1 },
                    { 15, 6, 1 },
                    { 16, 7, 1 },
                    { 17, 8, 1 },
                    { 18, 9, 1 },
                    { 19, 6, 3 },
                    { 20, 7, 3 },
                    { 21, 9, 3 },
                    { 22, 1, 4 },
                    { 23, 5, 4 },
                    { 24, 7, 4 },
                    { 25, 1, 5 },
                    { 26, 7, 5 },
                    { 27, 5, 7 },
                    { 28, 3, 7 },
                    { 29, 2, 7 },
                    { 30, 1, 2 },
                    { 31, 2, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Planification Hospitalière", "/mod/planification" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Dossier Consultation", "/mod/dossier-consultation" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Tableaux BI", "/mod/tableaux-bi" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Pharmacie", "/mod/pharmacie" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Hospitalisation", "/mod/hospitalisation" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Urgence", "/mod/urgence" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Bloc Opératoire", "/mod/bloc-operatoire" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Régie", "/mod/regie" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Name", "Route" },
                values: new object[] { "Recouvrement", "/mod/recouvrement" });

            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Name", "Route" },
                values: new object[,]
                {
                    { 10, "Gestion Facturation", "/mod/facturation" },
                    { 18, "Laboratoire", "/mod/laboratoire" }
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
                column: "ModuleId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 12,
                column: "ModuleId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 13,
                column: "ModuleId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 14,
                column: "ModuleId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 15,
                column: "ModuleId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 16,
                column: "ModuleId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 17,
                column: "ModuleId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 18,
                column: "ModuleId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 9, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 10, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 21,
                column: "ModuleId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 5, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 6, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 26,
                column: "RoleId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 4, 4 });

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
                values: new object[] { 5, 5 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 6, 5 });

            migrationBuilder.InsertData(
                table: "RoleModules",
                columns: new[] { "Id", "ModuleId", "RoleId" },
                values: new object[,]
                {
                    { 32, 4, 7 },
                    { 33, 9, 7 },
                    { 35, 1, 2 },
                    { 36, 3, 2 },
                    { 37, 8, 2 },
                    { 38, 9, 2 },
                    { 34, 10, 7 },
                    { 39, 10, 2 }
                });
        }
    }
}
