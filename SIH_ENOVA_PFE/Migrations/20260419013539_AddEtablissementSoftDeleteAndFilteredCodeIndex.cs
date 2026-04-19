using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class AddEtablissementSoftDeleteAndFilteredCodeIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Etablissements_Code",
                table: "Etablissements");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Etablissements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Etablissements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Etablissements",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DeletedAt", "IsDeleted" },
                values: new object[] { null, false });

            migrationBuilder.UpdateData(
                table: "Etablissements",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DeletedAt", "IsDeleted" },
                values: new object[] { null, false });

            migrationBuilder.UpdateData(
                table: "Etablissements",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DeletedAt", "IsDeleted" },
                values: new object[] { null, false });

            migrationBuilder.CreateIndex(
                name: "IX_Etablissements_Code",
                table: "Etablissements",
                column: "Code",
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Etablissements_Code",
                table: "Etablissements");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Etablissements");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Etablissements");

            migrationBuilder.CreateIndex(
                name: "IX_Etablissements_Code",
                table: "Etablissements",
                column: "Code",
                unique: true);
        }
    }
}
