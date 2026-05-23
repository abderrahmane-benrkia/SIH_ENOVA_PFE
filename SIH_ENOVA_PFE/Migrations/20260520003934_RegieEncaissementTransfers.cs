using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class RegieEncaissementTransfers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BankName",
                table: "Encaissements",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Observation",
                table: "Encaissements",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TransferId",
                table: "Encaissements",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EncaissementTransfers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EtablissementId = table.Column<int>(type: "int", nullable: false),
                    TransferDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                    ReceivedByUserId = table.Column<int>(type: "int", nullable: true),
                    ReceivedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CashRegisterFrom = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    CashRegisterTo = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    AmountCash = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AmountCheque = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AmountTpe = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AmountVirement = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EncaissementTransfers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EncaissementTransfers_Etablissements_EtablissementId",
                        column: x => x.EtablissementId,
                        principalTable: "Etablissements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EncaissementTransfers_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EncaissementTransfers_Users_ReceivedByUserId",
                        column: x => x.ReceivedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Encaissements_TransferId",
                table: "Encaissements",
                column: "TransferId");

            migrationBuilder.CreateIndex(
                name: "IX_EncaissementTransfers_CreatedByUserId",
                table: "EncaissementTransfers",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EncaissementTransfers_EtablissementId",
                table: "EncaissementTransfers",
                column: "EtablissementId");

            migrationBuilder.CreateIndex(
                name: "IX_EncaissementTransfers_ReceivedByUserId",
                table: "EncaissementTransfers",
                column: "ReceivedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Encaissements_EncaissementTransfers_TransferId",
                table: "Encaissements",
                column: "TransferId",
                principalTable: "EncaissementTransfers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Encaissements_EncaissementTransfers_TransferId",
                table: "Encaissements");

            migrationBuilder.DropTable(
                name: "EncaissementTransfers");

            migrationBuilder.DropIndex(
                name: "IX_Encaissements_TransferId",
                table: "Encaissements");

            migrationBuilder.DropColumn(
                name: "BankName",
                table: "Encaissements");

            migrationBuilder.DropColumn(
                name: "Observation",
                table: "Encaissements");

            migrationBuilder.DropColumn(
                name: "TransferId",
                table: "Encaissements");
        }
    }
}
