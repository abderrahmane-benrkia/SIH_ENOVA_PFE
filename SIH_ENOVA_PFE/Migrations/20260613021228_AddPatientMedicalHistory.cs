using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class AddPatientMedicalHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PatientClinicalRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    RecordType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    ResultText = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    RecordDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SourceConsultationId = table.Column<int>(type: "int", nullable: true),
                    SourceAdmissionId = table.Column<int>(type: "int", nullable: true),
                    SourceHospitalStayId = table.Column<int>(type: "int", nullable: true),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientClinicalRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientClinicalRecords_Consultations_SourceConsultationId",
                        column: x => x.SourceConsultationId,
                        principalTable: "Consultations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PatientClinicalRecords_HospitalStays_SourceHospitalStayId",
                        column: x => x.SourceHospitalStayId,
                        principalTable: "HospitalStays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PatientClinicalRecords_PatientAdmissions_SourceAdmissionId",
                        column: x => x.SourceAdmissionId,
                        principalTable: "PatientAdmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PatientClinicalRecords_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientClinicalRecords_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PatientMedicalHistoryEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Details = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RecordedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResolvedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RecordedByUserId = table.Column<int>(type: "int", nullable: true),
                    UpdatedByUserId = table.Column<int>(type: "int", nullable: true),
                    SourceAdmissionId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientMedicalHistoryEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientMedicalHistoryEntries_PatientAdmissions_SourceAdmissionId",
                        column: x => x.SourceAdmissionId,
                        principalTable: "PatientAdmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PatientMedicalHistoryEntries_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientMedicalHistoryEntries_Users_RecordedByUserId",
                        column: x => x.RecordedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PatientClinicalRecords_CreatedByUserId",
                table: "PatientClinicalRecords",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientClinicalRecords_PatientId_RecordType",
                table: "PatientClinicalRecords",
                columns: new[] { "PatientId", "RecordType" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientClinicalRecords_SourceAdmissionId",
                table: "PatientClinicalRecords",
                column: "SourceAdmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientClinicalRecords_SourceConsultationId",
                table: "PatientClinicalRecords",
                column: "SourceConsultationId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientClinicalRecords_SourceHospitalStayId",
                table: "PatientClinicalRecords",
                column: "SourceHospitalStayId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientMedicalHistoryEntries_PatientId_Category_Status",
                table: "PatientMedicalHistoryEntries",
                columns: new[] { "PatientId", "Category", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientMedicalHistoryEntries_RecordedByUserId",
                table: "PatientMedicalHistoryEntries",
                column: "RecordedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientMedicalHistoryEntries_SourceAdmissionId",
                table: "PatientMedicalHistoryEntries",
                column: "SourceAdmissionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PatientClinicalRecords");

            migrationBuilder.DropTable(
                name: "PatientMedicalHistoryEntries");
        }
    }
}
