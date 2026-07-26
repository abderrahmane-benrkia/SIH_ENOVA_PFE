using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class ConsultationInterEtabTransferSheets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleMissions_Etablissements_DestinationEtablissementId",
                table: "VehicleMissions",
                column: "DestinationEtablissementId",
                principalTable: "Etablissements",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleMissions_Etablissements_OriginEtablissementId",
                table: "VehicleMissions",
                column: "OriginEtablissementId",
                principalTable: "Etablissements",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleMissions_Patients_PatientId",
                table: "VehicleMissions",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id");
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

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleMissions_Etablissements_DestinationEtablissementId",
                table: "VehicleMissions",
                column: "DestinationEtablissementId",
                principalTable: "Etablissements",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleMissions_Etablissements_OriginEtablissementId",
                table: "VehicleMissions",
                column: "OriginEtablissementId",
                principalTable: "Etablissements",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleMissions_Patients_PatientId",
                table: "VehicleMissions",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
