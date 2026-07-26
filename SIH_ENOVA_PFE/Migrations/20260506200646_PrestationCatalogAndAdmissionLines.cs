using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class PrestationCatalogAndAdmissionLines : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TotalGlobal",
                table: "PatientAdmissions",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "PrestationCatalogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EtablissementId = table.Column<int>(type: "int", nullable: false),
                    ServiceHospitalId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Label = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrestationCatalogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrestationCatalogs_Etablissements_EtablissementId",
                        column: x => x.EtablissementId,
                        principalTable: "Etablissements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrestationCatalogs_ServiceHospitals_ServiceHospitalId",
                        column: x => x.ServiceHospitalId,
                        principalTable: "ServiceHospitals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AdmissionPrestations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientAdmissionId = table.Column<int>(type: "int", nullable: false),
                    PrestationCatalogId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdmissionPrestations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdmissionPrestations_PatientAdmissions_PatientAdmissionId",
                        column: x => x.PatientAdmissionId,
                        principalTable: "PatientAdmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AdmissionPrestations_PrestationCatalogs_PrestationCatalogId",
                        column: x => x.PrestationCatalogId,
                        principalTable: "PrestationCatalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionPrestations_PatientAdmissionId",
                table: "AdmissionPrestations",
                column: "PatientAdmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionPrestations_PrestationCatalogId",
                table: "AdmissionPrestations",
                column: "PrestationCatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_PrestationCatalogs_EtablissementId_Code",
                table: "PrestationCatalogs",
                columns: new[] { "EtablissementId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrestationCatalogs_ServiceHospitalId",
                table: "PrestationCatalogs",
                column: "ServiceHospitalId");

            // Catalogue exemple (par établissement seedé) — codes uniques par (EtablissementId, Code).
            var catalogRows = new (string Code, string Label, int ServiceHospitalId, decimal Price)[]
            {
                ("ORL-CONS", "Consultation ORL", 2, 250m),
                ("CARDIO-CONS", "Consultation Cardiologie", 2, 300m),
                ("RADIO-RX", "Radiographie", 11, 400m),
                ("LAB-AB", "Analyse biologique", 10, 150m),
                ("MED-INJ", "Injection", 2, 80m),
                ("RADIO-ECHO", "Échographie", 11, 500m),
                ("MED-HOSP-J", "Hospitalisation (journée)", 2, 1200m),
            };

            foreach (var etabId in new[] { 1, 2, 3, 4 })
            {
                foreach (var row in catalogRows)
                {
                    migrationBuilder.InsertData(
                        table: "PrestationCatalogs",
                        columns: new[] { "EtablissementId", "ServiceHospitalId", "Code", "Label", "UnitPrice", "IsActive" },
                        values: new object[] { etabId, row.ServiceHospitalId, row.Code, row.Label, row.Price, true });
                }
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdmissionPrestations");

            migrationBuilder.DropTable(
                name: "PrestationCatalogs");

            migrationBuilder.DropColumn(
                name: "TotalGlobal",
                table: "PatientAdmissions");
        }
    }
}
