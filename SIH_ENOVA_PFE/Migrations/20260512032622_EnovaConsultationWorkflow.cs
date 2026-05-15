using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class EnovaConsultationWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Result",
                table: "RequestedExams",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResultUpdatedAtUtc",
                table: "RequestedExams",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "RequestedExams",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "Demandé");

            migrationBuilder.AddColumn<string>(
                name: "Frequency",
                table: "PrescriptionItems",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentTreatments",
                table: "Patients",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SurgicalHistory",
                table: "Patients",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConsultationStatus",
                table: "PatientAdmissions",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "En attente");

            migrationBuilder.AddColumn<string>(
                name: "DiagnosticSeverity",
                table: "Consultations",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Symptoms",
                table: "Consultations",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SpecialistOpinionRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConsultationId = table.Column<int>(type: "int", nullable: false),
                    RequestedServiceHospitalId = table.Column<int>(type: "int", nullable: true),
                    RequestedDoctorId = table.Column<int>(type: "int", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Response = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    RequestedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RespondedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpecialistOpinionRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpecialistOpinionRequests_Consultations_ConsultationId",
                        column: x => x.ConsultationId,
                        principalTable: "Consultations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SpecialistOpinionRequests_Doctors_RequestedDoctorId",
                        column: x => x.RequestedDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpecialistOpinionRequests_ServiceHospitals_RequestedServiceHospitalId",
                        column: x => x.RequestedServiceHospitalId,
                        principalTable: "ServiceHospitals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SpecialistOpinionRequests_ConsultationId",
                table: "SpecialistOpinionRequests",
                column: "ConsultationId");

            migrationBuilder.CreateIndex(
                name: "IX_SpecialistOpinionRequests_RequestedDoctorId",
                table: "SpecialistOpinionRequests",
                column: "RequestedDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_SpecialistOpinionRequests_RequestedServiceHospitalId",
                table: "SpecialistOpinionRequests",
                column: "RequestedServiceHospitalId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SpecialistOpinionRequests");

            migrationBuilder.DropColumn(
                name: "Result",
                table: "RequestedExams");

            migrationBuilder.DropColumn(
                name: "ResultUpdatedAtUtc",
                table: "RequestedExams");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "RequestedExams");

            migrationBuilder.DropColumn(
                name: "Frequency",
                table: "PrescriptionItems");

            migrationBuilder.DropColumn(
                name: "CurrentTreatments",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "SurgicalHistory",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "ConsultationStatus",
                table: "PatientAdmissions");

            migrationBuilder.DropColumn(
                name: "DiagnosticSeverity",
                table: "Consultations");

            migrationBuilder.DropColumn(
                name: "Symptoms",
                table: "Consultations");
        }
    }
}
