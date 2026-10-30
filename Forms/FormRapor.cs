using IsTakip.DTO;
using IsTakip.Repositories;
using IsTakip.Services;
using Krypton.Toolkit;

namespace IsTakip.Forms;

public partial class FormRapor : Form
{
    private readonly ParametreService _parametreService = new ParametreService();
    private readonly GelirService _gelirService = new GelirService();

    private int _aktifSayfa = 1;
    private int _toplamSayfa = 1;
    private const int SayfaBasinaGosterim = 20;
    private bool _yukleniyor = false;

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

    // ===================== FİLTRE VERİLERİ =====================
    private async Task FiltreVerileriniYukle()
    {
        try
        {
            comboAracTuru.DataSource = await _parametreService.GetAllAracTipleri();
            comboAracTuru.DisplayMember = nameof(AracTipiDto.AracTipiName);
            comboAracTuru.ValueMember = nameof(AracTipiDto.Id);

            comboOdemeTuru.DataSource = await _parametreService.GetAllOdemeTipleri();
            comboOdemeTuru.DisplayMember = nameof(OdemeTipiDto.OdemeTipiName);
            comboOdemeTuru.ValueMember = nameof(OdemeTipiDto.Id);

            // DataSource atanınca ilk eleman otomatik seçilir ve filtre yanlışlıkla uygulanır.
            // Bu yüzden seçimi temizliyoruz.
            comboAracTuru.SelectedIndex = -1;
            comboOdemeTuru.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Filtre verileri yüklenirken hata oluştu:\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ===================== GRID AYARLARI =====================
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
            HeaderText = "Tarih",
            DataPropertyName = "Tarih",
            DefaultCellStyle = { Format = "dd.MM.yyyy HH:mm" }
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colMusteri",
            HeaderText = "Müşteri Adı",
            DataPropertyName = "MusteriAdi"
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colMusteriTelefon",
            HeaderText = "Müşteri Telefon",
            DataPropertyName = "MusteriTelefon"
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colArac",
            HeaderText = "Araç Türü",
            DataPropertyName = "AracTuru"
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colPlaka",
            HeaderText = "Plaka",
            DataPropertyName = "Plaka"
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colIslem",
            HeaderText = "Yapılan İşlem",
            DataPropertyName = "YapilanIslem"
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colOdeme",
            HeaderText = "Ödeme Yöntemi",
            DataPropertyName = "OdemeYontemi"
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTutar",
            HeaderText = "Tutar",
            DataPropertyName = "Tutar",
            DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight },
            FillWeight = 50
        });
    }

    // ===================== FİLTRE DTO =====================
    private GelirFiltreDto FiltreOlustur()
    {
        return new GelirFiltreDto
        {
            sayfaNumarasi = _aktifSayfa,
            sayfaBasinaKayit = SayfaBasinaGosterim,
            AracTuru = comboAracTuru.SelectedIndex < 0 ? null : (int?)comboAracTuru.SelectedValue,
            OdemeYontemi = comboOdemeTuru.SelectedIndex < 0 ? null : (int?)comboOdemeTuru.SelectedValue,
            MusteriAdi = string.IsNullOrWhiteSpace(txtMusteri.Text) ? null : txtMusteri.Text.Trim(),
            YapilanIslem = string.IsNullOrWhiteSpace(txtYapilanIslem.Text) ? null : txtYapilanIslem.Text.Trim(),
            Plaka = string.IsNullOrWhiteSpace(txtPlaka.Text) ? null : txtPlaka.Text.Trim()
        };
    }

    // ===================== LİSTELEME =====================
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

            // Filtre sonrası sayfa sayısı azaldıysa son sayfaya çek
            if (_aktifSayfa > _toplamSayfa)
            {
                _aktifSayfa = _toplamSayfa;
                _yukleniyor = false;
                await GetGelirListesi();
                return;
            }

            SayfaDurumunuGuncelle(sonuc.ToplamKayitSayisi);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Gelir listesi alınırken hata oluştu:\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _yukleniyor = false;
        }
    }

    // Sayfa butonlarını ve bilgi etiketini günceller
    // NOT: Forma "lblSayfaBilgi" adında bir Label eklemelisin.
    private void SayfaDurumunuGuncelle(int toplamKayit)
    {
        btnOncekiSayfa.Enabled = _aktifSayfa > 1;
        btnSonrakiSayfa.Enabled = _aktifSayfa < _toplamSayfa;
        lblSayfaBilgi.Text = $"Sayfa {_aktifSayfa} / {_toplamSayfa}   (Toplam {toplamKayit} kayıt)";
    }

    // ===================== BUTON OLAYLARI =====================
    private async void btnListele_Click(object sender, EventArgs e)
    {
        _aktifSayfa = 1; // yeni filtre = ilk sayfadan başla
        await GetGelirListesi();
    }

    private async void btnFiltreTemizle_Click(object sender, EventArgs e)
    {
        txtMusteri.Clear();
        txtPlaka.Clear();
        txtYapilanIslem.Clear();
        comboAracTuru.SelectedIndex = -1;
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

    // Enter tuşuyla arama (txtMusteri, txtPlaka, txtYapilanIslem için KeyDown olayına bağla)
    private async void FiltreTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            _aktifSayfa = 1;
            await GetGelirListesi();
        }
    }

    // ===================== GELİR / GİDER PANEL GEÇİŞİ =====================
    private void GelirPaneliniGoster()
    {
        gelirPanelFiltre.Visible = true;
        giderPanelFiltre.Visible = false;
    }

    private void GiderPaneliniGoster()
    {
        gelirPanelFiltre.Visible = false;
        giderPanelFiltre.Visible = true;
    }

    private void btnGelirRapor_Click(object sender, EventArgs e) => GelirPaneliniGoster();

    private void btnGiderRapor_Click(object sender, EventArgs e) => GiderPaneliniGoster();
}