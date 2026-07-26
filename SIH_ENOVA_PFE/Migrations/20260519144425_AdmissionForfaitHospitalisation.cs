using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class AdmissionForfaitHospitalisation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionAdvances_Users_CreatedByUserId",
                table: "AdmissionAdvances");

            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionStayLines_PatientAdmissions_PatientAdmissionId",
                table: "AdmissionStayLines");

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionAdvances_Users_CreatedByUserId",
                table: "AdmissionAdvances",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionStayLines_PatientAdmissions_PatientAdmissionId",
                table: "AdmissionStayLines",
                column: "PatientAdmissionId",
                principalTable: "PatientAdmissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionAdvances_Users_CreatedByUserId",
                table: "AdmissionAdvances");

            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionStayLines_PatientAdmissions_PatientAdmissionId",
                table: "AdmissionStayLines");

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionAdvances_Users_CreatedByUserId",
                table: "AdmissionAdvances",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionStayLines_PatientAdmissions_PatientAdmissionId",
                table: "AdmissionStayLines",
                column: "PatientAdmissionId",
                principalTable: "PatientAdmissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
