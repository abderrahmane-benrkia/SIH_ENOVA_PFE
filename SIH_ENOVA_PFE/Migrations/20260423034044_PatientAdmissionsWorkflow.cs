using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class PatientAdmissionsWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PatientAdmissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    EtablissementId = table.Column<int>(type: "int", nullable: false),
                    AdmissionNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    ServiceHospitalId = table.Column<int>(type: "int", nullable: false),
                    HospitalUnitId = table.Column<int>(type: "int", nullable: false),
                    MotifAdmission = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TypeAdmission = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    RealAdmissionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TreatingDoctorId = table.Column<int>(type: "int", nullable: true),
                    PrescriberDoctorId = table.Column<int>(type: "int", nullable: true),
                    DebtorType = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Organisme = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Commentaire = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    TotalPatient = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalOrganisme = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentStatus = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    AdmissionStatus = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientAdmissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientAdmissions_Doctors_PrescriberDoctorId",
                        column: x => x.PrescriberDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientAdmissions_Doctors_TreatingDoctorId",
                        column: x => x.TreatingDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientAdmissions_Etablissements_EtablissementId",
                        column: x => x.EtablissementId,
                        principalTable: "Etablissements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientAdmissions_HospitalUnits_HospitalUnitId",
                        column: x => x.HospitalUnitId,
                        principalTable: "HospitalUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientAdmissions_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PatientAdmissions_ServiceHospitals_ServiceHospitalId",
                        column: x => x.ServiceHospitalId,
                        principalTable: "ServiceHospitals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "HospitalUnits",
                columns: new[] { "Id", "Name", "ServiceHospitalId" },
                values: new object[,]
                {
                    { 15, "Consultation maternité", 9 },
                    { 16, "Hospitalisation maternité", 9 },
                    { 17, "Biologie", 10 }
                });

            migrationBuilder.InsertData(
                table: "ServiceHospitals",
                columns: new[] { "Id", "Name" },
                values: new object[] { 11, "Radiologie" });

            migrationBuilder.InsertData(
                table: "HospitalUnits",
                columns: new[] { "Id", "Name", "ServiceHospitalId" },
                values: new object[,]
                {
                    { 11, "Echo", 11 },
                    { 12, "RX", 11 },
                    { 13, "TDM", 11 },
                    { 14, "IRM", 11 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PatientAdmissions_EtablissementId_AdmissionNumber",
                table: "PatientAdmissions",
                columns: new[] { "EtablissementId", "AdmissionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientAdmissions_HospitalUnitId",
                table: "PatientAdmissions",
                column: "HospitalUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAdmissions_PatientId_EtablissementId",
                table: "PatientAdmissions",
                columns: new[] { "PatientId", "EtablissementId" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientAdmissions_PrescriberDoctorId",
                table: "PatientAdmissions",
                column: "PrescriberDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAdmissions_ServiceHospitalId",
                table: "PatientAdmissions",
                column: "ServiceHospitalId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAdmissions_TreatingDoctorId",
                table: "PatientAdmissions",
                column: "TreatingDoctorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PatientAdmissions");

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 11);
        }
    }
}
