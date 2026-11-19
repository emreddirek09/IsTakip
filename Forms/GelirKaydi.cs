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
            btnGelirKaydiUpdate.Visible = false;
        }

        public GelirKaydi(GelirListeDto kayit)
        {
            InitializeComponent();
            _duzenlenecekKayit = kayit;
        }
        GelirService _gelir = new GelirService();
        ParametreService _parametre = new ParametreService();

        MusteriBilgileri _musteriBilgileri = new MusteriBilgileri();

        private readonly GelirListeDto? _duzenlenecekKayit;
        private bool DuzenlemeModu => _duzenlenecekKayit != null;

        // Çift tıklama koruması: kayıt isteği sürerken ikinci tıklama yok sayılır.
        private bool _islemSuruyor;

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
            btnGelirKaydi.Visible = false;
            btnGelirKaydiUpdate.Visible = true;
            txtMüsteriAdi.Text = _duzenlenecekKayit.MusteriAdi;
            txtYapilanIslem.Text = _duzenlenecekKayit.YapilanIslem;
            txtPlaka.Text = _duzenlenecekKayit.Plaka;
            txtTutar.Text = _duzenlenecekKayit.Tutar.ToString("0.00");
            txtMusteriTelefon.Text = _duzenlenecekKayit.MusteriTelefon.ToString();

        

            comboAracTuru.SelectedIndex =
                comboAracTuru.Items.Cast<AracTipiDto>()
                    .ToList()
                    .FindIndex(x => x.AracTipiName == _duzenlenecekKayit.AracTuru);

            comboOdemeTipi.SelectedIndex =
                comboOdemeTipi.Items.Cast<OdemeTipiDto>()
                    .ToList()
                    .FindIndex(x => x.OdemeTipiName == _duzenlenecekKayit.OdemeYontemi);
            _musteriBilgileri = await _gelir.GetByMusteri(txtMüsteriAdi.Text.Trim(), txtMusteriTelefon.Text);
        }
        private async void btnGelirKaydi_Click(object sender, EventArgs e)
        {

            await KayitIslemi(DuzenlemeModu);

        }

        private async void btnGelirKaydiUpdate_Click(object sender, EventArgs e)
        {
            await KayitIslemi(DuzenlemeModu);
        }

        private void TextKontrol()
        {
            if (string.IsNullOrWhiteSpace(txtMüsteriAdi.Text) ||
                string.IsNullOrWhiteSpace(txtMusteriTelefon.Text) ||
                string.IsNullOrWhiteSpace(txtYapilanIslem.Text) ||
                string.IsNullOrWhiteSpace(txtPlaka.Text) ||
                string.IsNullOrWhiteSpace(txtTutar.Text) ||
                comboAracTuru.SelectedIndex == -1 ||
                comboOdemeTipi.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
            }
        }

        private void KayıtTemizle()
        {
            txtMüsteriAdi.Text = string.Empty;
            txtMusteriTelefon.Text = string.Empty;
            txtYapilanIslem.Text = string.Empty;
            txtPlaka.Text = string.Empty;
            txtTutar.Text = string.Empty;
            comboAracTuru.SelectedIndex = -1;
            comboOdemeTipi.SelectedIndex = -1;
            txtMusteriAdres.Text = string.Empty;
        }

        private async Task KayitIslemi(bool islem)
        {
            if (_islemSuruyor)
            {
                return;
            }

            _islemSuruyor = true;
            btnGelirKaydi.Enabled = false;
            btnGelirKaydiUpdate.Enabled = false;

            bool basarili = false;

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
                
                }

                if (!decimal.TryParse(txtTutar.Text, out decimal tutar))
                {
                    MessageBox.Show("Geçerli bir tutar giriniz.");
                    txtTutar.Focus();
                  
                }

                if (!long.TryParse(txtMusteriTelefon.Text, out long musteriTelefon))
                {
                    MessageBox.Show("Geçerli bir müşteri telefon numarası giriniz.");
                    txtMusteriTelefon.Focus();
                   
                }


                var dto = new GelirDto
                {

                    AracTürüId = arac.Id,
                    OdemeYöntemiId =odeme.Id,
                    Id = _duzenlenecekKayit?.Id ?? 0,
                    YapılanIslem = txtYapilanIslem.Text.Trim(),
                    MusteriAdı = txtMüsteriAdi.Text,
                    MusteriTelefon = txtMusteriTelefon.Text,
                    Plaka = txtPlaka.Text.Trim(),
                    MusteriHakkinda = txtMüsteriHakkinda.Text.Trim(),
                    Tutar = tutar,
                    MusteriId = _musteriBilgileri?.MusteriBilgileriId ?? 0,
                    OlusturmaTarihi = DateTime.Now,
                    MusteriAdres = txtMusteriAdres.Text.Trim()
                };


                TextSecurityService.Protect(txtYapilanIslem.TextBox);
                TextSecurityService.Protect(txtMusteriAdres.RichTextBox);  
                TextSecurityService.Protect(txtMüsteriHakkinda.RichTextBox);  
                TextSecurityService.Protect(txtPlaka.TextBox);  
                TextSecurityService.Protect(txtMusteriTelefon.TextBox);  
                TextSecurityService.Protect(txtMüsteriAdi.TextBox);  

                if (!islem)
                {
                    basarili = await _gelir.Add(dto);
                }
                else
                {
                    basarili = await _gelir.Update(dto);
                }

                if (basarili)
                {
                    MessageBox.Show(
                        islem ? "Gelir kaydı başarıyla güncellendi." : "Gelir kaydı başarıyla eklendi.",
                        "Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                }
                else
                {
                    MessageBox.Show(
                        islem ? "Gelir kaydı güncellenemedi." : "Gelir kaydı eklenemedi.",
                        "Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Gelir kaydı eklenirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Form yalnızca kayıt başarılıysa temizlenir. Doğrulama hatasında
                // (return ile çıkılan yollarda) kullanıcının girdiği veriler korunur.
                if (basarili)
                {
                    KayıtTemizle();
                }

                _islemSuruyor = false;

                if (!IsDisposed)
                {
                    btnGelirKaydi.Enabled = true;
                    btnGelirKaydiUpdate.Enabled = true;
                }
            }
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            KayıtTemizle();
            this.Close();
        }
    }
}