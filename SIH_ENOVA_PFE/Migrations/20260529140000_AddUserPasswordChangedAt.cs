using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SIH_ENOVA_PFE.Data;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20260529140000_AddUserPasswordChangedAt")]
public partial class AddUserPasswordChangedAt : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "PasswordChangedAt",
            table: "Users",
            type: "datetime2",
            nullable: true);

        migrationBuilder.Sql(
            """
            UPDATE Users
            SET PasswordChangedAt = CreatedAt
            WHERE PasswordChangedAt IS NULL;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "PasswordChangedAt",
            table: "Users");
    }
}
