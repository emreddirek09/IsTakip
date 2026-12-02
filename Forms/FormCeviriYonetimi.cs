using System.Globalization;
using IsTakip.DTO;
using IsTakip.Services;
using Krypton.Toolkit;

namespace IsTakip.Forms;

/// <summary>
/// Ayarlar > Çeviri Yönetimi: tüm arayüz metinlerinin dil karşılıklarını
/// listeler, arar ve düzenler. Kayıt işlemleri <see cref="DilService"/> üzerinden yapılır.
/// Dil sütunları çalışma zamanında oluşturulur; yeni dil eklendiğinde kod değişikliği gerekmez.
/// </summary>
public partial class FormCeviriYonetimi : Form
{
    private const string AnahtarDili = DilService.VarsayilanDil;

    private readonly List<CeviriSatiriDto> _tum = new();
    private readonly List<string> _sutunDilleri = new();

    private readonly Dictionary<string, KryptonRichTextBox> _dilKutulari = new();
    private KryptonRichTextBox? _txtAnahtar;

    // null → yeni çeviri modu
    private string? _seciliAnahtar;

    private bool _islemSuruyor;
    private bool _yukleniyor;

    public FormCeviriYonetimi()
    {
        InitializeComponent();
    }

    private void FormCeviriYonetimi_Load(object sender, EventArgs e)
    {
        DilService.DillerDegisti += DillerDegisti;
        FormClosed += (_, _) => DilService.DillerDegisti -= DillerDegisti;

        GridAyarlari();
        KolonlariOlustur();
        DetayPaneliOlustur();
        Yukle();

        // Management ekranının kendi etiketleri de aktif dile çevrilir.
        DilService.FormuCevir(this);
    }

    private void DillerDegisti(object? sender, EventArgs e)
    {
        if (IsDisposed || !IsHandleCreated)
        {
            return;
        }

        KolonlariOlustur();
        DetayPaneliOlustur();
        Yukle();
    }

    // =========================================================
    // GRID
    // =========================================================

    private void GridAyarlari()
    {
        gridCeviriler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(244, 246, 248);
        gridCeviriler.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(55, 65, 81);
        gridCeviriler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        gridCeviriler.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

        gridCeviriler.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        gridCeviriler.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
        gridCeviriler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 235, 229);
        gridCeviriler.DefaultCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
        gridCeviriler.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
        gridCeviriler.BackgroundColor = Color.White;
        gridCeviriler.GridColor = Color.FromArgb(230, 232, 236);
        gridCeviriler.EnableHeadersVisualStyles = false;

        // Krypton kendi paletini kullanır; boş alan beyaz kalsın.
        gridCeviriler.StateCommon.Background.Color1 = Color.White;
        gridCeviriler.StateCommon.DataCell.Back.Color1 = Color.White;
        gridCeviriler.StateCommon.DataCell.Border.Color1 = Color.FromArgb(230, 232, 236);

        gridCeviriler.CellFormatting += Grid_CellFormatting;
    }

    /// <summary>Aktif dillere göre sütunları yeniden oluşturur.</summary>
    private void KolonlariOlustur()
    {
        _yukleniyor = true;

        try
        {
            gridCeviriler.Columns.Clear();
            _sutunDilleri.Clear();

            gridCeviriler.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colAnahtar",
                HeaderText = DilService.Cevir("Türkçe Kaynak"),
                FillWeight = 42
            });

            foreach (var dil in DilService.DilleriGetir())
            {
                if (string.Equals(dil.Kod, AnahtarDili, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                _sutunDilleri.Add(dil.Kod);

                gridCeviriler.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "col_" + dil.Kod,
                    HeaderText = dil.Ad,
                    FillWeight = 30
                });
            }

            gridCeviriler.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTarih",
                HeaderText = DilService.Cevir("Son Güncelleme"),
                FillWeight = 18
            });
        }
        finally
        {
            _yukleniyor = false;
        }
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || gridCeviriler.Rows[e.RowIndex].Tag is not CeviriSatiriDto satir)
        {
            return;
        }

        string kolon = gridCeviriler.Columns[e.ColumnIndex].Name;

        if (!kolon.StartsWith("col_", StringComparison.Ordinal))
        {
            return;
        }

        string kod = kolon.Substring(4);

        // Eksik çeviri görsel olarak ayrışsın.
        if (!satir.DoluMu(kod))
        {
            e.CellStyle.ForeColor = Color.FromArgb(179, 38, 30);
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        }
    }

    // =========================================================
    // VERİ
    // =========================================================

    private void Yukle()
    {
        _tum.Clear();
        _tum.AddRange(DilService.CeviriTablosuGetir());

        Filtrele();
    }

    private void Filtrele()
    {
        string arama = txtArama.Text.Trim();
        bool yalnizEksik = chkEksikler.Checked;

        IEnumerable<CeviriSatiriDto> sorgu = _tum;

        if (arama.Length > 0)
        {
            sorgu = sorgu.Where(s =>
                Icerir(s.Anahtar, arama) ||
                s.Metinler.Values.Any(v => Icerir(v, arama)));
        }

        if (yalnizEksik)
        {
            sorgu = sorgu.Where(s => _sutunDilleri.Any(k => !s.DoluMu(k)));
        }

        GridiDoldur(sorgu.ToList());
    }

    private void GridiDoldur(List<CeviriSatiriDto> satirlar)
    {
        _yukleniyor = true;

        try
        {
            gridCeviriler.Rows.Clear();

            foreach (var satir in satirlar)
            {
                var hucreler = new List<object>
                {
                    satir.Anahtar
                };

                foreach (var kod in _sutunDilleri)
                {
                    hucreler.Add(satir.Metin(kod));
                }

                hucreler.Add(satir.SonGuncelleme?.ToString("dd.MM.yyyy HH:mm") ?? "—");

                int index = gridCeviriler.Rows.Add(hucreler.ToArray());
                gridCeviriler.Rows[index].Tag = satir;
            }

            gridCeviriler.ClearSelection();

            lblSayi.Text = DilService.Cevir("{0} kayıt", satirlar.Count);
        }
        finally
        {
            _yukleniyor = false;
        }
    }

    private static bool Icerir(string? kaynak, string ara)
    {
        if (string.IsNullOrEmpty(kaynak))
        {
            return false;
        }

        return CultureInfo.GetCultureInfo("tr-TR").CompareInfo
            .IndexOf(kaynak, ara, CompareOptions.IgnoreCase) >= 0;
    }

    // =========================================================
    // DETAY PANELİ
    // =========================================================

    /// <summary>
    /// Seçili dil sayısına göre detay alanını yeniden kurar:
    /// Türkçe kaynak + her aktif dil için bir kutu.
    /// </summary>
    private void DetayPaneliOlustur()
    {
        pnlDetayIcerik.Controls.Clear();
        _dilKutulari.Clear();

        _txtAnahtar = YeniKutu(52);
        DetayAlaniEkle("Türkçe Kaynak (Anahtar)", _txtAnahtar);

        foreach (var dil in DilService.DilleriGetir())
        {
            if (string.Equals(dil.Kod, AnahtarDili, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var kutu = YeniKutu(52);
            _dilKutulari[dil.Kod] = kutu;
            DetayAlaniEkle($"{dil.Ad} ({dil.Kod})", kutu);
        }
    }

    private KryptonRichTextBox YeniKutu(int yukseklik)
    {
        return new KryptonRichTextBox
        {
            Width = pnlDetayIcerik.ClientSize.Width - 24,
            Height = yukseklik,
            Margin = new Padding(0, 2, 0, 8),
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            StateCommon = { Back = { Color1 = Color.White }, Border = { Color1 = Color.FromArgb(209, 213, 219), DrawBorders = PaletteDrawBorders.All } }
        };
    }

    private void DetayAlaniEkle(string etiket, Control alan)
    {
        var lbl = new KryptonLabel
        {
            AutoSize = true,
            Margin = new Padding(0, 6, 0, 0),
            Values = { Text = etiket }
        };
        lbl.StateCommon.ShortText.Color1 = Color.FromArgb(75, 85, 99);
        lbl.StateCommon.ShortText.Font = new Font("Segoe UI", 8.5F);

        pnlDetayIcerik.Controls.Add(lbl);
        pnlDetayIcerik.Controls.Add(alan);
    }

    private void DetayDoldur(CeviriSatiriDto satir)
    {
        _seciliAnahtar = satir.Anahtar;

        if (_txtAnahtar is not null)
        {
            _txtAnahtar.Text = satir.Anahtar;
        }

        foreach (var (kod, kutu) in _dilKutulari)
        {
            kutu.Text = satir.Metin(kod);
        }

        lblDetayBaslik.Values.Text = "Çeviri Detayı";
        btnKaydet.Values.Text = "Kaydet";
    }

    private void DetayiTemizle()
    {
        _seciliAnahtar = null;

        if (_txtAnahtar is not null)
        {
            _txtAnahtar.Clear();
            _txtAnahtar.Focus();
        }

        foreach (var kutu in _dilKutulari.Values)
        {
            kutu.Clear();
        }

        lblDetayBaslik.Values.Text = "Yeni Çeviri";
        btnKaydet.Values.Text = "Ekle";
    }

    private void SeciliSatiriSec(string anahtar)
    {
        foreach (DataGridViewRow satir in gridCeviriler.Rows)
        {
            if (satir.Tag is CeviriSatiriDto d &&
                string.Equals(d.Anahtar, anahtar, StringComparison.Ordinal))
            {
                satir.Selected = true;
                gridCeviriler.CurrentCell = satir.Cells[0];
                return;
            }
        }
    }

    // =========================================================
    // OLAYLAR
    // =========================================================

    private void gridCeviriler_SelectionChanged(object? sender, EventArgs e)
    {
        if (_yukleniyor)
        {
            return;
        }

        if (gridCeviriler.CurrentRow?.Tag is CeviriSatiriDto satir)
        {
            DetayDoldur(satir);
        }
    }

    private void txtArama_TextChanged(object? sender, EventArgs e)
    {
        if (_yukleniyor)
        {
            return;
        }

        Filtrele();
    }

    private void chkEksikler_CheckedChanged(object? sender, EventArgs e)
    {
        if (_yukleniyor)
        {
            return;
        }

        Filtrele();
    }

    private void btnYeni_Click(object? sender, EventArgs e)
    {
        _yukleniyor = true;

        try
        {
            gridCeviriler.ClearSelection();
        }
        finally
        {
            _yukleniyor = false;
        }

        DetayiTemizle();
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (_islemSuruyor || _txtAnahtar is null)
        {
            return;
        }

        string anahtar = _txtAnahtar.Text.Trim();

        if (string.IsNullOrWhiteSpace(anahtar))
        {
            SupportService.HataGoster(DilService.Cevir("Anahtar (Türkçe kaynak metin) boş olamaz."));
            _txtAnahtar.Focus();
            return;
        }

        // Yeni kayıtta anahtar başka bir satırda kullanılıyorsa reddet.
        if (_seciliAnahtar is null &&
            _tum.Any(x => string.Equals(x.Anahtar, anahtar, StringComparison.OrdinalIgnoreCase)))
        {
            SupportService.HataGoster(DilService.Cevir("'{0}' anahtarı zaten kayıtlı. Düzenlemek için listeden seçin.", anahtar));
            return;
        }

        _islemSuruyor = true;

        try
        {
            // Anahtar değiştiyse önce tüm dil kayıtlarını yeni anahtara taşı.
            if (_seciliAnahtar is not null &&
                !string.Equals(_seciliAnahtar, anahtar, StringComparison.Ordinal))
            {
                var anahtarSonuc = DilService.CeviriAnahtarGuncelle(_seciliAnahtar, anahtar);

                if (!anahtarSonuc.Basarili)
                {
                    SupportService.MesajGoster(anahtarSonuc);
                    return;
                }
            }

            var metinler = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                // Türkçe kaynak metin aynı zamanda anahtarın kendisidir.
                [AnahtarDili] = anahtar
            };

            foreach (var (kod, kutu) in _dilKutulari)
            {
                metinler[kod] = kutu.Text.Trim();
            }

            var sonuc = DilService.CeviriKaydet(anahtar, metinler);
            SupportService.MesajGoster(sonuc);

            if (!sonuc.Basarili)
            {
                return;
            }

            Yukle();
            SeciliSatiriSec(anahtar);
        }
        finally
        {
            _islemSuruyor = false;
        }
    }

    private void btnIptal_Click(object? sender, EventArgs e)
    {
        if (_seciliAnahtar is not null)
        {
            // Kaydedilmiş hâle geri dön.
            var guncel = _tum.FirstOrDefault(x =>
                string.Equals(x.Anahtar, _seciliAnahtar, StringComparison.Ordinal));

            if (guncel is not null)
            {
                DetayDoldur(guncel);
                return;
            }
        }

        DetayiTemizle();
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (_islemSuruyor)
        {
            return;
        }

        if (_seciliAnahtar is null)
        {
            SupportService.HataGoster(DilService.Cevir("Silmek için listeden bir çeviri seçin."));
            return;
        }

        if (!SupportService.SilmeOnayiVer(
                DilService.Cevir("'{0}' anahtarı ve tüm dil karşılıkları silinsin mi?", _seciliAnahtar)))
        {
            return;
        }

        _islemSuruyor = true;

        try
        {
            var sonuc = DilService.CeviriSil(_seciliAnahtar);
            SupportService.MesajGoster(sonuc);

            if (sonuc.Basarili)
            {
                Yukle();
                DetayiTemizle();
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
        KolonlariOlustur();
        Yukle();
        DetayiTemizle();
    }
}
