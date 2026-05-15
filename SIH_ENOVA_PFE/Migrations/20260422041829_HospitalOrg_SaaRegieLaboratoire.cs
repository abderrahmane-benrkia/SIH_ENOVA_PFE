using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class HospitalOrg_SaaRegieLaboratoire : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Réaffecter avant suppression FK (toute base ayant encore le service « Régie » id 6)
            migrationBuilder.Sql(
                """
                UPDATE [Users] SET [ServiceHospitalId] = 3 WHERE [ServiceHospitalId] = 6;
                UPDATE [HospitalUnits] SET [ServiceHospitalId] = 3 WHERE [ServiceHospitalId] = 6;
                """);

            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 4,
                column: "ServiceHospitalId",
                value: 3);

            migrationBuilder.DeleteData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.InsertData(
                table: "ServiceHospitals",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 9, "Maternité" },
                    { 10, "Laboratoire" }
                });

            migrationBuilder.InsertData(
                table: "HospitalUnits",
                columns: new[] { "Id", "Name", "ServiceHospitalId" },
                values: new object[,]
                {
                    { 9, "Bloc maternité", 9 },
                    { 10, "Laboratoire central", 10 }
                });

            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Name", "Route" },
                values: new object[] { 18, "Laboratoire", "/mod/laboratoire" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM [UserModules] WHERE [ModuleId] = 18;");

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.InsertData(
                table: "ServiceHospitals",
                columns: new[] { "Id", "Name" },
                values: new object[] { 6, "Régie" });

            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 4,
                column: "ServiceHospitalId",
                value: 6);

            migrationBuilder.Sql(
                """
                UPDATE [Users] SET [ServiceHospitalId] = 6 WHERE [ServiceHospitalId] = 3 AND [Id] IN (4, 13);
                """);
        }
    }
}
