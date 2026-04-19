using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class NationalSihMultiEstablishment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Patients_Cin",
                table: "Patients");

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Users",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120);

            migrationBuilder.AddColumn<string>(
                name: "Cin",
                table: "Users",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Users",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EtablissementId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationDate",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "Users",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "Users",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Users",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Patients",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "EtablissementId",
                table: "Patients",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ActionDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Etablissements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    City = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Type = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etablissements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LoginHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IPAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoginHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoginHistories_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Modules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Route = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoleModules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ModuleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleModules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleModules_Modules_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "Modules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoleModules_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Etablissements",
                columns: new[] { "Id", "Address", "City", "Code", "IsActive", "Name", "Phone", "Type" },
                values: new object[,]
                {
                    { 1, "Centre-ville", "Oujda", "HP_OUJDA", true, "HP Oujda", "+212-5-36-00-00-00", "HP" },
                    { 2, "Route de l’hôpital", "Tanger", "CHU_TNG", true, "CHU Tanger", "+212-5-39-00-00-00", "CHU" },
                    { 3, "Quartier administratif", "Rabat", "H_RABAT", true, "Hôpital Rabat", "+212-5-37-00-00-00", "Hôpital" }
                });

            migrationBuilder.Sql("UPDATE dbo.Patients SET EtablissementId = 1 WHERE EtablissementId = 0;");

            migrationBuilder.UpdateData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Médecine");

            migrationBuilder.InsertData(
                table: "ServiceHospitals",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 6, "Régie" },
                    { 7, "Urgences" },
                    { 8, "Bloc Opératoire" }
                });

            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "ServiceHospitalId" },
                values: new object[] { "Régie Centrale", 6 });

            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 6,
                column: "Name",
                value: "Bloc A");

            migrationBuilder.InsertData(
                table: "HospitalUnits",
                columns: new[] { "Id", "Name", "ServiceHospitalId" },
                values: new object[] { 7, "Unité SAA", 3 });

            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Name", "Route" },
                values: new object[,]
                {
                    { 1, "Planification Hospitalière", "/mod/planification" },
                    { 2, "Dossier Consultation", "/mod/dossier-consultation" },
                    { 3, "Tableaux BI", "/mod/tableaux-bi" },
                    { 4, "Pharmacie", "/mod/pharmacie" },
                    { 5, "Hospitalisation", "/mod/hospitalisation" },
                    { 6, "Urgence", "/mod/urgence" },
                    { 7, "Bloc Opératoire", "/mod/bloc-operatoire" },
                    { 8, "Régie", "/mod/regie" },
                    { 9, "Recouvrement", "/mod/recouvrement" },
                    { 10, "Gestion Facturation", "/mod/facturation" }
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "AdminLocal");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Medecin");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "InfirmierChef");

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 6, "AdminNational" },
                    { 7, "Pharmacien" }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Cin", "CreatedAt", "Email", "EtablissementId", "ExpirationDate", "FirstName", "LastName", "Phone" },
                values: new object[] { null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, null, "Administrator", "Système", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cin", "CreatedAt", "Email", "EtablissementId", "ExpirationDate", "FirstName", "LastName", "Phone" },
                values: new object[] { null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, null, "Amine", "Médecin", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Cin", "CreatedAt", "Email", "EtablissementId", "ExpirationDate", "FirstName", "LastName", "Phone" },
                values: new object[] { null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, null, "Sara", "Chef", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Cin", "CreatedAt", "Email", "EtablissementId", "ExpirationDate", "FirstName", "LastName", "Phone", "ServiceHospitalId" },
                values: new object[] { null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, null, "Agent", "Régie", null, 6 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Cin", "CreatedAt", "Email", "EtablissementId", "ExpirationDate", "FirstName", "LastName", "Phone", "RoleId" },
                values: new object[] { null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, null, "Yassine", "Pharmacien", null, 7 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Cin", "CreatedAt", "Email", "EtablissementId", "ExpirationDate", "FirstName", "LastName", "Phone" },
                values: new object[] { null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, null, "Omar", "Infirmier", null });

            migrationBuilder.InsertData(
                table: "HospitalUnits",
                columns: new[] { "Id", "Name", "ServiceHospitalId" },
                values: new object[] { 8, "Bloc principal", 8 });

            migrationBuilder.InsertData(
                table: "RoleModules",
                columns: new[] { "Id", "ModuleId", "RoleId" },
                values: new object[,]
                {
                    { 1, 1, 6 },
                    { 2, 2, 6 },
                    { 3, 3, 6 },
                    { 4, 4, 6 },
                    { 5, 5, 6 },
                    { 6, 6, 6 },
                    { 7, 7, 6 },
                    { 8, 8, 6 },
                    { 9, 9, 6 },
                    { 10, 10, 6 },
                    { 11, 1, 1 },
                    { 12, 2, 1 },
                    { 13, 3, 1 },
                    { 14, 4, 1 },
                    { 15, 5, 1 },
                    { 16, 6, 1 },
                    { 17, 7, 1 },
                    { 18, 8, 1 },
                    { 19, 9, 1 },
                    { 20, 10, 1 },
                    { 21, 1, 3 },
                    { 22, 2, 3 },
                    { 23, 3, 3 },
                    { 24, 5, 3 },
                    { 25, 6, 3 },
                    { 26, 7, 3 },
                    { 27, 1, 4 },
                    { 28, 4, 4 },
                    { 29, 5, 4 },
                    { 30, 5, 5 },
                    { 31, 6, 5 },
                    { 32, 4, 7 },
                    { 33, 9, 7 },
                    { 34, 10, 7 },
                    { 35, 1, 2 },
                    { 36, 3, 2 },
                    { 37, 8, 2 },
                    { 38, 9, 2 },
                    { 39, 10, 2 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Cin", "CreatedAt", "Email", "EtablissementId", "ExpirationDate", "FirstName", "FullName", "HospitalUnitId", "IsActive", "LastName", "PasswordHash", "Phone", "RoleId", "ServiceHospitalId", "Username" },
                values: new object[,]
                {
                    { 7, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, "Super", "Super Administrateur National", 1, true, "Administrateur", "PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$fCJgWABMwZBr/qTA7amX3D7ZhHF3IlGvUxx2jdlR8co=", null, 6, 1, "superadmin" },
                    { 8, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, null, "Admin", "Admin HP Oujda", 1, true, "HP Oujda", "PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$fCJgWABMwZBr/qTA7amX3D7ZhHF3IlGvUxx2jdlR8co=", null, 1, 1, "admin_oujda" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_EtablissementId",
                table: "Users",
                column: "EtablissementId");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_EtablissementId_Cin",
                table: "Patients",
                columns: new[] { "EtablissementId", "Cin" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Etablissements_Code",
                table: "Etablissements",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoginHistories_UserId",
                table: "LoginHistories",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Modules_Name",
                table: "Modules",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoleModules_ModuleId",
                table: "RoleModules",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleModules_RoleId_ModuleId",
                table: "RoleModules",
                columns: new[] { "RoleId", "ModuleId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Patients_Etablissements_EtablissementId",
                table: "Patients",
                column: "EtablissementId",
                principalTable: "Etablissements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Etablissements_EtablissementId",
                table: "Users",
                column: "EtablissementId",
                principalTable: "Etablissements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Patients_Etablissements_EtablissementId",
                table: "Patients");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Etablissements_EtablissementId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "Etablissements");

            migrationBuilder.DropTable(
                name: "LoginHistories");

            migrationBuilder.DropTable(
                name: "RoleModules");

            migrationBuilder.DropTable(
                name: "Modules");

            migrationBuilder.DropIndex(
                name: "IX_Users_EtablissementId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Patients_EtablissementId_Cin",
                table: "Patients");

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DropColumn(
                name: "Cin",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "EtablissementId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ExpirationDate",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "EtablissementId",
                table: "Patients");

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Users",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "ServiceHospitalId" },
                values: new object[] { "Régie", 3 });

            migrationBuilder.UpdateData(
                table: "HospitalUnits",
                keyColumn: "Id",
                keyValue: 6,
                column: "Name",
                value: "Bloc");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Admin");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Doctor");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "Infirmier Chef");

            migrationBuilder.UpdateData(
                table: "ServiceHospitals",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Médecin");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "ServiceHospitalId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "RoleId",
                value: 2);

            migrationBuilder.CreateIndex(
                name: "IX_Patients_Cin",
                table: "Patients",
                column: "Cin",
                unique: true);
        }
    }
}
