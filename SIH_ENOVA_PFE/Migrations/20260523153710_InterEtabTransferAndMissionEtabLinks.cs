using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class InterEtabTransferAndMissionEtabLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DestinationEtablissementId",
                table: "VehicleMissions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OriginEtablissementId",
                table: "VehicleMissions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PatientId",
                table: "VehicleMissions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransferReason",
                table: "VehicleMissions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "PecPercent",
                table: "AdmissionStayLines",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "PecComplementPercent",
                table: "AdmissionStayLines",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "PecPercent",
                table: "AdmissionPharmacyLines",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateTable(
                name: "PatientInterEtabTransfers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    OriginEtablissementId = table.Column<int>(type: "int", nullable: false),
                    DestinationEtablissementId = table.Column<int>(type: "int", nullable: false),
                    OriginAdmissionId = table.Column<int>(type: "int", nullable: true),
                    OriginHospitalStayId = table.Column<int>(type: "int", nullable: true),
                    DestinationAdmissionId = table.Column<int>(type: "int", nullable: true),
                    VehicleMissionId = table.Column<int>(type: "int", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ClinicalSummary = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    InitiatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InitiatedByUserId = table.Column<int>(type: "int", nullable: true),
                    ReceivedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReceivedByUserId = table.Column<int>(type: "int", nullable: true),
                    SimulationMarker = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientInterEtabTransfers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientInterEtabTransfers_Etablissements_DestinationEtablissementId",
                        column: x => x.DestinationEtablissementId,
                        principalTable: "Etablissements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientInterEtabTransfers_Etablissements_OriginEtablissementId",
                        column: x => x.OriginEtablissementId,
                        principalTable: "Etablissements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientInterEtabTransfers_HospitalStays_OriginHospitalStayId",
                        column: x => x.OriginHospitalStayId,
                        principalTable: "HospitalStays",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientInterEtabTransfers_PatientAdmissions_DestinationAdmissionId",
                        column: x => x.DestinationAdmissionId,
                        principalTable: "PatientAdmissions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientInterEtabTransfers_PatientAdmissions_OriginAdmissionId",
                        column: x => x.OriginAdmissionId,
                        principalTable: "PatientAdmissions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientInterEtabTransfers_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientInterEtabTransfers_Users_InitiatedByUserId",
                        column: x => x.InitiatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientInterEtabTransfers_Users_ReceivedByUserId",
                        column: x => x.ReceivedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientInterEtabTransfers_VehicleMissions_VehicleMissionId",
                        column: x => x.VehicleMissionId,
                        principalTable: "VehicleMissions",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "VehicleMissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DestinationEtablissementId", "OriginEtablissementId", "PatientId", "TransferReason" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "VehicleMissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DestinationEtablissementId", "OriginEtablissementId", "PatientId", "TransferReason" },
                values: new object[] { null, null, null, null });

            migrationBuilder.CreateIndex(
                name: "IX_VehicleMissions_DestinationEtablissementId",
                table: "VehicleMissions",
                column: "DestinationEtablissementId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleMissions_OriginEtablissementId",
                table: "VehicleMissions",
                column: "OriginEtablissementId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleMissions_PatientId",
                table: "VehicleMissions",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_DestinationAdmissionId",
                table: "PatientInterEtabTransfers",
                column: "DestinationAdmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_DestinationEtablissementId",
                table: "PatientInterEtabTransfers",
                column: "DestinationEtablissementId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_InitiatedByUserId",
                table: "PatientInterEtabTransfers",
                column: "InitiatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_OriginAdmissionId",
                table: "PatientInterEtabTransfers",
                column: "OriginAdmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_OriginEtablissementId",
                table: "PatientInterEtabTransfers",
                column: "OriginEtablissementId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_OriginHospitalStayId",
                table: "PatientInterEtabTransfers",
                column: "OriginHospitalStayId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_PatientId",
                table: "PatientInterEtabTransfers",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_ReceivedByUserId",
                table: "PatientInterEtabTransfers",
                column: "ReceivedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_SimulationMarker",
                table: "PatientInterEtabTransfers",
                column: "SimulationMarker",
                unique: true,
                filter: "[SimulationMarker] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_VehicleMissionId",
                table: "PatientInterEtabTransfers",
                column: "VehicleMissionId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleMissions_Etablissements_DestinationEtablissementId",
                table: "VehicleMissions",
                column: "DestinationEtablissementId",
                principalTable: "Etablissements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleMissions_Etablissements_OriginEtablissementId",
                table: "VehicleMissions",
                column: "OriginEtablissementId",
                principalTable: "Etablissements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleMissions_Patients_PatientId",
                table: "VehicleMissions",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehicleMissions_Etablissements_DestinationEtablissementId",
                table: "VehicleMissions");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleMissions_Etablissements_OriginEtablissementId",
                table: "VehicleMissions");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleMissions_Patients_PatientId",
                table: "VehicleMissions");

            migrationBuilder.DropTable(
                name: "PatientInterEtabTransfers");

            migrationBuilder.DropIndex(
                name: "IX_VehicleMissions_DestinationEtablissementId",
                table: "VehicleMissions");

            migrationBuilder.DropIndex(
                name: "IX_VehicleMissions_OriginEtablissementId",
                table: "VehicleMissions");

            migrationBuilder.DropIndex(
                name: "IX_VehicleMissions_PatientId",
                table: "VehicleMissions");

            migrationBuilder.DropColumn(
                name: "DestinationEtablissementId",
                table: "VehicleMissions");

            migrationBuilder.DropColumn(
                name: "OriginEtablissementId",
                table: "VehicleMissions");

            migrationBuilder.DropColumn(
                name: "PatientId",
                table: "VehicleMissions");

            migrationBuilder.DropColumn(
                name: "TransferReason",
                table: "VehicleMissions");

            migrationBuilder.AlterColumn<decimal>(
                name: "PecPercent",
                table: "AdmissionStayLines",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "PecComplementPercent",
                table: "AdmissionStayLines",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "PecPercent",
                table: "AdmissionPharmacyLines",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2);
        }
    }
}
