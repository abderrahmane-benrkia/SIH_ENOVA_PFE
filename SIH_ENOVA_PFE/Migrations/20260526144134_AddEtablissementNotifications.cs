using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class AddEtablissementNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EtablissementNotifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DestinationEtablissementId = table.Column<int>(type: "int", nullable: false),
                    OriginEtablissementId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    TargetModule = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    TransferId = table.Column<int>(type: "int", nullable: true),
                    VehicleMissionId = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    DispatchedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpectedArrivalAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReadAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReadByUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EtablissementNotifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EtablissementNotifications_Etablissements_DestinationEtablissementId",
                        column: x => x.DestinationEtablissementId,
                        principalTable: "Etablissements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EtablissementNotifications_Etablissements_OriginEtablissementId",
                        column: x => x.OriginEtablissementId,
                        principalTable: "Etablissements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EtablissementNotifications_PatientInterEtabTransfers_TransferId",
                        column: x => x.TransferId,
                        principalTable: "PatientInterEtabTransfers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_EtablissementNotifications_Users_ReadByUserId",
                        column: x => x.ReadByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EtablissementNotifications_VehicleMissions_VehicleMissionId",
                        column: x => x.VehicleMissionId,
                        principalTable: "VehicleMissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EtablissementNotifications_DestinationEtablissementId_ReadAtUtc_CreatedAtUtc",
                table: "EtablissementNotifications",
                columns: new[] { "DestinationEtablissementId", "ReadAtUtc", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_EtablissementNotifications_OriginEtablissementId",
                table: "EtablissementNotifications",
                column: "OriginEtablissementId");

            migrationBuilder.CreateIndex(
                name: "IX_EtablissementNotifications_ReadByUserId",
                table: "EtablissementNotifications",
                column: "ReadByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EtablissementNotifications_TransferId",
                table: "EtablissementNotifications",
                column: "TransferId");

            migrationBuilder.CreateIndex(
                name: "IX_EtablissementNotifications_VehicleMissionId",
                table: "EtablissementNotifications",
                column: "VehicleMissionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EtablissementNotifications");
        }
    }
}
