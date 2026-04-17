using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class SeedTestMenuUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 4, "Infirmier Chef" },
                    { 5, "Infirmier" }
                });

            migrationBuilder.InsertData(
                table: "ServiceHospitals",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 2, "Médecin" },
                    { 3, "SAA" },
                    { 4, "Pharmacie" },
                    { 5, "Chirurgie" }
                });

            migrationBuilder.InsertData(
                table: "HospitalUnits",
                columns: new[] { "Id", "Name", "ServiceHospitalId" },
                values: new object[,]
                {
                    { 2, "Consultation", 2 },
                    { 3, "Hospitalisation", 2 },
                    { 4, "Régie", 3 },
                    { 5, "Stock", 4 },
                    { 6, "Bloc", 5 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "FullName", "HospitalUnitId", "IsActive", "PasswordHash", "RoleId", "ServiceHospitalId", "Username" },
                values: new object[,]
                {
                    { 2, "Dr Amine", 2, true, "PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co=", 3, 2, "medecin1" },
                    { 3, "Sara Chef", 3, true, "PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co=", 4, 2, "infirmierchef1" },
                    { 4, "Agent Régie", 4, true, "PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co=", 2, 3, "regie1" },
                    { 5, "Pharmacien Yassine", 5, true, "PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co=", 2, 4, "pharma1" },
                    { 6, "Omar Infirmier", 6, true, "PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co=", 5, 5, "infirmier1" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
