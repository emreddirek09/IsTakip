using IsTakip.Services;
using Krypton.Toolkit;

namespace IsTakip.Forms;

/// <summary>
/// Yöneticiye sistem sağlığını gösteren kontrol paneli.
/// Tüm veriler <see cref="SistemKontrolService"/> tarafından gerçek kaynaklardan okunur.
/// </summary>
public partial class FormSistemKontrol : Form
{
    private readonly SistemKontrolService _servis = new();
    private SistemKontrolRaporu? _rapor;
    private bool _calisiyor;

    private KryptonButton? _btnYedekAl;

    public FormSistemKontrol()
    {
        InitializeComponent();
        GridiAyarla();
        YedekButonuEkle();
    }

    /// <summary>
    /// Toolbar'a "Yedek Al" butonu ekler. Haftalık yedeği beklemek zorunda kalmadan
    /// elle yedek almayı ve ayarları (ör. SQL Server servis hesabı yetkisi)
    /// hemen denemeyi sağlar.
    /// </summary>
    private void YedekButonuEkle()
    {
        _btnYedekAl = new KryptonButton
        {
            Name = "btnYedekAl",
            Location = new Point(382, 16),
            Size = new Size(130, 34),
            TabIndex = 2,
            Values = { Text = "💾  Yedek Al" }
        };

        _btnYedekAl.StateCommon.Back.Color1 = Color.White;
        _btnYedekAl.StateCommon.Back.Color2 = Color.White;
        _btnYedekAl.StateCommon.Border.Color1 = Color.FromArgb(209, 213, 219);
        _btnYedekAl.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
        _btnYedekAl.StateCommon.Content.ShortText.Color1 = Color.FromArgb(31, 41, 55);
        _btnYedekAl.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 9.5F);
        _btnYedekAl.StateTracking.Back.Color1 = Color.FromArgb(243, 244, 246);
        _btnYedekAl.StateTracking.Back.Color2 = Color.FromArgb(243, 244, 246);

        _btnYedekAl.Click += BtnYedekAl_Click;
        pnlToolbar.Controls.Add(_btnYedekAl);
        _btnYedekAl.BringToFront();
    }

    private async void BtnYedekAl_Click(object? sender, EventArgs e)
    {
        if (_calisiyor)
        {
            return;
        }

        _calisiyor = true;

        if (_btnYedekAl is not null)
        {
            _btnYedekAl.Enabled = false;
        }

        string oncekiOzet = lblOzet.Text;
        lblOzet.Text = DilService.Cevir("Yedek alınıyor...");

        YedekSonucu? sonuc = null;

        try
        {
            sonuc = await Yedekleme.YedekAlAsync();
        }
        catch (Exception ex)
        {
            SupportService.HataGoster(DilService.Cevir("Yedek alınırken beklenmeyen bir hata oluştu."), ex);
        }
        finally
        {
            _calisiyor = false;

            if (_btnYedekAl is not null && !_btnYedekAl.IsDisposed)
            {
                _btnYedekAl.Enabled = true;
            }

            if (sonuc is null)
            {
                lblOzet.Text = oncekiOzet;
            }
        }

        if (sonuc is null)
        {
            return;
        }

        SupportService.MesajGoster((sonuc.Basarili, sonuc.Mesaj));

        // Yedek satırını hemen güncelle.
        await KontrolleriCalistirAsync();
    }

    private async void FormSistemKontrol_Load(object sender, EventArgs e)
    {
        await KontrolleriCalistirAsync();
    }

    // =========================================================
    // GRID
    // =========================================================

    private void GridiAyarla()
    {
        var grid = kryptonDataGridView1;

        grid.AutoGenerateColumns = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.RowHeadersVisible = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.BorderStyle = BorderStyle.None;
        grid.BackgroundColor = Color.White;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(230, 232, 236);
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.EnableHeadersVisualStyles = false;

        grid.Columns.Clear();

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colKontrol",
            HeaderText = DilService.Cevir("Kontrol"),
            DataPropertyName = nameof(KontrolSatiri.Baslik),
            FillWeight = 170
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colKategori",
            HeaderText = DilService.Cevir("Kategori"),
            DataPropertyName = nameof(KontrolSatiri.Kategori),
            FillWeight = 90
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colDurum",
            HeaderText = DilService.Cevir("Durum"),
            DataPropertyName = nameof(KontrolSatiri.DurumMetni),
            FillWeight = 80
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colMesaj",
            HeaderText = DilService.Cevir("Mesaj"),
            DataPropertyName = nameof(KontrolSatiri.Mesaj),
            FillWeight = 320
        });

        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(244, 246, 248);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(55, 65, 81);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        grid.ColumnHeadersHeight = 34;

        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        grid.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 235, 229);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
        grid.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
        grid.RowTemplate.Height = 30;

        grid.CellFormatting += Grid_CellFormatting;
        grid.SelectionChanged += Grid_SelectionChanged;
        grid.DataBindingComplete += (_, _) => SecileniGoster();
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.CellStyle == null)
            return;

        if (kryptonDataGridView1.Columns[e.ColumnIndex].Name == "colDurum" &&
            kryptonDataGridView1.Rows[e.RowIndex].DataBoundItem is KontrolSatiri satir)
        {
            (e.CellStyle.ForeColor, e.CellStyle.Font) = satir.Durum switch
            {
                KontrolDurumu.Basarili => (Color.FromArgb(30, 105, 75), new Font("Segoe UI", 9F, FontStyle.Bold)),
                KontrolDurumu.Uyari => (Color.FromArgb(163, 90, 0), new Font("Segoe UI", 9F, FontStyle.Bold)),
                KontrolDurumu.Hata => (Color.FromArgb(179, 38, 30), new Font("Segoe UI", 9F, FontStyle.Bold)),
                _ => (Color.FromArgb(75, 85, 99), new Font("Segoe UI", 9F, FontStyle.Bold))
            };
        }
    }

    private void Grid_SelectionChanged(object? sender, EventArgs e) => SecileniGoster();

    private void SecileniGoster()
    {
        if (kryptonDataGridView1.CurrentRow?.DataBoundItem is not KontrolSatiri satir)
        {
            lblDetayBaslik.Text = DilService.Cevir("Kontrol Detayı");
            txtDetay.Text = DilService.Cevir("Ayrıntısını görmek için listeden bir kontrol seçin.");
            return;
        }

        lblDetayBaslik.Text = $"{satir.Baslik} · {satir.DurumMetni}";

        string detay = string.IsNullOrWhiteSpace(satir.Detay)
            ? satir.Mesaj
            : satir.Detay;

        txtDetay.Text = detay.Replace("\n", Environment.NewLine);
        txtDetay.SelectionStart = 0;
        txtDetay.SelectionLength = 0;
    }

    // =========================================================
    // KONTROLLER
    // =========================================================

    private async void btnKontrolleriBaslat_Click(object sender, EventArgs e)
    {
        await KontrolleriCalistirAsync();
    }

    private async void btnRaporuYenile_Click(object sender, EventArgs e)
    {
        await KontrolleriCalistirAsync();
    }

    private async Task KontrolleriCalistirAsync()
    {
        if (_calisiyor)
            return;

        _calisiyor = true;
        btnKontrolleriBaslat.Enabled = false;
        btnRaporuYenile.Enabled = false;

        if (_btnYedekAl is not null)
        {
            _btnYedekAl.Enabled = false;
        }

        lblOzet.Text = DilService.Cevir("Kontroller çalışıyor...");
        lblOzet.ForeColor = Color.FromArgb(75, 85, 99);
        lblDurum.Text = DilService.Cevir("KONTROL EDİLİYOR");
        lblDurum.ForeColor = Color.FromArgb(75, 85, 99);
        Application.DoEvents();

        try
        {
            _rapor = await _servis.KontrolleriCalistirAsync();
            RaporuGoster(_rapor);
        }
        catch (Exception ex)
        {
            lblOzet.Text = DilService.Cevir("Kontroller çalıştırılamadı.");
            lblOzet.ForeColor = Color.FromArgb(179, 38, 30);
            lblDurum.Text = "HATA";
            lblDurum.ForeColor = Color.FromArgb(179, 38, 30);
            txtDetay.Text = ex.ToString();
        }
        finally
        {
            btnKontrolleriBaslat.Enabled = true;
            btnRaporuYenile.Enabled = true;

            if (_btnYedekAl is not null)
            {
                _btnYedekAl.Enabled = true;
            }

            _calisiyor = false;
        }
    }

    private void RaporuGoster(SistemKontrolRaporu rapor)
    {
        var satirlar = rapor.Sonuclar
            .Select(s => new KontrolSatiri
            {
                Baslik = s.Baslik,
                Kategori = s.Kategori,
                Durum = s.Durum,
                Mesaj = s.Mesaj,
                Detay = s.Detay
            })
            .ToList();

        kryptonDataGridView1.DataSource = satirlar;
        kryptonDataGridView1.ClearSelection();

        lblSonKontrol.Text = DilService.Cevir("Son kontrol:") + " " +
            rapor.KontrolZamani.ToString("dd.MM.yyyy HH:mm:ss");

        lblOzet.Text = DilService.Cevir("Başarılı {0}   ·   Uyarı {1}   ·   Hata {2}",
                rapor.BasariliSayisi, rapor.UyariSayisi, rapor.HataSayisi);

        switch (rapor.GenelDurum)
        {
            case KontrolDurumu.Hata:
                lblDurum.Text = DilService.Cevir("KRİTİK");
                lblDurum.ForeColor = Color.FromArgb(179, 38, 30);
                lblOzet.ForeColor = Color.FromArgb(179, 38, 30);
                pnlDurumStrip.StateCommon.Color1 = Color.FromArgb(179, 38, 30);
                break;
            case KontrolDurumu.Uyari:
                lblDurum.Text = DilService.Cevir("DİKKAT");
                lblDurum.ForeColor = Color.FromArgb(163, 90, 0);
                lblOzet.ForeColor = Color.FromArgb(163, 90, 0);
                pnlDurumStrip.StateCommon.Color1 = Color.FromArgb(224, 164, 88);
                break;
            default:
                lblDurum.Text = DilService.Cevir("SAĞLIKLI");
                lblDurum.ForeColor = Color.FromArgb(30, 105, 75);
                lblOzet.ForeColor = Color.FromArgb(30, 105, 75);
                pnlDurumStrip.StateCommon.Color1 = Color.FromArgb(47, 107, 79);
                break;
        }

        if (satirlar.Count > 0)
        {
            kryptonDataGridView1.Rows[0].Selected = true;
            kryptonDataGridView1.CurrentCell = kryptonDataGridView1.Rows[0].Cells[0];
        }
    }

    /// <summary>Grid'e bağlanan satır modeli.</summary>
    private sealed class KontrolSatiri
    {
        public string Baslik { get; init; } = string.Empty;
        public string Kategori { get; init; } = string.Empty;
        public KontrolDurumu Durum { get; init; }
        public string Mesaj { get; init; } = string.Empty;
        public string Detay { get; init; } = string.Empty;

        public string DurumMetni => Durum switch
        {
            KontrolDurumu.Basarili => DilService.Cevir("Başarılı"),
            KontrolDurumu.Uyari => DilService.Cevir("Uyarı"),
            KontrolDurumu.Hata => DilService.Cevir("Hata"),
            _ => DilService.Cevir("Bilgi")
        };
    }
}
