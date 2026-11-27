using System.Globalization;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace IsTakip.Export;

public class GridToReport
{
    private static readonly CultureInfo TrCulture = new("tr-TR");

    public static void ExcelReport(DataGridView grid, string raporTuru)
    {
        if (grid.Rows.Count == 0)
            return;

        string dosyaYolu = GetDownloadsDosyaYolu($"{raporTuru}-{DateTime.Now:yyyyMMdd-HHmmss}.xlsx");

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Veriler");

        int kolonSayisi = 0;

        // Görünür sütun başlıklarını yaz
        foreach (DataGridViewColumn col in grid.Columns)
        {
            if (!col.Visible) continue;

            kolonSayisi++;
            worksheet.Cell(1, kolonSayisi).Value = col.HeaderText;
            worksheet.Cell(1, kolonSayisi).Style.Font.Bold = true;
        }

        // Satırları yaz
        int satirIndex = 2;
        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.IsNewRow) continue;

            int sutunIndex = 0;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (!col.Visible) continue;

                sutunIndex++;
                var cell = worksheet.Cell(satirIndex, sutunIndex);
                ExcelHucreDegeriYaz(cell, row.Cells[col.Index].Value);
            }
            satirIndex++;
        }

        worksheet.Columns().AdjustToContents();
        workbook.SaveAs(dosyaYolu);
    }

    public static void PdfReport(DataGridView grid, string raporTuru)
    {
        string dosyaYolu = GetDownloadsDosyaYolu($"{raporTuru}-{DateTime.Now:yyyyMMdd-HHmmss}.pdf");

        QuestPDF.Settings.License = LicenseType.Community;

        var visibleColumns = grid.Columns
            .Cast<DataGridViewColumn>()
            .Where(c => c.Visible)
            .ToList();

        var rowsData = grid.Rows
            .Cast<DataGridViewRow>()
            .Where(r => !r.IsNewRow)
            .Select(r => visibleColumns
                .Select(c => PdfHucreMetniBicimlendir(r.Cells[c.Index], c))
                .ToList())
            .ToList();

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(20);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Lato"));

                page.Header()
                    .Text(raporTuru)
                    .SemiBold().FontSize(14).FontColor(Colors.Blue.Darken2);

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        foreach (var _ in visibleColumns)
                            columns.RelativeColumn();
                    });

                    // Tablo başlıkları
                    table.Header(header =>
                    {
                        foreach (var col in visibleColumns)
                        {
                            header.Cell()
                                .Background(Colors.Grey.Lighten3)
                                .Border(0.5f).BorderColor(Colors.Grey.Medium)
                                .Padding(5)
                                .Text(col.HeaderText).SemiBold();
                        }
                    });

                    // Tablo satırları
                    foreach (var row in rowsData)
                    {
                        for (int i = 0; i < row.Count; i++)
                        {
                            var col = visibleColumns[i];
                            var cellContainer = table.Cell()
                                .Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                                .Padding(4);

                            if (col.DefaultCellStyle?.Alignment == DataGridViewContentAlignment.MiddleRight ||
                                col.DefaultCellStyle?.Alignment == DataGridViewContentAlignment.TopRight ||
                                col.DefaultCellStyle?.Alignment == DataGridViewContentAlignment.BottomRight)
                            {
                                cellContainer.AlignRight().Text(row[i]);
                            }
                            else
                            {
                                cellContainer.AlignLeft().Text(row[i]);
                            }
                        }
                    }
                });

                page.Footer()
                    .AlignRight()
                    .Text(x =>
                    {
                        x.Span("Sayfa ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
            });
        })
        .GeneratePdf(dosyaYolu);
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

    private static string PdfHucreMetniBicimlendir(DataGridViewCell cell, DataGridViewColumn col)
    {
        var deger = cell.Value;
        if (deger == null || deger == DBNull.Value)
            return string.Empty;

        var format = !string.IsNullOrWhiteSpace(cell.InheritedStyle?.Format)
            ? cell.InheritedStyle.Format
            : col.DefaultCellStyle?.Format;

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