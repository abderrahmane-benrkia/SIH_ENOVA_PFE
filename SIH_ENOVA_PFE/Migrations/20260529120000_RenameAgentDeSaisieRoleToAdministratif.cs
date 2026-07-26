using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SIH_ENOVA_PFE.Data;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20260529120000_RenameAgentDeSaisieRoleToAdministratif")]
public partial class RenameAgentDeSaisieRoleToAdministratif : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            UPDATE [Roles] SET [Name] = N'Administratif' WHERE [Id] = 2;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            UPDATE [Roles] SET [Name] = N'AgentDeSaisie' WHERE [Id] = 2;
            """);
    }
}
