using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class ExpandHospitalServicesAndUnitsAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(table: "ServiceHospitals", columns: new[] { "Id", "Name" }, values: new object[] { 12, "ORL" });
            migrationBuilder.InsertData(table: "ServiceHospitals", columns: new[] { "Id", "Name" }, values: new object[] { 13, "Pédiatrie" });
            migrationBuilder.InsertData(table: "ServiceHospitals", columns: new[] { "Id", "Name" }, values: new object[] { 14, "Cardiologie" });
            migrationBuilder.InsertData(table: "ServiceHospitals", columns: new[] { "Id", "Name" }, values: new object[] { 15, "Ophtalmologie" });
            migrationBuilder.InsertData(table: "ServiceHospitals", columns: new[] { "Id", "Name" }, values: new object[] { 16, "Dermatologie" });
            migrationBuilder.InsertData(table: "ServiceHospitals", columns: new[] { "Id", "Name" }, values: new object[] { 17, "Neurologie" });
            migrationBuilder.InsertData(table: "ServiceHospitals", columns: new[] { "Id", "Name" }, values: new object[] { 18, "Pneumologie" });
            migrationBuilder.InsertData(table: "ServiceHospitals", columns: new[] { "Id", "Name" }, values: new object[] { 19, "Gastro-entérologie" });
            migrationBuilder.InsertData(table: "ServiceHospitals", columns: new[] { "Id", "Name" }, values: new object[] { 20, "Traumatologie" });
            migrationBuilder.InsertData(table: "ServiceHospitals", columns: new[] { "Id", "Name" }, values: new object[] { 21, "Réanimation" });

            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 18, "Consultation", 12 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 19, "Hospitalisation", 12 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 20, "Consultation", 13 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 21, "Hospitalisation", 13 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 22, "Consultation", 14 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 23, "Hospitalisation", 14 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 24, "Consultation", 15 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 25, "Hospitalisation", 15 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 26, "Consultation", 16 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 27, "Hospitalisation", 16 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 28, "Consultation", 17 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 29, "Hospitalisation", 17 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 30, "Consultation", 18 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 31, "Hospitalisation", 18 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 32, "Consultation", 19 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 33, "Hospitalisation", 19 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 34, "Consultation", 20 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 35, "Hospitalisation", 20 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 36, "Consultation", 21 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 37, "Hospitalisation", 21 });

            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 38, "Admission", 3 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 39, "Facturation", 3 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 40, "Accueil", 3 });

            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 41, "Consultation", 5 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 42, "Hospitalisation", 5 });

            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 43, "Pharmacie", 4 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 44, "Administration", 1 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 45, "Urgences", 7 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 46, "Bloc", 8 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 47, "Biologie Médicale", 10 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 48, "Radiologie", 11 });

            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 49, "Consultation", 9 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 50, "Hospitalisation", 9 });
            migrationBuilder.InsertData(table: "HospitalUnits", columns: new[] { "Id", "Name", "ServiceHospitalId" }, values: new object[] { 51, "Accouchement", 9 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var id = 51; id >= 18; id--)
            {
                migrationBuilder.DeleteData(table: "HospitalUnits", keyColumn: "Id", keyValue: id);
            }

            for (var id = 21; id >= 12; id--)
            {
                migrationBuilder.DeleteData(table: "ServiceHospitals", keyColumn: "Id", keyValue: id);
            }
        }
    }
}
