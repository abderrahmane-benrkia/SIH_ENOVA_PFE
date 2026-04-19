using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdminLocalTangerRabat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Cin", "CreatedAt", "Email", "EtablissementId", "ExpirationDate", "FirstName", "FullName", "HospitalUnitId", "IsActive", "LastName", "PasswordHash", "Phone", "RoleId", "ServiceHospitalId", "Username" },
                values: new object[,]
                {
                    { 9, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin.tanger@chu.ma", 2, null, "Admin", "Admin CHU Tanger", 1, true, "CHU Tanger", "PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$fCJgWABMwZBr/qTA7amX3D7ZhHF3IlGvUxx2jdlR8co=", null, 1, 1, "admin_tanger" },
                    { 10, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin.rabat@hopital.ma", 3, null, "Admin", "Admin Hôpital Rabat", 1, true, "Hôpital Rabat", "PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$fCJgWABMwZBr/qTA7amX3D7ZhHF3IlGvUxx2jdlR8co=", null, 1, 1, "admin_rabat" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
