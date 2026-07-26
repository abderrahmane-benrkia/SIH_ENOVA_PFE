using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class AddInterEtabTransferValidationWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DecisionAtUtc",
                table: "PatientInterEtabTransfers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DecisionByUserId",
                table: "PatientInterEtabTransfers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecisionNotes",
                table: "PatientInterEtabTransfers",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DestinationServiceHospitalId",
                table: "PatientInterEtabTransfers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MissionCreatedByUserId",
                table: "PatientInterEtabTransfers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefusalReason",
                table: "PatientInterEtabTransfers",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "PatientInterEtabTransfers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidationRequestedAtUtc",
                table: "PatientInterEtabTransfers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ValidationRequestedByUserId",
                table: "PatientInterEtabTransfers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "InterEtabTransferAttachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransferId = table.Column<int>(type: "int", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InterEtabTransferAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterEtabTransferAttachments_PatientInterEtabTransfers_TransferId",
                        column: x => x.TransferId,
                        principalTable: "PatientInterEtabTransfers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InterEtabTransferAttachments_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_DecisionByUserId",
                table: "PatientInterEtabTransfers",
                column: "DecisionByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_DestinationServiceHospitalId",
                table: "PatientInterEtabTransfers",
                column: "DestinationServiceHospitalId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_MissionCreatedByUserId",
                table: "PatientInterEtabTransfers",
                column: "MissionCreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInterEtabTransfers_ValidationRequestedByUserId",
                table: "PatientInterEtabTransfers",
                column: "ValidationRequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_InterEtabTransferAttachments_CreatedByUserId",
                table: "InterEtabTransferAttachments",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_InterEtabTransferAttachments_TransferId",
                table: "InterEtabTransferAttachments",
                column: "TransferId");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientInterEtabTransfers_ServiceHospitals_DestinationServiceHospitalId",
                table: "PatientInterEtabTransfers",
                column: "DestinationServiceHospitalId",
                principalTable: "ServiceHospitals",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientInterEtabTransfers_Users_DecisionByUserId",
                table: "PatientInterEtabTransfers",
                column: "DecisionByUserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientInterEtabTransfers_Users_MissionCreatedByUserId",
                table: "PatientInterEtabTransfers",
                column: "MissionCreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientInterEtabTransfers_Users_ValidationRequestedByUserId",
                table: "PatientInterEtabTransfers",
                column: "ValidationRequestedByUserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PatientInterEtabTransfers_ServiceHospitals_DestinationServiceHospitalId",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientInterEtabTransfers_Users_DecisionByUserId",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientInterEtabTransfers_Users_MissionCreatedByUserId",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientInterEtabTransfers_Users_ValidationRequestedByUserId",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropTable(
                name: "InterEtabTransferAttachments");

            migrationBuilder.DropIndex(
                name: "IX_PatientInterEtabTransfers_DecisionByUserId",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropIndex(
                name: "IX_PatientInterEtabTransfers_DestinationServiceHospitalId",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropIndex(
                name: "IX_PatientInterEtabTransfers_MissionCreatedByUserId",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropIndex(
                name: "IX_PatientInterEtabTransfers_ValidationRequestedByUserId",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropColumn(
                name: "DecisionAtUtc",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropColumn(
                name: "DecisionByUserId",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropColumn(
                name: "DecisionNotes",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropColumn(
                name: "DestinationServiceHospitalId",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropColumn(
                name: "MissionCreatedByUserId",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropColumn(
                name: "RefusalReason",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropColumn(
                name: "ValidationRequestedAtUtc",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropColumn(
                name: "ValidationRequestedByUserId",
                table: "PatientInterEtabTransfers");
        }
    }
}
