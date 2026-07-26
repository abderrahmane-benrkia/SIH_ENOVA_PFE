using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class HospitalisationModelSync : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BloodGroup",
                table: "Patients",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "HeightCm",
                table: "Patients",
                type: "decimal(9,2)",
                precision: 9,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WeightKg",
                table: "Patients",
                type: "decimal(9,2)",
                precision: 9,
                scale: 2,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "HospitalStays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EtablissementId = table.Column<int>(type: "int", nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    PatientAdmissionId = table.Column<int>(type: "int", nullable: false),
                    ServiceHospitalId = table.Column<int>(type: "int", nullable: false),
                    HospitalUnitId = table.Column<int>(type: "int", nullable: false),
                    RoomCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    BedCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    HospitalizationType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Motif = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EntryDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpectedDischargeDateUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualDischargeDateUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    TreatingDoctorId = table.Column<int>(type: "int", nullable: true),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalStays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HospitalStays_Doctors_TreatingDoctorId",
                        column: x => x.TreatingDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalStays_Etablissements_EtablissementId",
                        column: x => x.EtablissementId,
                        principalTable: "Etablissements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalStays_HospitalUnits_HospitalUnitId",
                        column: x => x.HospitalUnitId,
                        principalTable: "HospitalUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalStays_PatientAdmissions_PatientAdmissionId",
                        column: x => x.PatientAdmissionId,
                        principalTable: "PatientAdmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalStays_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalStays_ServiceHospitals_ServiceHospitalId",
                        column: x => x.ServiceHospitalId,
                        principalTable: "ServiceHospitals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalStays_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HospitalBiologyOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HospitalStayId = table.Column<int>(type: "int", nullable: false),
                    AuthorDoctorId = table.Column<int>(type: "int", nullable: false),
                    AnalysisType = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ResultText = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    OrderedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResultAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalBiologyOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HospitalBiologyOrders_Doctors_AuthorDoctorId",
                        column: x => x.AuthorDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalBiologyOrders_HospitalStays_HospitalStayId",
                        column: x => x.HospitalStayId,
                        principalTable: "HospitalStays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HospitalDischargeSummaries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HospitalStayId = table.Column<int>(type: "int", nullable: false),
                    AuthorDoctorId = table.Column<int>(type: "int", nullable: false),
                    ClinicalSummary = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Diagnosis = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Interventions = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    DischargePrescription = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Recommendations = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Orientation = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FollowUpAppointment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ValidatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ValidatedByDoctorId = table.Column<int>(type: "int", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalDischargeSummaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HospitalDischargeSummaries_Doctors_AuthorDoctorId",
                        column: x => x.AuthorDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalDischargeSummaries_Doctors_ValidatedByDoctorId",
                        column: x => x.ValidatedByDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalDischargeSummaries_HospitalStays_HospitalStayId",
                        column: x => x.HospitalStayId,
                        principalTable: "HospitalStays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HospitalObservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HospitalStayId = table.Column<int>(type: "int", nullable: false),
                    AuthorUserId = table.Column<int>(type: "int", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Text = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalObservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HospitalObservations_HospitalStays_HospitalStayId",
                        column: x => x.HospitalStayId,
                        principalTable: "HospitalStays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HospitalObservations_Users_AuthorUserId",
                        column: x => x.AuthorUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HospitalPrescriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HospitalStayId = table.Column<int>(type: "int", nullable: false),
                    AuthorDoctorId = table.Column<int>(type: "int", nullable: false),
                    Section = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalPrescriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HospitalPrescriptions_Doctors_AuthorDoctorId",
                        column: x => x.AuthorDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalPrescriptions_HospitalStays_HospitalStayId",
                        column: x => x.HospitalStayId,
                        principalTable: "HospitalStays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HospitalStayMovements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HospitalStayId = table.Column<int>(type: "int", nullable: false),
                    MovementType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    FromRoomCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    FromBedCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ToRoomCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ToBedCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    FromServiceHospitalId = table.Column<int>(type: "int", nullable: true),
                    ToServiceHospitalId = table.Column<int>(type: "int", nullable: true),
                    OccurredAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PerformedByUserId = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalStayMovements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HospitalStayMovements_HospitalStays_HospitalStayId",
                        column: x => x.HospitalStayId,
                        principalTable: "HospitalStays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HospitalStayMovements_ServiceHospitals_FromServiceHospitalId",
                        column: x => x.FromServiceHospitalId,
                        principalTable: "ServiceHospitals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalStayMovements_ServiceHospitals_ToServiceHospitalId",
                        column: x => x.ToServiceHospitalId,
                        principalTable: "ServiceHospitals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalStayMovements_Users_PerformedByUserId",
                        column: x => x.PerformedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HospitalTransfusions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HospitalStayId = table.Column<int>(type: "int", nullable: false),
                    AuthorDoctorId = table.Column<int>(type: "int", nullable: false),
                    ProductType = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    PatientBloodGroup = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    PerformedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Incidents = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalTransfusions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HospitalTransfusions_Doctors_AuthorDoctorId",
                        column: x => x.AuthorDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalTransfusions_HospitalStays_HospitalStayId",
                        column: x => x.HospitalStayId,
                        principalTable: "HospitalStays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HospitalPrescriptionLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HospitalPrescriptionId = table.Column<int>(type: "int", nullable: false),
                    DrugName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Dosage = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Route = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Frequency = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Duration = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalPrescriptionLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HospitalPrescriptionLines_HospitalPrescriptions_HospitalPrescriptionId",
                        column: x => x.HospitalPrescriptionId,
                        principalTable: "HospitalPrescriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(
                """
                UPDATE [Modules] SET [Route] = N'/mod/hospitalisations' WHERE [Id] = 7;

                SET IDENTITY_INSERT [Modules] ON;

                MERGE [Modules] AS t
                USING (VALUES
                    (12, N'Gestion des patients', N'/patients'),
                    (13, N'Admissions', N'/mod/admissions'),
                    (14, N'Bilans', N'/mod/bilans'),
                    (15, N'Ordonnances', N'/mod/ordonnances'),
                    (16, N'Avis spécialisés', N'/mod/avis-specialises'),
                    (17, N'Dossier anesthésie', N'/mod/dossier-anesthesie'),
                    (18, N'Comptes rendus opératoires', N'/mod/comptes-rendus-operatoires')
                ) AS s([Id], [Name], [Route]) ON t.[Id] = s.[Id]
                WHEN MATCHED THEN UPDATE SET [Name] = s.[Name], [Route] = s.[Route]
                WHEN NOT MATCHED BY TARGET AND NOT EXISTS (SELECT 1 FROM [Modules] x WHERE x.[Name] = s.[Name])
                    THEN INSERT ([Id], [Name], [Route]) VALUES (s.[Id], s.[Name], s.[Route]);

                SET IDENTITY_INSERT [Modules] OFF;

                DELETE FROM [RoleModules] WHERE [Id] BETWEEN 11 AND 56;

                SET IDENTITY_INSERT [RoleModules] ON;

                INSERT INTO [RoleModules] ([Id], [ModuleId], [RoleId]) VALUES
                (11, 12, 6), (12, 13, 6), (13, 14, 6), (14, 15, 6), (15, 16, 6), (16, 17, 6), (17, 18, 6),
                (18, 1, 1), (19, 2, 1), (20, 3, 1), (21, 4, 1), (22, 5, 1), (23, 6, 1), (24, 7, 1), (25, 8, 1), (26, 9, 1), (27, 11, 1),
                (28, 12, 1), (29, 13, 1), (30, 14, 1), (31, 15, 1), (32, 16, 1), (33, 17, 1), (34, 18, 1),
                (35, 1, 3), (36, 6, 3), (37, 7, 3), (38, 12, 3), (39, 14, 3), (40, 15, 3), (41, 16, 3), (42, 17, 3), (43, 18, 3),
                (44, 1, 4), (45, 5, 4), (46, 7, 4), (47, 9, 4), (48, 1, 5), (49, 7, 5), (50, 11, 5), (51, 5, 7), (52, 3, 7), (53, 2, 7), (54, 1, 2), (55, 12, 2), (56, 13, 2);

                SET IDENTITY_INSERT [RoleModules] OFF;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_HospitalBiologyOrders_AuthorDoctorId",
                table: "HospitalBiologyOrders",
                column: "AuthorDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalBiologyOrders_HospitalStayId",
                table: "HospitalBiologyOrders",
                column: "HospitalStayId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalDischargeSummaries_AuthorDoctorId",
                table: "HospitalDischargeSummaries",
                column: "AuthorDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalDischargeSummaries_HospitalStayId",
                table: "HospitalDischargeSummaries",
                column: "HospitalStayId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HospitalDischargeSummaries_ValidatedByDoctorId",
                table: "HospitalDischargeSummaries",
                column: "ValidatedByDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalObservations_AuthorUserId",
                table: "HospitalObservations",
                column: "AuthorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalObservations_HospitalStayId",
                table: "HospitalObservations",
                column: "HospitalStayId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalPrescriptionLines_HospitalPrescriptionId",
                table: "HospitalPrescriptionLines",
                column: "HospitalPrescriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalPrescriptions_AuthorDoctorId",
                table: "HospitalPrescriptions",
                column: "AuthorDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalPrescriptions_HospitalStayId",
                table: "HospitalPrescriptions",
                column: "HospitalStayId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalStayMovements_FromServiceHospitalId",
                table: "HospitalStayMovements",
                column: "FromServiceHospitalId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalStayMovements_HospitalStayId",
                table: "HospitalStayMovements",
                column: "HospitalStayId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalStayMovements_PerformedByUserId",
                table: "HospitalStayMovements",
                column: "PerformedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalStayMovements_ToServiceHospitalId",
                table: "HospitalStayMovements",
                column: "ToServiceHospitalId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalStays_CreatedByUserId",
                table: "HospitalStays",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalStays_EtablissementId_RoomCode_BedCode",
                table: "HospitalStays",
                columns: new[] { "EtablissementId", "RoomCode", "BedCode" },
                unique: true,
                filter: "[Status] = N'Active'");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalStays_HospitalUnitId",
                table: "HospitalStays",
                column: "HospitalUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalStays_PatientAdmissionId_Status",
                table: "HospitalStays",
                columns: new[] { "PatientAdmissionId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_HospitalStays_PatientId",
                table: "HospitalStays",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalStays_ServiceHospitalId",
                table: "HospitalStays",
                column: "ServiceHospitalId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalStays_TreatingDoctorId",
                table: "HospitalStays",
                column: "TreatingDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalTransfusions_AuthorDoctorId",
                table: "HospitalTransfusions",
                column: "AuthorDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalTransfusions_HospitalStayId",
                table: "HospitalTransfusions",
                column: "HospitalStayId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HospitalBiologyOrders");

            migrationBuilder.DropTable(
                name: "HospitalDischargeSummaries");

            migrationBuilder.DropTable(
                name: "HospitalObservations");

            migrationBuilder.DropTable(
                name: "HospitalPrescriptionLines");

            migrationBuilder.DropTable(
                name: "HospitalStayMovements");

            migrationBuilder.DropTable(
                name: "HospitalTransfusions");

            migrationBuilder.DropTable(
                name: "HospitalPrescriptions");

            migrationBuilder.DropTable(
                name: "HospitalStays");

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DropColumn(
                name: "BloodGroup",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "HeightCm",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "WeightKg",
                table: "Patients");

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 7,
                column: "Route",
                value: "/mod/hospitalisation");

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 4, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 5, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 6, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 7, 1 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 18,
                column: "ModuleId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 19,
                column: "ModuleId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 20,
                column: "ModuleId",
                value: 11);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 6, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 7, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 9, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 11, 3 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 5, 4 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 7, 4 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 9, 4 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 7, 5 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 11, 5 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 5, 7 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 35,
                column: "RoleId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "RoleModules",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "ModuleId", "RoleId" },
                values: new object[] { 2, 2 });
        }
    }
}
