using System.Globalization;
using ClosedXML.Excel;
using IsTakip.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace IsTakip.Export;
  
public sealed class RaporTablo
{
    public List<string> Basliklar { get; } = new();
    public List<List<object?>> Satirlar { get; } = new();
    public List<string?> Formatlar { get; } = new();
    public List<bool> SagHizali { get; } = new();
     
    public List<(string Etiket, string Deger)> Ozet { get; } = new();
}

public class GridToReport
{
    private static readonly CultureInfo TrCulture = new("tr-TR");
     
    public static RaporTablo TabloOlustur(DataGridView grid)
    {
        var tablo = new RaporTablo();

        var kolonlar = grid.Columns
            .Cast<DataGridViewColumn>()
            .Where(c => c.Visible)
            .ToList();

        foreach (var kolon in kolonlar)
        {
            tablo.Basliklar.Add(kolon.HeaderText);
            tablo.Formatlar.Add(kolon.DefaultCellStyle?.Format);
            tablo.SagHizali.Add(kolon.DefaultCellStyle?.Alignment is
                DataGridViewContentAlignment.MiddleRight or
                DataGridViewContentAlignment.TopRight or
                DataGridViewContentAlignment.BottomRight);
        }

        foreach (DataGridViewRow satir in grid.Rows)
        {
            if (satir.IsNewRow) continue;

            tablo.Satirlar.Add(kolonlar
                .Select(k => satir.Cells[k.Index].Value)
                .ToList());
        }

        return tablo;
    }

    public static string? ExcelReport(RaporTablo tablo, string raporTuru)
    {
        if (tablo.Satirlar.Count == 0)
            return null;

        string dosyaYolu = GetDownloadsDosyaYolu($"{raporTuru}-{DateTime.Now:yyyyMMdd-HHmmss}.xlsx");

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add(DilService.Cevir("Veriler"));
         
        int satirNo = 1;

        if (tablo.Ozet.Count > 0)
        {
            foreach (var (etiket, deger) in tablo.Ozet)
            {
                worksheet.Cell(satirNo, 1).Value = etiket;
                worksheet.Cell(satirNo, 1).Style.Font.Bold = true;

                worksheet.Cell(satirNo, 2).Value = deger;
                worksheet.Cell(satirNo, 2).Style.Font.Bold = true;

                satirNo++;
            }

            satirNo++; // özet ile tablo arasında boş satır
        }

        int baslikSatiri = satirNo;

        // Görünür sütun başlıklarını yaz
        for (int i = 0; i < tablo.Basliklar.Count; i++)
        {
            worksheet.Cell(baslikSatiri, i + 1).Value = tablo.Basliklar[i];
            worksheet.Cell(baslikSatiri, i + 1).Style.Font.Bold = true;
        }

        // Satırları yaz
        for (int satir = 0; satir < tablo.Satirlar.Count; satir++)
        {
            var hucreler = tablo.Satirlar[satir];

            for (int sutun = 0; sutun < hucreler.Count; sutun++)
            {
                ExcelHucreDegeriYaz(worksheet.Cell(baslikSatiri + 1 + satir, sutun + 1), hucreler[sutun]);
            }
        }

        worksheet.Columns().AdjustToContents();
        workbook.SaveAs(dosyaYolu);

        return dosyaYolu;
    }

    public static string? PdfReport(RaporTablo tablo, string raporTuru)
    {
        if (tablo.Satirlar.Count == 0)
            return null;

        string dosyaYolu = GetDownloadsDosyaYolu($"{raporTuru}-{DateTime.Now:yyyyMMdd-HHmmss}.pdf");

        QuestPDF.Settings.License = LicenseType.Community;

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(20);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Lato"));

                page.Header().Column(header =>
                {
                    header.Item()
                        .Text(raporTuru)
                        .SemiBold().FontSize(14).FontColor(Colors.Blue.Darken2);

                    if (tablo.Ozet.Count > 0)
                    {
                        header.Item().PaddingTop(8).Row(row =>
                        {
                            for (int i = 0; i < tablo.Ozet.Count; i++)
                            {
                                var (etiket, deger) = tablo.Ozet[i];

                                row.RelativeItem()
                                    .PaddingRight(i == tablo.Ozet.Count - 1 ? 0 : 8)
                                    .Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                                    .Background(Colors.Grey.Lighten4)
                                    .Padding(6)
                                    .Column(box =>
                                    {
                                        box.Item().Text(etiket).FontSize(8).FontColor(Colors.Grey.Darken1);
                                        box.Item().Text(deger).SemiBold().FontSize(11);
                                    });
                            }
                        });
                    }
                });

                page.Content().PaddingTop(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        foreach (var _ in tablo.Basliklar)
                            columns.RelativeColumn();
                    });

                    // Tablo başlıkları
                    table.Header(header =>
                    {
                        foreach (var baslik in tablo.Basliklar)
                        {
                            header.Cell()
                                .Background(Colors.Grey.Lighten3)
                                .Border(0.5f).BorderColor(Colors.Grey.Medium)
                                .Padding(5)
                                .Text(baslik).SemiBold();
                        }
                    });

                    // Tablo satırları
                    foreach (var satir in tablo.Satirlar)
                    {
                        for (int i = 0; i < satir.Count; i++)
                        {
                            var cellContainer = table.Cell()
                                .Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                                .Padding(4);

                            string metin = PdfHucreMetniBicimlendir(
                                satir[i],
                                i < tablo.Formatlar.Count ? tablo.Formatlar[i] : null);

                            if (i < tablo.SagHizali.Count && tablo.SagHizali[i])
                            {
                                cellContainer.AlignRight().Text(metin);
                            }
                            else
                            {
                                cellContainer.AlignLeft().Text(metin);
                            }
                        }
                    }
                });

                page.Footer()
                    .AlignRight()
                    .Text(x =>
                    {
                        x.Span(DilService.Cevir("Sayfa") + " ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
            });
        })
        .GeneratePdf(dosyaYolu);

        return dosyaYolu;
    }

    public static string GetDownloadsDosyaYolu(string dosyaAdi)
    {
        string downloadsKlasoru = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Downloads");

        // Klasör yoksa oluşturur (güvenlik amaçlı)
        Directory.CreateDirectory(downloadsKlasoru);

        return Path.Combine(downloadsKlasoru, dosyaAdi);
    }

    private static void ExcelHucreDegeriYaz(IXLCell cell, object? deger)
    {
        if (deger == null || deger == DBNull.Value)
        {
            cell.Value = Blank.Value;
            return;
        }

        switch (deger)
        {
            case decimal dec:
                cell.Value = dec;
                cell.Style.NumberFormat.Format = "#,##0.00";
                break;
            case double dbl:
                cell.Value = dbl;
                cell.Style.NumberFormat.Format = "#,##0.00";
                break;
            case float flt:
                cell.Value = (double)flt;
                cell.Style.NumberFormat.Format = "#,##0.00";
                break;
            case int i:
                cell.Value = i;
                cell.Style.NumberFormat.Format = "#,##0";
                break;
            case long l:
                cell.Value = l;
                cell.Style.NumberFormat.Format = "#,##0";
                break;
            case DateTime dt:
                cell.Value = dt;
                cell.Style.NumberFormat.Format = dt.TimeOfDay == TimeSpan.Zero
                    ? "dd.MM.yyyy"
                    : "dd.MM.yyyy HH:mm";
                break;
            case DateOnly dOnly:
                cell.Value = dOnly.ToDateTime(TimeOnly.MinValue);
                cell.Style.NumberFormat.Format = "dd.MM.yyyy";
                break;
            case bool b:
                cell.Value = b;
                break;
            default:
                cell.Value = deger.ToString() ?? string.Empty;
                break;
        }
    }

    private static string PdfHucreMetniBicimlendir(object? deger, string? format)
    {
        if (deger == null || deger == DBNull.Value)
            return string.Empty;

        if (deger is IFormattable formattable && !string.IsNullOrWhiteSpace(format))
        {
            return formattable.ToString(format, TrCulture);
        }

        return deger switch
        {
            DateTime dt => dt.ToString(
                dt.TimeOfDay == TimeSpan.Zero ? "dd.MM.yyyy" : "dd.MM.yyyy HH:mm",
                TrCulture),
            DateOnly dOnly => dOnly.ToDateTime(TimeOnly.MinValue)
                .ToString("dd.MM.yyyy", TrCulture),
            decimal dec => dec.ToString("N2", TrCulture),
            double dbl => dbl.ToString("N2", TrCulture),
            float flt => flt.ToString("N2", TrCulture),
            _ => deger.ToString() ?? string.Empty
        };
    }
}
