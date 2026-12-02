using IsTakip.Services;
using Krypton.Toolkit;

namespace IsTakip.Forms;

/// <summary>
/// Ayarlar > Dil Yönetimi: dil ekleme, düzenleme, silme, aktif/pasif ve
/// varsayılan dil belirleme. İş kuralları <see cref="DilService"/> içindedir.
/// </summary>
public partial class FormDilYonetimi : Form
{
    // Seçili satır düzenleniyorsa kod burada tutulur; null ise "yeni dil" modu.
    private string? _duzenlenenKod;
    private bool _islemSuruyor;

    public FormDilYonetimi()
    {
        InitializeComponent();
        GridiAyarla();
    }

    private void FormDilYonetimi_Load(object sender, EventArgs e)
    {
        Yukle();
        YeniModaGec();
    }

    // =========================================================
    // GRID
    // =========================================================

    private void GridiAyarla()
    {
        gridDiller.AutoGenerateColumns = false;
        gridDiller.Columns.Clear();

        gridDiller.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colKod",
            HeaderText = DilService.Cevir("Kod"),
            DataPropertyName = nameof(DilSatiri.Kod),
            FillWeight = 18
        });

        gridDiller.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colAd",
            HeaderText = DilService.Cevir("Ad"),
            DataPropertyName = nameof(DilSatiri.Ad),
            FillWeight = 32
        });

        gridDiller.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colDurum",
            HeaderText = DilService.Cevir("Durum"),
            DataPropertyName = nameof(DilSatiri.DurumMetni),
            FillWeight = 14
        });

        gridDiller.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colVarsayilan",
            HeaderText = DilService.Cevir("Varsayılan"),
            DataPropertyName = nameof(DilSatiri.VarsayilanMetni),
            FillWeight = 14
        });

        gridDiller.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colCeviri",
            HeaderText = DilService.Cevir("Çeviri"),
            DataPropertyName = nameof(DilSatiri.CeviriSayisi),
            FillWeight = 12
        });

        gridDiller.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(244, 246, 248);
        gridDiller.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(55, 65, 81);
        gridDiller.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        gridDiller.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

        gridDiller.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        gridDiller.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
        gridDiller.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 235, 229);
        gridDiller.DefaultCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
        gridDiller.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
        gridDiller.BackgroundColor = Color.White;
        gridDiller.GridColor = Color.FromArgb(230, 232, 236);
        gridDiller.EnableHeadersVisualStyles = false;

        // Krypton kendi paletini kullanır; boş alan beyaz kalsın.
        gridDiller.StateCommon.Background.Color1 = Color.White;
        gridDiller.StateCommon.DataCell.Back.Color1 = Color.White;
        gridDiller.StateCommon.DataCell.Border.Color1 = Color.FromArgb(230, 232, 236);

        gridDiller.CellFormatting += Grid_CellFormatting;
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.CellStyle is null)
        {
            return;
        }

        if (gridDiller.Rows[e.RowIndex].DataBoundItem is not DilSatiri satir)
        {
            return;
        }

        string kolon = gridDiller.Columns[e.ColumnIndex].Name;

        if (kolon == "colDurum")
        {
            e.CellStyle.ForeColor = satir.Aktif
                ? Color.FromArgb(30, 105, 75)
                : Color.FromArgb(120, 120, 120);
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }
        else if (kolon == "colVarsayilan")
        {
            e.CellStyle.ForeColor = Color.FromArgb(30, 105, 75);
            e.CellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }
    }

    // =========================================================
    // VERİ
    // =========================================================

    private void Yukle()
    {
        var ceviriler = DilService.CeviriTablosuGetir();

        var satirlar = DilService.TumDilleriGetir()
            .Select(d => new DilSatiri
            {
                Kod = d.Kod,
                Ad = d.Ad,
                Aktif = d.IsActive,
                Varsayilan = d.IsDefault,
                CeviriSayisi = ceviriler.Count(c => c.DoluMu(d.Kod))
            })
            .ToList();

        string? secili = _duzenlenenKod;

        gridDiller.DataSource = satirlar;
        gridDiller.ClearSelection();

        if (secili is not null)
        {
            SeciliSatiriSec(secili);
        }
    }

    private void SeciliSatiriSec(string kod)
    {
        foreach (DataGridViewRow satir in gridDiller.Rows)
        {
            if (satir.DataBoundItem is DilSatiri d &&
                string.Equals(d.Kod, kod, StringComparison.OrdinalIgnoreCase))
            {
                satir.Selected = true;
                gridDiller.CurrentCell = satir.Cells[0];
                return;
            }
        }
    }

    private DilSatiri? SeciliDil()
    {
        return gridDiller.CurrentRow?.DataBoundItem as DilSatiri;
    }

    // =========================================================
    // MOD
    // =========================================================

    private void YeniModaGec()
    {
        _duzenlenenKod = null;

        txtKod.Clear();
        txtAd.Clear();
        txtKod.Enabled = true;
        btnKaydet.Values.Text = "Ekle";
        btnVazgec.Enabled = false;
        gridDiller.ClearSelection();
    }

    private void DuzenlemeModunaGec(DilSatiri satir)
    {
        _duzenlenenKod = satir.Kod;

        txtKod.Text = satir.Kod;
        txtAd.Text = satir.Ad;
        txtKod.Enabled = true;
        btnKaydet.Values.Text = "Güncelle";
        btnVazgec.Enabled = true;
    }

    // =========================================================
    // OLAYLAR
    // =========================================================

    private void gridDiller_SelectionChanged(object? sender, EventArgs e)
    {
        if (_islemSuruyor)
        {
            return;
        }

        if (SeciliDil() is { } satir)
        {
            DuzenlemeModunaGec(satir);
        }
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (_islemSuruyor)
        {
            return;
        }

        string kod = txtKod.Text.Trim();
        string ad = txtAd.Text.Trim();

        if (string.IsNullOrWhiteSpace(kod))
        {
            SupportService.HataGoster("Dil kodu boş olamaz (örn. de-DE).");
            txtKod.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(ad))
        {
            SupportService.HataGoster("Dil adı boş olamaz.");
            txtAd.Focus();
            return;
        }

        _islemSuruyor = true;

        try
        {
            string? eski = _duzenlenenKod;

            var sonuc = eski is null
                ? DilService.DilEkle(kod, ad)
                : DilService.DilGuncelle(eski, kod, ad);

            SupportService.MesajGoster(sonuc);

            if (!sonuc.Basarili)
            {
                return;
            }

            Yukle();
            YeniModaGec();
        }
        finally
        {
            _islemSuruyor = false;
        }
    }

    private void btnVazgec_Click(object? sender, EventArgs e)
    {
        YeniModaGec();
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (_islemSuruyor || SeciliDil() is not { } satir)
        {
            SupportService.HataGoster("Silmek için listeden bir dil seçin.");
            return;
        }

        if (!SupportService.SilmeOnayiVer(
                DilService.Cevir("'{0}' ({1}) dili ve tüm çevirileri silinsin mi?", satir.Ad, satir.Kod)))
        {
            return;
        }

        _islemSuruyor = true;

        try
        {
            var sonuc = DilService.DilSil(satir.Kod);
            SupportService.MesajGoster(sonuc);

            if (sonuc.Basarili)
            {
                Yukle();
                YeniModaGec();
            }
        }
        finally
        {
            _islemSuruyor = false;
        }
    }

    private void btnDurum_Click(object? sender, EventArgs e)
    {
        if (_islemSuruyor || SeciliDil() is not { } satir)
        {
            SupportService.HataGoster("İşlem için listeden bir dil seçin.");
            return;
        }

        _islemSuruyor = true;

        try
        {
            var sonuc = DilService.DilDurumDegistir(satir.Kod);
            SupportService.MesajGoster(sonuc);

            if (sonuc.Basarili)
            {
                Yukle();
            }
        }
        finally
        {
            _islemSuruyor = false;
        }
    }

    private void btnVarsayilan_Click(object? sender, EventArgs e)
    {
        if (_islemSuruyor || SeciliDil() is not { } satir)
        {
            SupportService.HataGoster("İşlem için listeden bir dil seçin.");
            return;
        }

        _islemSuruyor = true;

        try
        {
            var sonuc = DilService.DilVarsayilanYap(satir.Kod);
            SupportService.MesajGoster(sonuc);

            if (sonuc.Basarili)
            {
                Yukle();
            }
        }
        finally
        {
            _islemSuruyor = false;
        }
    }

    private void btnYenile_Click(object? sender, EventArgs e)
    {
        DilService.OnbellegiYenile();
        Yukle();
    }

    /// <summary>Grid'e bağlanan satır modeli.</summary>
    private sealed class DilSatiri
    {
        public string Kod { get; init; } = string.Empty;
        public string Ad { get; init; } = string.Empty;
        public bool Aktif { get; init; }
        public bool Varsayilan { get; init; }
        public int CeviriSayisi { get; init; }

        public string DurumMetni => Aktif
            ? DilService.Cevir("Aktif")
            : DilService.Cevir("Pasif");

        public string VarsayilanMetni => Varsayilan ? "✓" : string.Empty;
    }
}
