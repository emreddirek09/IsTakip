using IsTakip.DTO;
using IsTakip.Repositories;
using IsTakip.Services;
using Krypton.Toolkit;

namespace IsTakip.Forms;

public partial class FormRapor : Form
{
    public FormRapor()
    {
        InitializeComponent();
    }
    private int AktifSayfa = 1;
    private int _SayfaBasinaGosterim = 20;
    private int toplamSayfa = 1;
    private readonly ParametreService _parametreService = new ParametreService();
    private readonly GelirService _gelirService = new GelirService();
    private async void FormRapor_Load(object sender, EventArgs e)
    {
        await VerileriGetir();
        GelirGridViewAyarla();
        await GetGelirListesi();
        kryptonPanel3.Hide();




    }
    private void btnFiltreTemizle_Click(object sender, EventArgs e)
    {
        txtMusteri.Text = "";
        txtPlaka.Text = "";
        txtYapilanIslem.Text = "";
        comboAracTuru.SelectedIndex = -1;
        comboOdemeTuru.SelectedIndex = -1;

    }

    private async Task VerileriGetir()
    {
        comboAracTuru.DataSource = await _parametreService.GetAllAracTipleri();
        comboAracTuru.DisplayMember = nameof(AracTipiDto.AracTipiName);
        comboAracTuru.ValueMember = nameof(AracTipiDto.Id);

        comboOdemeTuru.DataSource = await _parametreService.GetAllOdemeTipleri();
        comboOdemeTuru.DisplayMember = nameof(OdemeTipiDto.OdemeTipiName);
        comboOdemeTuru.ValueMember = nameof(OdemeTipiDto.Id);
    }
    private async void btnListele_Click(object sender, EventArgs e)
    {
        await GetGelirListesi();
    }

    private void GelirGridViewAyarla()
    {
        kryptonDataGridView1.AutoGenerateColumns = false;
        kryptonDataGridView1.Columns.Clear();
        kryptonDataGridView1.AllowUserToAddRows = false;
        kryptonDataGridView1.AllowUserToDeleteRows = false;
        kryptonDataGridView1.ReadOnly = true;
        kryptonDataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        kryptonDataGridView1.MultiSelect = false;
        kryptonDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colId",
            HeaderText = "ID",
            DataPropertyName = "Id",
            Visible = false
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTarih",
            HeaderText = "Tarih",
            DataPropertyName = "Tarih",
            DefaultCellStyle = { Format = "dd.MM.yyyy HH:mm" }
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colMusteri",
            HeaderText = "Müşteri Adı",
            DataPropertyName = "MusteriAdi"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colMusteriTelefon",
            HeaderText = "Müşteri Telefon",
            DataPropertyName = "MusteriTelefon"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colArac",
            HeaderText = "Araç Türü",
            DataPropertyName = "AracTuru"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colIslem",
            HeaderText = "Yapılan İşlem",
            DataPropertyName = "YapilanIslem"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colOdeme",
            HeaderText = "Ödeme Yöntemi",
            DataPropertyName = "OdemeYontemi"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colPlaka",
            HeaderText = "Plaka",
            DataPropertyName = "Plaka"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTutar",
            HeaderText = "Tutar",
            DataPropertyName = "Tutar",
            DefaultCellStyle = { Format = "N2" },
            FillWeight = 50
        });

    }
    private async Task GetGelirListesi()
    {

        var sonuc = await _gelirService.GetSayfaliGelirler(new GelirFiltreDto
        {
            sayfaNumarasi = AktifSayfa,
            sayfaBasinaKayit = _SayfaBasinaGosterim,
            AracTuru = comboAracTuru.SelectedValue == null ? null : (int?)comboAracTuru.SelectedValue,
            OdemeYontemi = comboOdemeTuru.SelectedValue == null ? null : (int?)comboOdemeTuru.SelectedValue,
            MusteriAdi = string.IsNullOrWhiteSpace(txtMusteri.Text) ? null : txtMusteri.Text,
            YapilanIslem = string.IsNullOrWhiteSpace(txtYapilanIslem.Text) ? null : txtYapilanIslem.Text,
            Plaka = string.IsNullOrWhiteSpace(txtPlaka.Text) ? null : txtPlaka.Text

        });
        kryptonDataGridView1.DataSource = sonuc.Kayitlar;
        toplamSayfa = (int)Math.Ceiling((double)sonuc.ToplamKayitSayisi / _SayfaBasinaGosterim);
        if (toplamSayfa == 0) toplamSayfa = 1;


    }
    private async void btnOncekiSayfa_Click(object sender, EventArgs e)
    {
        if (AktifSayfa > 1)
        {
            AktifSayfa--;
            await GetGelirListesi();
        }

    }

    private async void btnSonrakiSayfa_Click(object sender, EventArgs e)
    {
        if (AktifSayfa < toplamSayfa)
        {
            AktifSayfa++;
            await GetGelirListesi();
        }
    }

    private void btnGelirRapor_Click(object sender, EventArgs e)
    {

    }

    private void btnGiderRapor_Click(object sender, EventArgs e)
    {

    }
}
