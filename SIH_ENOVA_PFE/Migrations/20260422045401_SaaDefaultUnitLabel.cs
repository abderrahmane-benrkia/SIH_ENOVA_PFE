using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class SaaDefaultUnitLabel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 7,
                column: "Name",
                value: "SAA");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 7,
                column: "Name",
                value: "Pôle accueil & orientation");
        }
    }
}
