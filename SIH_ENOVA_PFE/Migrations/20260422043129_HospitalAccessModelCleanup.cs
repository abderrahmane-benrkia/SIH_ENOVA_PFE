using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class HospitalAccessModelCleanup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                value: "Pôle accueil & orientation");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Administratif");

            migrationBuilder.UpdateData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Service d'Accueil et Admission (SAA)");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "FirstName", "FullName", "LastName" },
                values: new object[] { "Karim", "Karim Guichet", "Guichet" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "Régie Centrale");

            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 7,
                column: "Name",
                value: "Unité SAA");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Agent");

            migrationBuilder.UpdateData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "SAA");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "FirstName", "FullName", "LastName" },
                values: new object[] { "Agent", "Agent Régie", "Régie" });
        }
    }
}
