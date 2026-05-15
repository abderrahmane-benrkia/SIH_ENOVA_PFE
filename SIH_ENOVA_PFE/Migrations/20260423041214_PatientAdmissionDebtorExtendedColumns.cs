using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class PatientAdmissionDebtorExtendedColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssureNom",
                table: "PatientAdmissions",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Convention",
                table: "PatientAdmissions",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroImmatriculation",
                table: "PatientAdmissions",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssureNom",
                table: "PatientAdmissions");

            migrationBuilder.DropColumn(
                name: "Convention",
                table: "PatientAdmissions");

            migrationBuilder.DropColumn(
                name: "NumeroImmatriculation",
                table: "PatientAdmissions");
        }
    }
}
