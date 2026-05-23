using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class VehicleMissionHospitalStayLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HospitalStayId",
                table: "VehicleMissions",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "VehicleMissions",
                keyColumn: "Id",
                keyValue: 1,
                column: "HospitalStayId",
                value: null);

            migrationBuilder.UpdateData(
                table: "VehicleMissions",
                keyColumn: "Id",
                keyValue: 2,
                column: "HospitalStayId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleMissions_HospitalStayId",
                table: "VehicleMissions",
                column: "HospitalStayId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleMissions_HospitalStays_HospitalStayId",
                table: "VehicleMissions",
                column: "HospitalStayId",
                principalTable: "HospitalStays",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehicleMissions_HospitalStays_HospitalStayId",
                table: "VehicleMissions");

            migrationBuilder.DropIndex(
                name: "IX_VehicleMissions_HospitalStayId",
                table: "VehicleMissions");

            migrationBuilder.DropColumn(
                name: "HospitalStayId",
                table: "VehicleMissions");
        }
    }
}
