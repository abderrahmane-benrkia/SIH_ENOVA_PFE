using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class AddUserServiceAndUnit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HospitalUnitId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ServiceHospitalId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "HospitalUnits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    ServiceHospitalId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalUnits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HospitalUnits_ServiceHospitals_ServiceHospitalId",
                        column: x => x.ServiceHospitalId,
                        principalTable: "ServiceHospitals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "ServiceHospitals",
                columns: new[] { "Id", "Name" },
                values: new object[] { 1, "Administration" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "HospitalUnitId", "ServiceHospitalId" },
                values: new object[] { 1, 1 });

            migrationBuilder.InsertData(
                table: "HospitalUnits",
                columns: new[] { "Id", "Name", "ServiceHospitalId" },
                values: new object[] { 1, "Unité Centrale", 1 });

            migrationBuilder.CreateIndex(
                name: "IX_Users_HospitalUnitId",
                table: "Users",
                column: "HospitalUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_ServiceHospitalId",
                table: "Users",
                column: "ServiceHospitalId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalUnits_ServiceHospitalId_Name",
                table: "HospitalUnits",
                columns: new[] { "ServiceHospitalId", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_HospitalUnits_HospitalUnitId",
                table: "Users",
                column: "HospitalUnitId",
                principalTable: "HospitalUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_ServiceHospitals_ServiceHospitalId",
                table: "Users",
                column: "ServiceHospitalId",
                principalTable: "ServiceHospitals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_HospitalUnits_HospitalUnitId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_ServiceHospitals_ServiceHospitalId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "HospitalUnits");

            migrationBuilder.DropIndex(
                name: "IX_Users_HospitalUnitId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_ServiceHospitalId",
                table: "Users");

            migrationBuilder.DeleteData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "HospitalUnitId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ServiceHospitalId",
                table: "Users");
        }
    }
}
