using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class PatientOptionalIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Patients_EtablissementId_Cin",
                table: "Patients");

            migrationBuilder.AlterColumn<string>(
                name: "Cin",
                table: "Patients",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<string>(
                name: "IdentityReference",
                table: "Patients",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdentityType",
                table: "Patients",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_EtablissementId_Cin",
                table: "Patients",
                columns: new[] { "EtablissementId", "Cin" },
                unique: true,
                filter: "[Cin] IS NOT NULL AND [Cin] <> N''");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_EtablissementId_IdentityType_IdentityReference",
                table: "Patients",
                columns: new[] { "EtablissementId", "IdentityType", "IdentityReference" },
                unique: true,
                filter: "[IdentityReference] IS NOT NULL AND [IdentityType] = N'Passport'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Patients_EtablissementId_Cin",
                table: "Patients");

            migrationBuilder.DropIndex(
                name: "IX_Patients_EtablissementId_IdentityType_IdentityReference",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "IdentityReference",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "IdentityType",
                table: "Patients");

            migrationBuilder.AlterColumn<string>(
                name: "Cin",
                table: "Patients",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Patients_EtablissementId_Cin",
                table: "Patients",
                columns: new[] { "EtablissementId", "Cin" },
                unique: true);
        }
    }
}
