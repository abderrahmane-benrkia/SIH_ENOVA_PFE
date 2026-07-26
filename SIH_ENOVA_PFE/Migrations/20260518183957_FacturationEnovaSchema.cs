using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class FacturationEnovaSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "DatePriseEnCharge",
                table: "PatientAdmissions",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MontantPecAccorde",
                table: "PatientAdmissions",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MontantPecDemande",
                table: "PatientAdmissions",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ReferencePecExterne",
                table: "PatientAdmissions",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TauxPecComplementaire",
                table: "PatientAdmissions",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "FactureId",
                table: "Encaissements",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "CashRegister",
                table: "Encaissements",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CollectionType",
                table: "Encaissements",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReceiptNumber",
                table: "Encaissements",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Rubrique",
                table: "Encaissements",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AdmissionAdvances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientAdmissionId = table.Column<int>(type: "int", nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    EtablissementId = table.Column<int>(type: "int", nullable: false),
                    AdvanceNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    TypeAdvance = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Bank = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    BankNumber = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    ChequeNumber = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    FactureId = table.Column<int>(type: "int", nullable: true),
                    EncaissementId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdmissionAdvances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdmissionAdvances_Encaissements_EncaissementId",
                        column: x => x.EncaissementId,
                        principalTable: "Encaissements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AdmissionAdvances_Factures_FactureId",
                        column: x => x.FactureId,
                        principalTable: "Factures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AdmissionAdvances_PatientAdmissions_PatientAdmissionId",
                        column: x => x.PatientAdmissionId,
                        principalTable: "PatientAdmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AdmissionAdvances_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AdmissionAdvances_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AdmissionCompanions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientAdmissionId = table.Column<int>(type: "int", nullable: false),
                    Relationship = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IdNumber = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    Phone1 = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdmissionCompanions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdmissionCompanions_PatientAdmissions_PatientAdmissionId",
                        column: x => x.PatientAdmissionId,
                        principalTable: "PatientAdmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AdmissionDiagnostics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientAdmissionId = table.Column<int>(type: "int", nullable: false),
                    Kind = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Label = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdmissionDiagnostics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdmissionDiagnostics_PatientAdmissions_PatientAdmissionId",
                        column: x => x.PatientAdmissionId,
                        principalTable: "PatientAdmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AdmissionDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientAdmissionId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdmissionDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdmissionDocuments_PatientAdmissions_PatientAdmissionId",
                        column: x => x.PatientAdmissionId,
                        principalTable: "PatientAdmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AdmissionMovements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientAdmissionId = table.Column<int>(type: "int", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EntryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExitDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MovementType = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    StayType = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    RoomType = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    ServiceName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    UnitName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdmissionMovements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdmissionMovements_PatientAdmissions_PatientAdmissionId",
                        column: x => x.PatientAdmissionId,
                        principalTable: "PatientAdmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AdmissionPharmacyLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientAdmissionId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    Label = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Family = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PecPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PartPatient = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PartOrganisme = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DispenseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsInvoiced = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdmissionPharmacyLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdmissionPharmacyLines_PatientAdmissions_PatientAdmissionId",
                        column: x => x.PatientAdmissionId,
                        principalTable: "PatientAdmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AdmissionRefunds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientAdmissionId = table.Column<int>(type: "int", nullable: false),
                    TypeRefund = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdmissionRefunds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdmissionRefunds_PatientAdmissions_PatientAdmissionId",
                        column: x => x.PatientAdmissionId,
                        principalTable: "PatientAdmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AdmissionStayLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientAdmissionId = table.Column<int>(type: "int", nullable: false),
                    AdmissionMovementId = table.Column<int>(type: "int", nullable: true),
                    Label = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    Tariff = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PecPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PecComplementPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PartPatient = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PartOrganisme = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PartOrganismeComplementaire = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    StayType = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    RoomType = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    ServiceName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    UnitName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    IsInvoiced = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdmissionStayLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdmissionStayLines_AdmissionMovements_AdmissionMovementId",
                        column: x => x.AdmissionMovementId,
                        principalTable: "AdmissionMovements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_AdmissionStayLines_PatientAdmissions_PatientAdmissionId",
                        column: x => x.PatientAdmissionId,
                        principalTable: "PatientAdmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionAdvances_CreatedByUserId",
                table: "AdmissionAdvances",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionAdvances_EncaissementId",
                table: "AdmissionAdvances",
                column: "EncaissementId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionAdvances_EtablissementId_AdvanceNumber",
                table: "AdmissionAdvances",
                columns: new[] { "EtablissementId", "AdvanceNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionAdvances_FactureId",
                table: "AdmissionAdvances",
                column: "FactureId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionAdvances_PatientAdmissionId",
                table: "AdmissionAdvances",
                column: "PatientAdmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionAdvances_PatientId",
                table: "AdmissionAdvances",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionCompanions_PatientAdmissionId",
                table: "AdmissionCompanions",
                column: "PatientAdmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionDiagnostics_PatientAdmissionId",
                table: "AdmissionDiagnostics",
                column: "PatientAdmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionDocuments_PatientAdmissionId",
                table: "AdmissionDocuments",
                column: "PatientAdmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionMovements_PatientAdmissionId",
                table: "AdmissionMovements",
                column: "PatientAdmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionPharmacyLines_PatientAdmissionId",
                table: "AdmissionPharmacyLines",
                column: "PatientAdmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionRefunds_PatientAdmissionId",
                table: "AdmissionRefunds",
                column: "PatientAdmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionStayLines_AdmissionMovementId",
                table: "AdmissionStayLines",
                column: "AdmissionMovementId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionStayLines_PatientAdmissionId",
                table: "AdmissionStayLines",
                column: "PatientAdmissionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdmissionAdvances");

            migrationBuilder.DropTable(
                name: "AdmissionCompanions");

            migrationBuilder.DropTable(
                name: "AdmissionDiagnostics");

            migrationBuilder.DropTable(
                name: "AdmissionDocuments");

            migrationBuilder.DropTable(
                name: "AdmissionPharmacyLines");

            migrationBuilder.DropTable(
                name: "AdmissionRefunds");

            migrationBuilder.DropTable(
                name: "AdmissionStayLines");

            migrationBuilder.DropTable(
                name: "AdmissionMovements");

            migrationBuilder.DropColumn(
                name: "DatePriseEnCharge",
                table: "PatientAdmissions");

            migrationBuilder.DropColumn(
                name: "MontantPecAccorde",
                table: "PatientAdmissions");

            migrationBuilder.DropColumn(
                name: "MontantPecDemande",
                table: "PatientAdmissions");

            migrationBuilder.DropColumn(
                name: "ReferencePecExterne",
                table: "PatientAdmissions");

            migrationBuilder.DropColumn(
                name: "TauxPecComplementaire",
                table: "PatientAdmissions");

            migrationBuilder.DropColumn(
                name: "CashRegister",
                table: "Encaissements");

            migrationBuilder.DropColumn(
                name: "CollectionType",
                table: "Encaissements");

            migrationBuilder.DropColumn(
                name: "ReceiptNumber",
                table: "Encaissements");

            migrationBuilder.DropColumn(
                name: "Rubrique",
                table: "Encaissements");

            migrationBuilder.AlterColumn<int>(
                name: "FactureId",
                table: "Encaissements",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
