using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SIH_ENOVA_PFE.Components.Branding;

namespace SIH_ENOVA_PFE.Services.Billing;

public sealed record QuittancePrintVm(
    string ReceiptNumber,
    DateTime DateUtc,
    string PatientName,
    string FactureNumber,
    string AdmissionNumber,
    decimal Amount,
    string PaymentMethod,
    string OperatorName,
    string EtablissementName,
    string EtablissementCity,
    string? EtablissementPhone,
    string? EtablissementAddress);

public static class QuittancePdfRenderer
{
    public static byte[] Render(QuittancePrintVm d, string? logoSvg = null)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(48);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        if (!string.IsNullOrWhiteSpace(logoSvg))
                        {
                            row.ConstantItem(100).AlignMiddle().Element(logo =>
                            {
                                logo.Width(100).Svg(logoSvg);
                            });
                            row.ConstantItem(12);
                        }

                        row.RelativeItem().Column(info =>
                        {
                            info.Item().Text(AppBranding.AppName).SemiBold().FontSize(14);
                            info.Item().Text(d.EtablissementName).SemiBold().FontSize(11);
                            info.Item().Text($"{d.EtablissementAddress ?? "—"} — {d.EtablissementCity}").FontSize(9);
                            info.Item().Text(d.EtablissementPhone ?? "—").FontSize(9);
                        });
                    });

                    col.Item().PaddingTop(16).AlignCenter().Text("QUITTANCE DE PAIEMENT")
                        .FontSize(18).SemiBold().FontColor(Colors.Green.Darken2);
                    col.Item().PaddingTop(4).AlignCenter().Text("Paiement reçu").Italic().FontSize(10);
                });

                page.Content().PaddingTop(20).Column(col =>
                {
                    col.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(16).Column(box =>
                    {
                        box.Item().Row(r =>
                        {
                            r.RelativeItem().Text("N° quittance").FontSize(9).FontColor(Colors.Grey.Darken1);
                            r.RelativeItem().AlignRight().Text(d.ReceiptNumber).SemiBold();
                        });
                        box.Item().PaddingTop(8).Row(r =>
                        {
                            r.RelativeItem().Text("Date d'encaissement").FontSize(9).FontColor(Colors.Grey.Darken1);
                            r.RelativeItem().AlignRight().Text(d.DateUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm"));
                        });
                        box.Item().PaddingTop(8).Row(r =>
                        {
                            r.RelativeItem().Text("Patient").FontSize(9).FontColor(Colors.Grey.Darken1);
                            r.RelativeItem().AlignRight().Text(d.PatientName).SemiBold();
                        });
                        box.Item().PaddingTop(8).Row(r =>
                        {
                            r.RelativeItem().Text("N° facture").FontSize(9).FontColor(Colors.Grey.Darken1);
                            r.RelativeItem().AlignRight().Text(d.FactureNumber);
                        });
                        box.Item().PaddingTop(8).Row(r =>
                        {
                            r.RelativeItem().Text("N° admission").FontSize(9).FontColor(Colors.Grey.Darken1);
                            r.RelativeItem().AlignRight().Text(d.AdmissionNumber);
                        });
                        box.Item().PaddingTop(8).Row(r =>
                        {
                            r.RelativeItem().Text("Montant payé").FontSize(9).FontColor(Colors.Grey.Darken1);
                            r.RelativeItem().AlignRight().Text($"{d.Amount:N2} DH").SemiBold().FontSize(12);
                        });
                        box.Item().PaddingTop(8).Row(r =>
                        {
                            r.RelativeItem().Text("Mode de paiement").FontSize(9).FontColor(Colors.Grey.Darken1);
                            r.RelativeItem().AlignRight().Text(d.PaymentMethod);
                        });
                        box.Item().PaddingTop(8).Row(r =>
                        {
                            r.RelativeItem().Text("Agent de caisse").FontSize(9).FontColor(Colors.Grey.Darken1);
                            r.RelativeItem().AlignRight().Text(d.OperatorName);
                        });
                    });

                    col.Item().PaddingTop(40).Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Signature / cachet établissement").FontSize(9).Italic();
                            c.Item().PaddingTop(36).BorderTop(1).BorderColor(Colors.Grey.Lighten1).Width(180);
                        });
                    });
                });

                page.Footer().AlignCenter().Text($"{AppBranding.FooterLine} — Document généré par {AppBranding.AppName}")
                    .FontSize(8).FontColor(Colors.Grey.Medium);
            });
        }).GeneratePdf();
    }
}
