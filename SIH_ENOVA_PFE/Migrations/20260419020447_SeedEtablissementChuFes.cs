using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class SeedEtablissementChuFes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Etablissements",
                columns: new[] { "Id", "Address", "City", "Code", "DeletedAt", "IsActive", "IsDeleted", "Name", "Phone", "Type" },
                values: new object[] { 4, "Quartier médical", "Fès", "CHU_FES", null, true, false, "CHU Fès", "+212-5-35-00-00-00", "CHU" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Etablissements",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
