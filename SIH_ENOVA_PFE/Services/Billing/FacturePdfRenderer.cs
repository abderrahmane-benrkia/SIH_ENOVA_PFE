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

        return Document.Create(container =>

        {

            container.Page(page =>

            {

                page.Size(PageSizes.A4);

                page.Margin(40);

                page.DefaultTextStyle(x => x.FontSize(10));



                page.Header().Column(col =>

                {

                    col.Item().Row(row =>

                    {

                        if (!string.IsNullOrWhiteSpace(logoSvg))

                        {

                            row.ConstantItem(120).Height(24).Svg(logoSvg);

                            row.ConstantItem(12);

                        }



                        row.RelativeItem().Column(info =>

                        {

                            info.Item().Text(text =>

                            {

                                text.Span(AppBranding.AppName).SemiBold().FontSize(15);

                                text.Span($" — {d.EtablissementName}").SemiBold().FontSize(13);

                            });

                            info.Item().Text($"{d.EtablissementCity}  ·  {d.EtablissementPhone ?? "—"}")

                                .FontSize(9)

                                .FontColor(Colors.Grey.Darken2);

                            info.Item().PaddingTop(2).Text(AppBranding.TaglineFr)

                                .FontSize(8)

                                .FontColor(Colors.Grey.Medium);

                        });

                    });



                    col.Item().PaddingTop(10).Text("FACTURE").FontSize(20).SemiBold().FontColor(Colors.Blue.Medium);

                });



                page.Content().Column(col =>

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

                            c.Item().Text($"N° facture : {d.FactureNumber}").SemiBold();

                            c.Item().Text($"Date : {d.DateCreation.ToLocalTime():dd/MM/yyyy HH:mm}").FontSize(9);

                            c.Item().PaddingTop(4).Text($"Code-barres (placeholder) : {d.FactureNumber}").FontFamily(Fonts.CourierNew).FontSize(8);

                        });

                    });



                    col.Item().PaddingTop(14).Text($"Admission {d.AdmissionNumber} — {d.AdmissionDate:dd/MM/yyyy}").FontSize(9);

                    col.Item().PaddingTop(4).Text($"Débiteur : {d.DebtorSummary}").FontSize(9);



                    col.Item().PaddingTop(12).Table(table =>

                    {

                        table.ColumnsDefinition(columns =>

                        {

                            columns.RelativeColumn(2f);

                            columns.RelativeColumn(4f);

                            columns.ConstantColumn(36);

                            columns.ConstantColumn(56);

                            columns.ConstantColumn(64);

                        });



                        table.Header(header =>

                        {

                            header.Cell().Element(H).Text("Code");

                            header.Cell().Element(H).Text("Libellé");

                            header.Cell().Element(H).AlignCenter().Text("Qté");

                            header.Cell().Element(H).AlignRight().Text("PU (DH)");

                            header.Cell().Element(H).AlignRight().Text("Total");

                        });



                        foreach (var l in d.Lines)

                        {

                            table.Cell().Element(B).Text(l.Code);

                            table.Cell().Element(B).Text(l.Label);

                            table.Cell().Element(B).AlignCenter().Text($"{l.Quantity}");

                            table.Cell().Element(B).AlignRight().Text($"{l.UnitPrice:N2}");

                            table.Cell().Element(B).AlignRight().Text($"{l.LineTotal:N2}");

                        }

                    });



                    col.Item().PaddingTop(20).AlignRight().Column(tot =>

                    {

                        tot.Item().Text($"Total global : {d.TotalGlobal:N2} DH").SemiBold();

                        tot.Item().Text($"Part patient : {d.TotalPatient:N2} DH").SemiBold().FontColor(Colors.Blue.Darken2);

                        tot.Item().Text($"Part organisme : {d.TotalOrganisme:N2} DH");

                        tot.Item().PaddingTop(6).Text($"Déjà payé (patient) : {d.PaidPatient:N2} DH").FontSize(9);

                        tot.Item().Text($"Reste à payer (patient) : {d.RemainingPatient:N2} DH").FontSize(9).SemiBold();

                    });



                    col.Item().PaddingTop(40).Text("Signature et cachet — Espace réservé").FontSize(9).Italic().FontColor(Colors.Grey.Medium);

                });

            });

        }).GeneratePdf();

    }



    private static IContainer H(IContainer c) =>

        c.DefaultTextStyle(x => x.SemiBold().FontSize(9)).PaddingVertical(6).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);



    private static IContainer B(IContainer c) =>

        c.PaddingVertical(4).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten3);

}

