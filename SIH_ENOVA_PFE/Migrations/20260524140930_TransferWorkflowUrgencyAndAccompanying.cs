using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class TransferWorkflowUrgencyAndAccompanying : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UrgencyLevel",
                table: "PatientInterEtabTransfers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AccompanyingRole",
                table: "InterEtabTransferNurseSheets",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "AccompanyingUserId",
                table: "InterEtabTransferNurseSheets",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InterEtabTransferNurseSheets_AccompanyingUserId",
                table: "InterEtabTransferNurseSheets",
                column: "AccompanyingUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_InterEtabTransferNurseSheets_Users_AccompanyingUserId",
                table: "InterEtabTransferNurseSheets",
                column: "AccompanyingUserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InterEtabTransferNurseSheets_Users_AccompanyingUserId",
                table: "InterEtabTransferNurseSheets");

            migrationBuilder.DropIndex(
                name: "IX_InterEtabTransferNurseSheets_AccompanyingUserId",
                table: "InterEtabTransferNurseSheets");

            migrationBuilder.DropColumn(
                name: "UrgencyLevel",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropColumn(
                name: "AccompanyingRole",
                table: "InterEtabTransferNurseSheets");

            migrationBuilder.DropColumn(
                name: "AccompanyingUserId",
                table: "InterEtabTransferNurseSheets");
        }
    }
}
