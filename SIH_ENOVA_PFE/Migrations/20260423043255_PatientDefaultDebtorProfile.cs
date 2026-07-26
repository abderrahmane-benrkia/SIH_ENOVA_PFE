using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class PatientDefaultDebtorProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DefaultAssureNom",
                table: "Patients",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DefaultConvention",
                table: "Patients",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DefaultDebtorType",
                table: "Patients",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DefaultNumeroImmatriculation",
                table: "Patients",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DefaultOrganisme",
                table: "Patients",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultAssureNom",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "DefaultConvention",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "DefaultDebtorType",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "DefaultNumeroImmatriculation",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "DefaultOrganisme",
                table: "Patients");
        }
    }
}
