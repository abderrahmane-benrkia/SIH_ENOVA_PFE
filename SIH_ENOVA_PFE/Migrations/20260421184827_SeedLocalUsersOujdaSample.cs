using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIH_ENOVA_PFE.Migrations
{
    /// <inheritdoc />
    public partial class SeedLocalUsersOujdaSample : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Idempotent: certaines bases peuvent déjà contenir des Ids 11–13 (collision PK).
            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Username] = N'med_oujda')
                   AND NOT EXISTS (SELECT 1 FROM [Users] WHERE [Id] = 11)
                BEGIN
                    SET IDENTITY_INSERT [Users] ON;
                    INSERT INTO [Users] ([Id], [Cin], [CreatedAt], [Email], [EtablissementId], [ExpirationDate], [FirstName], [FullName], [HospitalUnitId], [IsActive], [LastName], [PasswordHash], [Phone], [RoleId], [ServiceHospitalId], [Username])
                    VALUES (11, NULL, '2026-01-01T00:00:00.0000000Z', NULL, 1, NULL, N'Amine', N'Dr Amine (Oujda)', 2, CAST(1 AS bit), N'Médecin Oujda', N'PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co=', NULL, 3, 2, N'med_oujda');
                    SET IDENTITY_INSERT [Users] OFF;
                END

                IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Username] = N'inf_oujda')
                   AND NOT EXISTS (SELECT 1 FROM [Users] WHERE [Id] = 12)
                BEGIN
                    SET IDENTITY_INSERT [Users] ON;
                    INSERT INTO [Users] ([Id], [Cin], [CreatedAt], [Email], [EtablissementId], [ExpirationDate], [FirstName], [FullName], [HospitalUnitId], [IsActive], [LastName], [PasswordHash], [Phone], [RoleId], [ServiceHospitalId], [Username])
                    VALUES (12, NULL, '2026-01-01T00:00:00.0000000Z', NULL, 1, NULL, N'Omar', N'Omar Infirmier (Oujda)', 3, CAST(1 AS bit), N'Infirmier Oujda', N'PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co=', NULL, 5, 2, N'inf_oujda');
                    SET IDENTITY_INSERT [Users] OFF;
                END

                IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Username] = N'agent_oujda')
                   AND NOT EXISTS (SELECT 1 FROM [Users] WHERE [Id] = 13)
                BEGIN
                    SET IDENTITY_INSERT [Users] ON;
                    INSERT INTO [Users] ([Id], [Cin], [CreatedAt], [Email], [EtablissementId], [ExpirationDate], [FirstName], [FullName], [HospitalUnitId], [IsActive], [LastName], [PasswordHash], [Phone], [RoleId], [ServiceHospitalId], [Username])
                    VALUES (13, NULL, '2026-01-01T00:00:00.0000000Z', NULL, 1, NULL, N'Sara', N'Sara Agent (Oujda)', 4, CAST(1 AS bit), N'Agent Oujda', N'PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co=', NULL, 2, 6, N'agent_oujda');
                    SET IDENTITY_INSERT [Users] OFF;
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DELETE FROM [Users] WHERE [Id] IN (11, 12, 13) AND [Username] IN (N'med_oujda', N'inf_oujda', N'agent_oujda');
                """);
        }
    }
}
