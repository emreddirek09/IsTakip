using IsTakip.DTO;
using IsTakip.Entities;
using IsTakip.Repositories;
using IsTakip.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace IsTakip
{
    public partial class GelirKaydi : Form
    {
        public GelirKaydi()
        {
            InitializeComponent();
        }

        public GelirKaydi(GelirListeDto kayit)
        {
            InitializeComponent();
            _duzenlenecekKayit = kayit;
        }
        GelirService _gelir = new GelirService();
        ParametreService _parametre = new ParametreService();

        private readonly GelirListeDto? _duzenlenecekKayit;
        private bool DuzenlemeModu => _duzenlenecekKayit != null;
         
        private async void GelirKaydi_Load(object sender, EventArgs e)
        {
            comboAracTuru.DataSource = await _parametre.GetAllAracTipleri();
            comboAracTuru.DisplayMember = nameof(AracTipiDto.AracTipiName);
            comboAracTuru.ValueMember = nameof(AracTipiDto.Id);

            comboOdemeTipi.DataSource = await _parametre.GetAllOdemeTipleri();
            comboOdemeTipi.DisplayMember = nameof(OdemeTipiDto.OdemeTipiName);
            comboOdemeTipi.ValueMember = nameof(OdemeTipiDto.Id);

            if (_duzenlenecekKayit == null)
                return;

            txtMüsteriAdi.Text = _duzenlenecekKayit.MusteriAdi;
            txtYapilanIslem.Text = _duzenlenecekKayit.YapilanIslem;
            txtPlaka.Text = _duzenlenecekKayit.Plaka;
            txtTutar.Text = _duzenlenecekKayit.Tutar.ToString("0.00");
            txtMusteriTelefon.Text = _duzenlenecekKayit.MusteriTelefon.ToString();

            // Listede görünen isimlere göre ComboBox seçimi
            comboAracTuru.SelectedIndex =
                comboAracTuru.Items.Cast<AracTipiDto>()
                    .ToList()
                    .FindIndex(x => x.AracTipiName == _duzenlenecekKayit.AracTuru);

            comboOdemeTipi.SelectedIndex =
                comboOdemeTipi.Items.Cast<OdemeTipiDto>()
                    .ToList()
                    .FindIndex(x => x.OdemeTipiName == _duzenlenecekKayit.OdemeYontemi);
        }
        private void btnGelirKaydi_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboAracTuru.SelectedItem is not AracTipiDto arac)
                {
                    MessageBox.Show("Lütfen araç türünü seçiniz.");
                    comboAracTuru.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtYapilanIslem.Text))
                {
                    MessageBox.Show("Yapılan işlemi giriniz.");
                    txtYapilanIslem.Focus();
                    return;
                }

                if (comboOdemeTipi.SelectedItem is not OdemeTipiDto odeme)
                {
                    MessageBox.Show("Lütfen ödeme yöntemini seçiniz.");
                    comboOdemeTipi.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMüsteriAdi.Text))
                {
                    MessageBox.Show("Müşteri adını giriniz.");
                    txtMüsteriAdi.Focus();
                    return;
                }

                if (!decimal.TryParse(txtTutar.Text, out decimal tutar))
                {
                    MessageBox.Show("Geçerli bir tutar giriniz.");
                    txtTutar.Focus();
                    return;
                }

                if (!long.TryParse(txtMusteriTelefon.Text, out long musteriTelefon))
                {
                    MessageBox.Show("Geçerli bir müşteri telefon numarası giriniz.");
                    txtMusteriTelefon.Focus();
                    return;
                }

                var dto = new GelirDto
                {
                    AracTürü = arac.Id.ToString(),
                    OdemeYöntemi = odeme.Id.ToString(),

                    YapılanIslem = txtYapilanIslem.Text.Trim(),
                    MusteriAdı = txtMüsteriAdi.Text.Trim(),
                    MusteriTelefon = musteriTelefon.ToString(),
                    Plaka = txtPlaka.Text.Trim(),
                    MusteriHakkinda = txtMüsteriHakkinda.Text.Trim(),
                    Tutar = tutar,
                    OlusturmaTarihi = DateTime.Now
                };

                // Add metodun Task<bool> döndürüyorsa:
                _gelir.Add(dto).GetAwaiter().GetResult();

                MessageBox.Show("Gelir kaydı başarıyla eklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Gelir kaydı eklenirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

    }

}
