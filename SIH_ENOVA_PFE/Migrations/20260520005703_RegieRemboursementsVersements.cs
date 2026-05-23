using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class RegieRemboursementsVersements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VersementId",
                table: "Encaissements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CashRegister",
                table: "AdmissionRefunds",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProcessedAtUtc",
                table: "AdmissionRefunds",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefundNumber",
                table: "AdmissionRefunds",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "RegieVersements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EtablissementId = table.Column<int>(type: "int", nullable: false),
                    PaymentDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                    AmountCash = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AmountCheque = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AmountTpe = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AmountVirement = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ReceiptNumber = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    BankName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    BankAccount = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    AttachmentFileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegieVersements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegieVersements_Etablissements_EtablissementId",
                        column: x => x.EtablissementId,
                        principalTable: "Etablissements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegieVersements_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Encaissements_VersementId",
                table: "Encaissements",
                column: "VersementId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionRefunds_CreatedByUserId",
                table: "AdmissionRefunds",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RegieVersements_CreatedByUserId",
                table: "RegieVersements",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RegieVersements_EtablissementId",
                table: "RegieVersements",
                column: "EtablissementId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionRefunds_Users_CreatedByUserId",
                table: "AdmissionRefunds",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Encaissements_RegieVersements_VersementId",
                table: "Encaissements",
                column: "VersementId",
                principalTable: "RegieVersements",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionRefunds_Users_CreatedByUserId",
                table: "AdmissionRefunds");

            migrationBuilder.DropForeignKey(
                name: "FK_Encaissements_RegieVersements_VersementId",
                table: "Encaissements");

            migrationBuilder.DropTable(
                name: "RegieVersements");

            migrationBuilder.DropIndex(
                name: "IX_Encaissements_VersementId",
                table: "Encaissements");

            migrationBuilder.DropIndex(
                name: "IX_AdmissionRefunds_CreatedByUserId",
                table: "AdmissionRefunds");

            migrationBuilder.DropColumn(
                name: "VersementId",
                table: "Encaissements");

            migrationBuilder.DropColumn(
                name: "CashRegister",
                table: "AdmissionRefunds");

            migrationBuilder.DropColumn(
                name: "ProcessedAtUtc",
                table: "AdmissionRefunds");

            migrationBuilder.DropColumn(
                name: "RefundNumber",
                table: "AdmissionRefunds");
        }
    }
}
