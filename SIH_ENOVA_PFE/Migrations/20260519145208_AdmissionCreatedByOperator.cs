using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class AdmissionCreatedByOperator : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ForfaitApplied",
                table: "PatientAdmissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ForfaitAppliedAt",
                table: "PatientAdmissions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "PatientAdmissions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientAdmissions_CreatedByUserId",
                table: "PatientAdmissions",
                column: "CreatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientAdmissions_Users_CreatedByUserId",
                table: "PatientAdmissions",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PatientAdmissions_Users_CreatedByUserId",
                table: "PatientAdmissions");

            migrationBuilder.DropIndex(
                name: "IX_PatientAdmissions_CreatedByUserId",
                table: "PatientAdmissions");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "PatientAdmissions");

            migrationBuilder.DropColumn(
                name: "ForfaitApplied",
                table: "PatientAdmissions");

            migrationBuilder.DropColumn(
                name: "ForfaitAppliedAt",
                table: "PatientAdmissions");
        }
    }
}
