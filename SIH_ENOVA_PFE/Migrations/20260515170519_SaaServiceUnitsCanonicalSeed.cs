using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class SaaServiceUnitsCanonicalSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "Régie");

            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 7,
                column: "Name",
                value: "SAA");

            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 38,
                column: "Name",
                value: "Recouvrement");

            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 39,
                column: "Name",
                value: "RDV");

            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 40,
                column: "Name",
                value: "Accueil (archivé)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "Guichet — encaissement & accueil");

            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 7,
                column: "Name",
                value: "Admission");

            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 38,
                column: "Name",
                value: "Admission");

            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 39,
                column: "Name",
                value: "Facturation");

            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 40,
                column: "Name",
                value: "Accueil");
        }
    }
}
