using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace IsTakip.Export;

public class GridToReport
{
    public static void ExcelReport(DataGridView grid, string raporTuru)
    {
        string dosyaYolu = GetDownloadsDosyaYolu($"Rapor-{DateTime.Now:yyyyMMdd-HHmmss}.xlsx");

        if (grid.Rows.Count == 0)
            return;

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
                var deger = row.Cells[col.Index].Value;
                worksheet.Cell(satirIndex, sutunIndex).Value = deger?.ToString() ?? string.Empty;
            }
            satirIndex++;
        }

        worksheet.Columns().AdjustToContents();
        workbook.SaveAs(dosyaYolu);
    }
    public static void PdfReport(DataGridView grid, string raporTuru)
    {
        string dosyaYolu = GetDownloadsDosyaYolu($"Rapor-{DateTime.Now:yyyyMMdd-HHmmss}.pdf");

        QuestPDF.Settings.License = LicenseType.Community;

        var visibleColumns = grid.Columns
            .Cast<DataGridViewColumn>()
            .Where(c => c.Visible)
            .ToList();

        var rowsData = grid.Rows
            .Cast<DataGridViewRow>()
            .Where(r => !r.IsNewRow)
            .Select(r => visibleColumns
                .Select(c => r.Cells[c.Index].Value?.ToString() ?? string.Empty)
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
                        foreach (var cellText in row)
                        {
                            table.Cell()
                                .Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                                .Padding(4)
                                .Text(cellText);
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
}