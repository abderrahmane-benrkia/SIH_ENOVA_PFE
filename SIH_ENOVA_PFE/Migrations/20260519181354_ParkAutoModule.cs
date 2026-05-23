using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class ParkAutoModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EtablissementId = table.Column<int>(type: "int", nullable: false),
                    Matricule = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false, defaultValue: 2020),
                    Kilometrage = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    FuelType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    LastMaintenanceDate = table.Column<DateOnly>(type: "date", nullable: true),
                    InsuranceExpiration = table.Column<DateOnly>(type: "date", nullable: true),
                    TechnicalVisitExpiration = table.Column<DateOnly>(type: "date", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vehicles_Etablissements_EtablissementId",
                        column: x => x.EtablissementId,
                        principalTable: "Etablissements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FuelLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Station = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    DriverName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Kilometrage = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FuelLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FuelLogs_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleMaintenances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleId = table.Column<int>(type: "int", nullable: false),
                    MaintenanceType = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Cost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MaintenanceDate = table.Column<DateOnly>(type: "date", nullable: false),
                    NextMaintenanceDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ProviderName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleMaintenances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleMaintenances_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleMissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleId = table.Column<int>(type: "int", nullable: false),
                    DriverName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    PatientName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                    Destination = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DepartureDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepartureKm = table.Column<int>(type: "int", nullable: false),
                    ReturnKm = table.Column<int>(type: "int", nullable: true),
                    Priority = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleMissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleMissions_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Name", "Route" },
                values: new object[] { 12, "Parc Automobile", "/mod/park-auto" });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "Id", "Brand", "CreatedAt", "EtablissementId", "FuelType", "InsuranceExpiration", "Kilometrage", "LastMaintenanceDate", "Matricule", "Model", "Notes", "Status", "TechnicalVisitExpiration", "Type", "Year" },
                values: new object[,]
                {
                    { 1, "Mercedes", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Diesel", new DateOnly(2026, 9, 19), 45200, new DateOnly(2026, 3, 19), "A-102", "Sprinter Ambulance", "Ambulance SMUR — équipement complet", "Disponible", new DateOnly(2026, 7, 19), "Ambulance", 2022 },
                    { 2, "Renault", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Diesel", new DateOnly(2026, 6, 8), 78500, new DateOnly(2026, 1, 19), "ADM-4587", "Master", null, "Disponible", new DateOnly(2026, 11, 19), "Administratif", 2021 },
                    { 3, "Ford", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Diesel", new DateOnly(2027, 1, 19), 112300, new DateOnly(2026, 5, 14), "UT-3310", "Transit", null, "Maintenance", new DateOnly(2026, 8, 19), "Utilitaire", 2020 },
                    { 4, "Dacia", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Essence", new DateOnly(2027, 3, 19), 22100, new DateOnly(2026, 4, 19), "ADM-9021", "Duster", null, "En mission", new DateOnly(2026, 6, 3), "Administratif", 2023 }
                });

            migrationBuilder.InsertData(
                table: "FuelLogs",
                columns: new[] { "Id", "Date", "DriverName", "Kilometrage", "Price", "Quantity", "Station", "VehicleId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 10, 9, 15, 0, 0, DateTimeKind.Utc), "EL IDRISSI Youssef", 44500, 1040m, 65m, "Afriquia Oujda Centre", 1 },
                    { 2, new DateTime(2026, 5, 12, 11, 0, 0, 0, DateTimeKind.Utc), "CHAKIR Nadia", 78000, 768m, 48m, "Shell Oujda", 2 },
                    { 3, new DateTime(2026, 5, 18, 7, 45, 0, 0, DateTimeKind.Utc), "BENRKIA ABDERRAHMANE", 21950, 672m, 42m, "Total Energies", 4 }
                });

            migrationBuilder.InsertData(
                table: "VehicleMaintenances",
                columns: new[] { "Id", "Cost", "Description", "MaintenanceDate", "MaintenanceType", "NextMaintenanceDate", "ProviderName", "Status", "VehicleId" },
                values: new object[,]
                {
                    { 1, 4200m, "Vidange, filtres, freins", new DateOnly(2026, 5, 14), "Révision générale", new DateOnly(2026, 11, 19), "Garage HP Oujda", "Terminée", 3 },
                    { 2, 850m, "Visite technique annuelle", new DateOnly(2026, 6, 19), "Contrôle technique", null, "Centre agréé Oujda", "Planifiée", 1 }
                });

            migrationBuilder.InsertData(
                table: "VehicleMissions",
                columns: new[] { "Id", "DepartureDate", "DepartureKm", "Destination", "DriverName", "Notes", "PatientName", "Priority", "ReturnDate", "ReturnKm", "Status", "VehicleId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 18, 8, 30, 0, 0, DateTimeKind.Utc), 22000, "CHU Tanger — transfert", "BENRKIA ABDERRAHMANE", "Transfert inter-établissement", "ALAMI Fatima", "Urgente", null, null, "En cours", 4 },
                    { 2, new DateTime(2026, 5, 17, 14, 0, 0, 0, DateTimeKind.Utc), 44800, "Laboratoire ville — prélèvement", "EL IDRISSI Youssef", null, "BENALI Ahmed", "Normale", new DateTime(2026, 5, 17, 16, 20, 0, 0, DateTimeKind.Utc), 45120, "Terminée", 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_FuelLogs_VehicleId",
                table: "FuelLogs",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleMaintenances_VehicleId",
                table: "VehicleMaintenances",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleMissions_VehicleId",
                table: "VehicleMissions",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_EtablissementId_Matricule",
                table: "Vehicles",
                columns: new[] { "EtablissementId", "Matricule" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FuelLogs");

            migrationBuilder.DropTable(
                name: "VehicleMaintenances");

            migrationBuilder.DropTable(
                name: "VehicleMissions");

            migrationBuilder.DropTable(
                name: "Vehicles");

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 12);
        }
    }
}
