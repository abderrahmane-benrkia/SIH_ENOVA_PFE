using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SIH_ENOVA_PFE.Data;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations;

/// <summary>
/// Comptes existants : pas de changement forcé à la connexion, cycle 90 j à partir de maintenant.
/// Nouveaux comptes (MustChangePassword=1, PasswordChangedAt NULL) : inchangés.
/// </summary>
[DbContext(typeof(ApplicationDbContext))]
[Migration("20260529150000_AlignPasswordPolicyExistingAccounts")]
public partial class AlignPasswordPolicyExistingAccounts : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            UPDATE [Users]
            SET [MustChangePassword] = 0,
                [PasswordChangedAt] = SYSUTCDATETIME()
            WHERE NOT ([MustChangePassword] = 1 AND [PasswordChangedAt] IS NULL);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Non réversible sans historique.
    }
}
