using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class AddConsultationInterEtabTransferSheetsSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PatientInterEtabTransfers_OriginAdmissionId",
                table: "PatientInterEtabTransfers");

            migrationBuilder.AddColumn<DateTime>(
                name: "DestinationNotifiedAtUtc",
                table: "PatientInterEtabTransfers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DispatchedAtUtc",
                table: "PatientInterEtabTransfers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpectedArrivalAtUtc",
                table: "PatientInterEtabTransfers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "InterEtabTransferAmbulanceSheets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransferId = table.Column<int>(type: "int", nullable: false),
                    ParamedicName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    ParamedicMatricule = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    DriverName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    VehicleId = table.Column<int>(type: "int", nullable: true),
                    Priority = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    VitalSignsAtDeparture = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EquipmentOnBoard = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TransportInstructions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PickupLocation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DepartureTimeUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EstimatedArrivalUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TransportObservations = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedByUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InterEtabTransferAmbulanceSheets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterEtabTransferAmbulanceSheets_PatientInterEtabTransfers_TransferId",
                        column: x => x.TransferId,
                        principalTable: "PatientInterEtabTransfers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InterEtabTransferAmbulanceSheets_Users_CompletedByUserId",
                        column: x => x.CompletedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InterEtabTransferAmbulanceSheets_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "InterEtabTransferNurseSheets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransferId = table.Column<int>(type: "int", nullable: false),
                    NurseName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    NurseMatricule = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    DiagnosisSummary = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TreatmentInProgress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AllergiesAndAlerts = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    MonitoringDuringTransport = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ClinicalHandoverNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DestinationServiceContact = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedByUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InterEtabTransferNurseSheets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterEtabTransferNurseSheets_PatientInterEtabTransfers_TransferId",
                        column: x => x.TransferId,
                        principalTable: "PatientInterEtabTransfers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InterEtabTransferNurseSheets_Users_CompletedByUserId",
                        column: x => x.CompletedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_OriginAdmissionId_Status",
                table: "PatientInterEtabTransfers",
                columns: new[] { "OriginAdmissionId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_InterEtabTransferAmbulanceSheets_CompletedByUserId",
                table: "InterEtabTransferAmbulanceSheets",
                column: "CompletedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_InterEtabTransferAmbulanceSheets_TransferId",
                table: "InterEtabTransferAmbulanceSheets",
                column: "TransferId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InterEtabTransferAmbulanceSheets_VehicleId",
                table: "InterEtabTransferAmbulanceSheets",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_InterEtabTransferNurseSheets_CompletedByUserId",
                table: "InterEtabTransferNurseSheets",
                column: "CompletedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_InterEtabTransferNurseSheets_TransferId",
                table: "InterEtabTransferNurseSheets",
                column: "TransferId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InterEtabTransferAmbulanceSheets");

            migrationBuilder.DropTable(
                name: "InterEtabTransferNurseSheets");

            migrationBuilder.DropIndex(
                name: "IX_PatientInterEtabTransfers_OriginAdmissionId_Status",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropColumn(
                name: "DestinationNotifiedAtUtc",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropColumn(
                name: "DispatchedAtUtc",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropColumn(
                name: "ExpectedArrivalAtUtc",
                table: "PatientInterEtabTransfers");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_OriginAdmissionId",
                table: "PatientInterEtabTransfers",
                column: "OriginAdmissionId");
        }
    }
}
