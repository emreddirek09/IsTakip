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
            comboGelirTuru.DataSource = await _parametre.GetAllGelirTurleri();
            comboGelirTuru.DisplayMember = nameof(GelirTuruDto.GelirTuruName);
            comboGelirTuru.ValueMember = nameof(GelirTuruDto.Id);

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



            comboGelirTuru.SelectedIndex =
                comboGelirTuru.Items.Cast<GelirTuruDto>()
                    .ToList()
                    .FindIndex(x => x.GelirTuruName == _duzenlenecekKayit.GelirTuru);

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
         

        private void KayıtTemizle()
        {
            txtMüsteriAdi.Text = string.Empty;
            txtMusteriTelefon.Text = string.Empty;
            txtYapilanIslem.Text = string.Empty;
            txtPlaka.Text = string.Empty;
            txtTutar.Text = string.Empty;
            comboGelirTuru.SelectedIndex = -1;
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
                if (comboGelirTuru.SelectedItem is not GelirTuruDto gelirTuru)
                {
                    SupportService.MesajGoster((false, "Lütfen gelir türünü seçiniz."));
                    comboGelirTuru.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtYapilanIslem.Text))
                {
                    SupportService.MesajGoster((false, "Yapılan işlemi giriniz."));
                    txtYapilanIslem.Focus();
                    return;

                }

                if (comboOdemeTipi.SelectedItem is not OdemeTipiDto odeme)
                {
                    SupportService.MesajGoster((false, "Lütfen ödeme yöntemini seçiniz."));
                    comboOdemeTipi.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMüsteriAdi.Text))
                {
                    SupportService.MesajGoster((false, "Müşteri adını giriniz."));
                    txtMüsteriAdi.Focus();
                    return;
                }

                if (!decimal.TryParse(txtTutar.Text, out decimal tutar))
                {
                    SupportService.MesajGoster((false, "Geçerli bir tutar giriniz."));
                    txtTutar.Focus();
                    return;
                }

                if (!long.TryParse(txtMusteriTelefon.Text, out long musteriTelefon))
                {
                    SupportService.MesajGoster((false, "Geçerli bir müşteri telefon numarası giriniz."));
                    txtMusteriTelefon.Focus();
                    return;
                }


                var dto = new GelirDto
                {

                    GelirTuruId = gelirTuru.Id,
                    OdemeYöntemiId = odeme.Id,
                    Id = _duzenlenecekKayit?.Id ?? 0,
                    YapılanIslem = txtYapilanIslem.Text.Trim(),
                    MusteriAdı = txtMüsteriAdi.Text,
                    MusteriTelefon = txtMusteriTelefon.Text,
                    Plaka = txtPlaka.Text.Trim(),
                    MusteriHakkinda = txtMüsteriHakkinda.Text.Trim(),
                    Tutar = tutar,
                    MusteriId = _musteriBilgileri?.MusteriBilgileriId ?? 0,
                    OlusturmaTarihi = DateTime.Now,
                    MusteriAdres = txtMusteriAdres.Text.Trim(),
                    UserId = Oturum.KullaniciId
                }; 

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
                    SupportService.MesajGoster((true, islem ? "Gelir kaydı başarıyla güncellendi." : "Gelir kaydı başarıyla eklendi."));
                    if (islem)
                    {
                        this.Close();
                    }
                }
                else
                {
                    SupportService.MesajGoster((false, islem ? "Gelir kaydı güncellenemedi." : "Gelir kaydı eklenemedi."));
                     
                }
            }
            catch (Exception ex)
            {
                SupportService.MesajGoster((false, $"Gelir kaydı eklenirken hata oluştu:\n{ex.Message}"));                 
            }
            finally
            { 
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