using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SIH_ENOVA_PFE.Data;

#nullable disable

namespace SIH_ENOVA_PFE.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20260529160000_AddConsultationStartedAtUtc")]
public partial class AddConsultationStartedAtUtc : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "ConsultationStartedAtUtc",
            table: "PatientAdmissions",
            type: "datetime2",
            nullable: true);

        migrationBuilder.Sql(
            """
            UPDATE a
            SET ConsultationStartedAtUtc = c.FirstConsultedAtUtc
            FROM PatientAdmissions a
            INNER JOIN (
                SELECT PatientAdmissionId, MIN(ConsultedAtUtc) AS FirstConsultedAtUtc
                FROM Consultations
                GROUP BY PatientAdmissionId
            ) c ON c.PatientAdmissionId = a.Id
            WHERE a.ConsultationStartedAtUtc IS NULL
              AND a.ConsultationStatus IN (N'En cours', N'Terminé', N'Terminee');
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ConsultationStartedAtUtc",
            table: "PatientAdmissions");
    }
}
