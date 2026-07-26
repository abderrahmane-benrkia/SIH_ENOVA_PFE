using QuestPDF.Drawing.Exceptions;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SIH_ENOVA_PFE.Components.Branding;

namespace SIH_ENOVA_PFE.Services.Billing;

public static class FacturePdfRenderer
{
    private static readonly string[] LogoSvgRelativePaths =
    [
        AppBranding.LogoMainSvg,
        "images/esante-maroc-logo.svg",
    ];

    /// <summary>Charge le logo SVG transparent depuis wwwroot.</summary>
    public static string? LoadLogoSvgFromWebRoot(string? webRootPath)
    {
        if (string.IsNullOrWhiteSpace(webRootPath))
        {
            return null;
        }

        foreach (var relative in LogoSvgRelativePaths)
        {
            var full = Path.Combine(webRootPath, relative.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(full))
            {
                return File.ReadAllText(full);
            }
        }

        return null;
    }

    public static byte[] Render(FactureDetailDto d, string? logoSvg = null)
    {
        try
        {
            return BuildPdf(d, logoSvg);
        }
        catch (DocumentLayoutException) when (!string.IsNullOrWhiteSpace(logoSvg))
        {
            // Le SVG peut imposer des contraintes incompatibles sur certains moteurs QuestPDF.
            return BuildPdf(d, logoSvg: null);
        }
    }

    private static byte[] BuildPdf(FactureDetailDto d, string? logoSvg)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(36);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        if (!string.IsNullOrWhiteSpace(logoSvg))
                        {
                            row.ConstantItem(115).AlignMiddle().Element(logo =>
                            {
                                logo.Width(115).Svg(logoSvg);
                            });
                            row.ConstantItem(12);
                        }

                        row.RelativeItem().Column(info =>
                        {
                            info.Item().Text(text =>
                            {
                                text.Span(AppBranding.AppName).SemiBold().FontSize(14);
                                text.Span($" — {d.EtablissementName}").SemiBold().FontSize(11);
                            });
                            info.Item().Text($"{d.EtablissementAddress ?? "—"}").FontSize(9).FontColor(Colors.Grey.Darken2);
                            info.Item().Text($"{d.EtablissementCity}  ·  {d.EtablissementPhone ?? "—"}")
                                .FontSize(9)
                                .FontColor(Colors.Grey.Darken2);
                            info.Item().PaddingTop(2).Text(AppBranding.TaglineFr)
                                .FontSize(8)
                                .FontColor(Colors.Grey.Medium);
                        });

                        row.RelativeItem().AlignRight().Column(status =>
                        {
                            status.Item().Text(d.Status).SemiBold().FontSize(9).FontColor(Colors.Blue.Darken2);
                        });
                    });

                    col.Item().PaddingTop(10).Row(title =>
                    {
                        title.RelativeItem().Text("FACTURE").FontSize(20).SemiBold().FontColor(Colors.Blue.Medium);
                        title.RelativeItem().AlignRight().Text($"N° {d.FactureNumber}").SemiBold().FontSize(11);
                    });
                });

                page.Content().PaddingTop(8).Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Patient").SemiBold().FontSize(9).FontColor(Colors.Grey.Darken2);
                            c.Item().Text(d.PatientName).SemiBold();
                            c.Item().Text($"CIN : {d.PatientCin}    Né(e) : {d.PatientBirthDate:dd/MM/yyyy}").FontSize(9);
                        });

                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Références").SemiBold().FontSize(9).FontColor(Colors.Grey.Darken2);
                            c.Item().Text($"Date facture : {d.DateCreation.ToLocalTime():dd/MM/yyyy HH:mm}").FontSize(9);
                            c.Item().Text($"Admission : {d.AdmissionNumber} — {d.AdmissionDate:dd/MM/yyyy}").FontSize(9);
                            if (d.AdmissionClosedAtUtc is DateTime closedAt)
                            {
                                c.Item().Text($"Clôture admission : {closedAt.ToLocalTime():dd/MM/yyyy HH:mm}").FontSize(9);
                            }

                            if (!string.IsNullOrWhiteSpace(d.TypeAdmission))
                            {
                                c.Item().Text($"Type : {d.TypeAdmission}").FontSize(9);
                            }

                            c.Item().Text($"Statut paiement : {d.PaymentStatus}").FontSize(9);
                        });
                    });

                    col.Item().PaddingTop(8).Text($"Débiteur : {d.DebtorSummary}").FontSize(9);

                    col.Item().PaddingTop(12).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(4.5f);
                            columns.RelativeColumn(1f);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1.5f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(H).Text("Code");
                            header.Cell().Element(H).Text("Libellé");
                            header.Cell().Element(H).AlignCenter().Text("Qté");
                            header.Cell().Element(H).AlignRight().Text("PU (DH)");
                            header.Cell().Element(H).AlignRight().Text("Total (DH)");
                        });

                        foreach (var l in d.Lines)
                        {
                            table.Cell().Element(B).Text(l.Code).FontSize(9);
                            table.Cell().Element(B).Text(l.Label).FontSize(9);
                            table.Cell().Element(B).AlignCenter().Text($"{l.Quantity}").FontSize(9);
                            table.Cell().Element(B).AlignRight().Text(FormatDh(l.UnitPrice)).FontSize(9);
                            table.Cell().Element(B).AlignRight().Text(FormatDh(l.LineTotal)).FontSize(9);
                        }
                    });

                    col.Item().PaddingTop(16).AlignRight().Column(tot =>
                    {
                        tot.Item().Text($"Total global : {FormatDh(d.TotalGlobal)}").SemiBold();
                        tot.Item().Text($"Part patient : {FormatDh(d.TotalPatient)}").SemiBold().FontColor(Colors.Blue.Darken2);
                        tot.Item().Text($"Part organisme : {FormatDh(d.TotalOrganisme)}");
                        tot.Item().PaddingTop(6).Text($"Déjà payé (patient) : {FormatDh(d.PaidPatient)}").FontSize(9);
                        tot.Item().Text($"Reste à payer (patient) : {FormatDh(d.RemainingPatient)}").FontSize(9).SemiBold();
                    });

                    col.Item().PaddingTop(32).Text("Signature et cachet — Espace réservé").FontSize(9).Italic().FontColor(Colors.Grey.Medium);
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.DefaultTextStyle(x => x.FontSize(8).FontColor(Colors.Grey.Medium));
                    text.Span($"{AppBranding.FooterLine}  ·  ");
                    text.Span("Page ");
                    text.CurrentPageNumber();
                    text.Span(" / ");
                    text.TotalPages();
                });
            });
        }).GeneratePdf();
    }

    private static string FormatDh(decimal amount) => $"{amount:N2} DH";

    private static IContainer H(IContainer c) =>
        c.DefaultTextStyle(x => x.SemiBold().FontSize(9)).PaddingVertical(6).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);

    private static IContainer B(IContainer c) =>
        c.PaddingVertical(4).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten3);
}
