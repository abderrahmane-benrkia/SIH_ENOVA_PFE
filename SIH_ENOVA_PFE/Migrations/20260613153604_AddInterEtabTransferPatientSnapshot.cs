using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class AddInterEtabTransferPatientSnapshot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PatientCinSnapshot",
                table: "PatientInterEtabTransfers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PatientDisplayName",
                table: "PatientInterEtabTransfers",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE t
                SET
                    PatientDisplayName = NULLIF(LTRIM(RTRIM(CONCAT(p.FirstName, ' ', p.LastName))), ''),
                    PatientCinSnapshot = NULLIF(LTRIM(RTRIM(p.Cin)), '')
                FROM PatientInterEtabTransfers t
                INNER JOIN Patients p ON p.Id = t.PatientId
                WHERE t.PatientDisplayName IS NULL OR t.PatientCinSnapshot IS NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PatientCinSnapshot",
                table: "PatientInterEtabTransfers");

            migrationBuilder.DropColumn(
                name: "PatientDisplayName",
                table: "PatientInterEtabTransfers");
        }
    }
}
