using IsTakip.DTO;
using IsTakip.Export;
using IsTakip.Repositories;
using IsTakip.Services;
using Krypton.Toolkit;
using Serilog;
using System.Diagnostics;

namespace IsTakip.Forms;

public partial class FormRapor : Form
{
    private readonly ParametreService _parametreService = new ParametreService();
    private readonly GelirService _gelirService = new GelirService();
    private readonly GiderService _giderService = new GiderService();

    private int _aktifSayfa = 1;
    private int _toplamSayfa = 1;
    private const int SayfaBasinaGosterim = 20;
    private bool _yukleniyor = false;
    private string _raporTuru = DilService.Cevir("Gelir Raporları");
    private bool _gelirRaporu = true;

    public FormRapor()
    {
        InitializeComponent();
    }

    // ===================== FORM LOAD =====================
    private async void FormRapor_Load(object sender, EventArgs e)
    {
        GelirGridViewAyarla();
        await FiltreVerileriniYukle();
        GelirPaneliniGoster();
        await GetGelirListesi();
    }

    private async Task FiltreVerileriniYukle()
    {
        try
        {
            comboGelirTuru.DataSource = await _parametreService.GetAllGelirTurleri();
            comboGelirTuru.DisplayMember = nameof(GelirTuruDto.GelirTuruName);
            comboGelirTuru.ValueMember = nameof(GelirTuruDto.Id);

            comboOdemeTuru.DataSource = await _parametreService.GetAllOdemeTipleri();
            comboOdemeTuru.DisplayMember = nameof(OdemeTipiDto.OdemeTipiName);
            comboOdemeTuru.ValueMember = nameof(OdemeTipiDto.Id);

            comboGelirTuru.SelectedIndex = -1;
            comboOdemeTuru.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            SupportService.HataGoster(DilService.Cevir("Filtre verileri yüklenirken hata oluştu."), ex);
        }
    }

    private async Task GiderFiltreVerileriniYukle()
    {
        try
        {
            comboGiderTuru.DataSource = await _giderService.GetAllGiderKategorileri();
            comboGiderTuru.DisplayMember = nameof(GiderKategoriDto.GiderKategoriName);
            comboGiderTuru.ValueMember = nameof(GiderKategoriDto.Id);

            comboGiderOdemeYontemi.DataSource = await _parametreService.GetAllOdemeTipleri();
            comboGiderOdemeYontemi.DisplayMember = nameof(OdemeTipiDto.OdemeTipiName);
            comboGiderOdemeYontemi.ValueMember = nameof(OdemeTipiDto.Id);

            // DataSource atanınca ilk eleman otomatik seçilir ve filtre yanlışlıkla uygulanır.
            // Bu yüzden seçimi temizliyoruz.
            comboGiderTuru.SelectedIndex = -1;
            comboGiderOdemeYontemi.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            SupportService.HataGoster(DilService.Cevir("Filtre verileri yüklenirken hata oluştu."), ex);
        }
    }

    private void GelirGridViewAyarla()
    {
        var grid = kryptonDataGridView1;

        grid.AutoGenerateColumns = false;
        grid.Columns.Clear();
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colId",
            HeaderText = "ID",
            DataPropertyName = "Id",
            Visible = false
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTarih",
            HeaderText = DilService.Cevir("Tarih"),
            DataPropertyName = "Tarih",
            DefaultCellStyle = { Format = "dd.MM.yyyy HH:mm" }
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colMusteri",
            HeaderText = DilService.Cevir("Müşteri Adı"),
            DataPropertyName = "MusteriAdi"
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colMusteriTelefon",
            HeaderText = DilService.Cevir("Müşteri Telefon"),
            DataPropertyName = "MusteriTelefon"
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colGelirTuru",
            HeaderText = DilService.Cevir("Gelir Türü"),
            DataPropertyName = "GelirTuru"
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colPlaka",
            HeaderText = DilService.Cevir("Plaka"),
            DataPropertyName = "Plaka"
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colIslem",
            HeaderText = DilService.Cevir("Yapılan İşlem"),
            DataPropertyName = "YapilanIslem"
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colOdeme",
            HeaderText = DilService.Cevir("Ödeme Yöntemi"),
            DataPropertyName = "OdemeYontemi"
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTutar",
            HeaderText = DilService.Cevir("Tutar"),
            DataPropertyName = "Tutar",
            DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight },
            FillWeight = 50
        });
    }

    private void GiderGridViewAyarla()
    {
        var grid = kryptonDataGridView1;

        grid.AutoGenerateColumns = false;
        grid.Columns.Clear();
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colId",
            HeaderText = "ID",
            DataPropertyName = "Id",
            Visible = false
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTarih",
            HeaderText = DilService.Cevir("Tarih"),
            DataPropertyName = "OlusturmaTarihi",
            DefaultCellStyle = { Format = "dd.MM.yyyy HH:mm" }
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colGiderKategoriName",
            HeaderText = DilService.Cevir("Gider Türü"),
            DataPropertyName = "GiderKategoriName"
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colGiderAciklama",
            HeaderText = DilService.Cevir("Gider Açıklaması"),
            DataPropertyName = "Aciklama"
        });


        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colOdeme",
            HeaderText = DilService.Cevir("Ödeme Yöntemi"),
            DataPropertyName = nameof(GiderDto.OdemeYöntemiName)
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTutar",
            HeaderText = DilService.Cevir("Tutar"),
            DataPropertyName = "Tutar",
            DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight },
            FillWeight = 50
        });
    }

    private GelirFiltreDto FiltreOlustur()
    {
        return new GelirFiltreDto
        {
            sayfaNumarasi = _aktifSayfa,
            sayfaBasinaKayit = SayfaBasinaGosterim,
            GelirTuru = comboGelirTuru.SelectedIndex < 0 ? null : (int?)comboGelirTuru.SelectedValue,
            OdemeYontemi = comboOdemeTuru.SelectedIndex < 0 ? null : (int?)comboOdemeTuru.SelectedValue,
            MusteriAdi = string.IsNullOrWhiteSpace(txtMusteri.Text) ? null : txtMusteri.Text.Trim(),
            YapilanIslem = string.IsNullOrWhiteSpace(txtYapilanIslem.Text) ? null : txtYapilanIslem.Text.Trim(),
            Plaka = string.IsNullOrWhiteSpace(txtPlaka.Text) ? null : txtPlaka.Text.Trim()
        };
    }
    private GiderDto GiderFiltreOlustur()
    {
        return new GiderDto
        {
            sayfaNumarasi = _aktifSayfa,
            sayfaBasinaKayit = SayfaBasinaGosterim,
            OdemeYöntemiId = comboGiderOdemeYontemi.SelectedIndex < 0 ? null : (int?)comboGiderOdemeYontemi.SelectedValue,
            GiderKategoriId = comboGiderTuru.SelectedIndex < 0 ? null : (int?)comboGiderTuru.SelectedValue,
            Aciklama = string.IsNullOrWhiteSpace(txtGiderIcerik.Text) ? null : txtGiderIcerik.Text.Trim()
        };
    }

    private async Task GetGelirListesi()
    {
        if (_yukleniyor) return;
        _yukleniyor = true;

        try
        {
            var sonuc = await _gelirService.GetSayfaliGelirler(FiltreOlustur());

            kryptonDataGridView1.DataSource = sonuc.Kayitlar;

            _toplamSayfa = (int)Math.Ceiling((double)sonuc.ToplamKayitSayisi / SayfaBasinaGosterim);
            if (_toplamSayfa < 1) _toplamSayfa = 1;

            if (_aktifSayfa > _toplamSayfa)
            {
                _aktifSayfa = _toplamSayfa;
                _yukleniyor = false;
                await GetGelirListesi();
                return;
            }

            SayfaDurumunuGuncelle(sonuc.ToplamKayitSayisi);
            await OzetGuncelleAsync();
        }
        catch (Exception ex)
        {
            SupportService.HataGoster(DilService.Cevir("Gelir listesi alınırken hata oluştu."), ex);
        }
        finally
        {
            _yukleniyor = false;
        }
    }


    private async Task GetGiderListesi()
    {
        if (_yukleniyor) return;
        _yukleniyor = true;

        try
        {
            var sonuc = await _giderService.GetAllWithDetails2(GiderFiltreOlustur());

            kryptonDataGridView1.DataSource = sonuc.Kayitlar;

            _toplamSayfa = (int)Math.Ceiling((double)sonuc.ToplamKayitSayisi / SayfaBasinaGosterim);
            if (_toplamSayfa < 1) _toplamSayfa = 1;

            if (_aktifSayfa > _toplamSayfa)
            {
                _aktifSayfa = _toplamSayfa;
                _yukleniyor = false;
                await GetGiderListesi();
                return;
            }

            SayfaDurumunuGuncelle(sonuc.ToplamKayitSayisi);
            await OzetGuncelleAsync();
        }
        catch (Exception ex)
        {
            SupportService.HataGoster(DilService.Cevir("Gider listesi alınırken hata oluştu."), ex);
        }
        finally
        {
            _yukleniyor = false;
        }
    }

    private void SayfaDurumunuGuncelle(int toplamKayit)
    {
        btnOncekiSayfa.Enabled = _aktifSayfa > 1;
        btnSonrakiSayfa.Enabled = _aktifSayfa < _toplamSayfa;
        string sayfa = DilService.Cevir("Sayfa");
        string toplam = DilService.Cevir("Toplam");
        string kayit = DilService.Cevir("kayıt");

        lblSayfaBilgi.Text = $"{sayfa} {_aktifSayfa} / {_toplamSayfa}   ({toplam} {toplamKayit} {kayit})";
    }

    /// <summary>
    /// Ekrandaki özet satırını (Toplam / Nakit / Kart) güncel filtreye göre yeniler.
    /// Aynı değerler PDF ve Excel çıktısındaki özet kartlarında da kullanılır.
    /// </summary>
    private async Task OzetGuncelleAsync()
    {
        try
        {
            // Etiketler çevrilir; para birimi ve sayı biçimi aynı kalır.
            string etToplam = DilService.Cevir("Toplam");
            string etNakit = DilService.Cevir("Nakit");
            string etKart = DilService.Cevir("Kart");

            if (_gelirRaporu)
            {
                var (toplam, nakit, kart) = await _gelirService.GetGelirOzetAsync(FiltreOlustur());
                lblOzet.Text = $"{etToplam}: {toplam:N2} ₺     {etNakit}: {nakit:N2} ₺     {etKart}: {kart:N2} ₺";
            }
            else
            {
                var (toplam, nakit, kart) = await _giderService.GetGiderOzetAsync(GiderFiltreOlustur());
                lblOzet.Text = $"{etToplam}: {toplam:N2} ₺     {etNakit}: {nakit:N2} ₺     {etKart}: {kart:N2} ₺";
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, DilService.Cevir("Rapor özeti hesaplanamadı."));
            lblOzet.Text = DilService.Cevir("Toplam hesaplanamadı.");
        }
    }

    private async void btnListele_Click(object sender, EventArgs e)
    {
        _aktifSayfa = 1;
        await GetGelirListesi();
    }

    private async void btnFiltreTemizle_Click(object sender, EventArgs e)
    {
        txtMusteri.Clear();
        txtPlaka.Clear();
        txtYapilanIslem.Clear();
        comboGelirTuru.SelectedIndex = -1;
        comboOdemeTuru.SelectedIndex = -1;

        _aktifSayfa = 1;
        await GetGelirListesi();
    }

    private async void btnOncekiSayfa_Click(object sender, EventArgs e)
    {
        if (_aktifSayfa > 1)
        {
            _aktifSayfa--;
            await GetGelirListesi();
        }
    }

    private async void btnSonrakiSayfa_Click(object sender, EventArgs e)
    {
        if (_aktifSayfa < _toplamSayfa)
        {
            _aktifSayfa++;
            await GetGelirListesi();
        }
    }


    private async void GelirPaneliniGoster()
    {
        gelirPanelFiltre.Visible = true;
        giderPanelFiltre.Visible = false;
        _raporTuru = btnGelirRapor.Text;
        _gelirRaporu = true;
        GelirGridViewAyarla();
        await FiltreVerileriniYukle();
        await GetGelirListesi();
    }

    private async void GiderPaneliniGoster()
    {
        gelirPanelFiltre.Visible = false;
        giderPanelFiltre.Visible = true;
        _raporTuru = btnGiderRapor.Text;
        _gelirRaporu = false;
        GiderGridViewAyarla();
        await GiderFiltreVerileriniYukle();
        await GetGiderListesi();
    }

    private void btnGelirRapor_Click(object sender, EventArgs e) => GelirPaneliniGoster();

    private void btnGiderRapor_Click(object sender, EventArgs e) => GiderPaneliniGoster();

    private async void btnGiderListele_Click(object sender, EventArgs e)
    {
        await GetGiderListesi();
    }

    private async void btnGiderTemizle_Click(object sender, EventArgs e)
    {
        txtGiderIcerik.Clear();
        comboGiderOdemeYontemi.SelectedIndex = -1;
        comboGiderTuru.SelectedIndex = -1;

        _aktifSayfa = 1;

        await GetGiderListesi();
    }

    /// <summary>
    /// Dışa aktarılacak tabloyu ve filtreye göre hesaplanan özet kartlarını hazırlar.
    /// Grid anlık görüntüsü UI thread'inde alınır; toplamlar servis üzerinden hesaplanır.
    /// </summary>
    private async Task<RaporTablo> RaporTablosuOlusturAsync()
    {
        var tablo = GridToReport.TabloOlustur(kryptonDataGridView1);

        if (_gelirRaporu)
        {
            var (toplam, nakit, kart) = await _gelirService.GetGelirOzetAsync(FiltreOlustur());

            tablo.Ozet.Add((DilService.Cevir("Toplam Gelir"), $"{toplam:N2} ₺"));
            tablo.Ozet.Add((DilService.Cevir("Nakit Gelir"), $"{nakit:N2} ₺"));
            tablo.Ozet.Add((DilService.Cevir("Kart Gelir"), $"{kart:N2} ₺"));
        }
        else
        {
            var (toplam, nakit, kart) = await _giderService.GetGiderOzetAsync(GiderFiltreOlustur());

            tablo.Ozet.Add((DilService.Cevir("Toplam Gider"), $"{toplam:N2} ₺"));
            tablo.Ozet.Add((DilService.Cevir("Nakit Gider"), $"{nakit:N2} ₺"));
            tablo.Ozet.Add((DilService.Cevir("Kart Gider"), $"{kart:N2} ₺"));
        }

        return tablo;
    }

    private async void btnToPdf_Click(object sender, EventArgs e)
    {
        if (Disposing || IsDisposed)
            return;

        // DataGridView yalnızca UI thread'inde okunabilir: anlık görüntüyü burada alıyoruz.
        var tablo = await RaporTablosuOlusturAsync();

        if (tablo.Satirlar.Count == 0)
        {
            SupportService.HataGoster(DilService.Cevir("Aktarılacak kayıt bulunamadı."));
            return;
        }

        btnToPdf.Enabled = false;
        using var loading = new FormLoading(DilService.Cevir("Rapor oluşturuluyor..."));
        loading.Show(this);
        loading.Refresh();

        try
        {
            string? dosyaYolu = await Task.Run(() => GridToReport.PdfReport(tablo, _raporTuru));

            if (dosyaYolu != null)
            {
                Log.Information("PDF raporu oluşturuldu: {DosyaYolu}", dosyaYolu);
                SupportService.BilgiGoster(DilService.Cevir("PDF raporu oluşturuldu:\n{0}", dosyaYolu));
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "PDF raporu oluşturulamadı.");
            SupportService.HataGoster(DilService.Cevir("PDF raporu oluşturulamadı."), ex);
        }
        finally
        {
            if (!loading.IsDisposed)
            {
                loading.Close();
            }
            btnToPdf.Enabled = true;
        }
    }


    private async void btnExcel_Click(object sender, EventArgs e)
    {
        if (Disposing || IsDisposed)
            return;

        // DataGridView yalnızca UI thread'inde okunabilir: anlık görüntüyü burada alıyoruz.
        var tablo = await RaporTablosuOlusturAsync();

        if (tablo.Satirlar.Count == 0)
        {
            SupportService.HataGoster(DilService.Cevir("Aktarılacak kayıt bulunamadı."));
            return;
        }

        btnExcel.Enabled = false;
        using var loading = new FormLoading(DilService.Cevir("Rapor oluşturuluyor..."));
        loading.Show(this);
        loading.Refresh();

        try
        {
            string? dosyaYolu = await Task.Run(() => GridToReport.ExcelReport(tablo, _raporTuru));

            if (dosyaYolu != null)
            {
                Log.Information(DilService.Cevir("Excel raporu oluşturuldu: {DosyaYolu}"), dosyaYolu);
                SupportService.BilgiGoster(DilService.Cevir("Excel raporu oluşturuldu:\n{0}", dosyaYolu));
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, DilService.Cevir("Excel raporu oluşturulamadı."));
            SupportService.HataGoster(DilService.Cevir("Excel raporu oluşturulamadı."), ex);
        }
        finally
        {
            if (!loading.IsDisposed)
            {
                loading.Close();
            }
            btnExcel.Enabled = true;
        }
    }
}