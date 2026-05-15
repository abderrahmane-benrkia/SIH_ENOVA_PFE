using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class AdvancedAccessAdmin_ModuleCatalogExtensions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Name", "Route" },
                values: new object[,]
                {
                    { 11, "Tableau de Bord", "/menu" },
                    { 12, "Patients", "/patients" },
                    { 13, "Admissions", "/mod/admissions" },
                    { 14, "Gestion RDV", "/mod/rdv" },
                    { 15, "Rapports", "/mod/rapports" },
                    { 16, "Dossier Médical", "/mod/dossier-medical" },
                    { 17, "Facturation (gestion)", "/mod/facturation/gestion" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(table: "Modules", keyColumn: "Id", keyValue: 11);
            migrationBuilder.DeleteData(table: "Modules", keyColumn: "Id", keyValue: 12);
            migrationBuilder.DeleteData(table: "Modules", keyColumn: "Id", keyValue: 13);
            migrationBuilder.DeleteData(table: "Modules", keyColumn: "Id", keyValue: 14);
            migrationBuilder.DeleteData(table: "Modules", keyColumn: "Id", keyValue: 15);
            migrationBuilder.DeleteData(table: "Modules", keyColumn: "Id", keyValue: 16);
            migrationBuilder.DeleteData(table: "Modules", keyColumn: "Id", keyValue: 17);
        }
    }
}
