using IsTakip.DTO;
using IsTakip.Entities;
using IsTakip.Repositories;
using IsTakip.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace IsTakip.Forms
{
    public partial class GiderKaydi : Form
    {
        public GiderKaydi()
        {
            InitializeComponent();
            btnGiderGuncelle.Visible = false;
        }

        public GiderKaydi(GiderDto kayit)
        {
            InitializeComponent();
            _duzenlenecekKayit = kayit;
        }
        ParametreService _parametre = new ParametreService();
        GiderService _giderService = new GiderService();
        private readonly GiderDto? _duzenlenecekKayit;
        private bool _islemSuruyor;
        private async void GiderKaydi_Load(object sender, EventArgs e)
        {
            TextSecurityService.Protect(txtGiderAciklama.RichTextBox);
            TextSecurityService.Protect(txtTutar.TextBox);


            comboOdemeTipi.DataSource = await _parametre.GetAllOdemeTipleri();
            comboOdemeTipi.DisplayMember = nameof(OdemeTipiDto.OdemeTipiName);
            comboOdemeTipi.ValueMember = nameof(OdemeTipiDto.Id);

            comboGiderTuru.DataSource = await _giderService.GetAllGiderKategorileri();
            comboGiderTuru.DisplayMember = nameof(GiderKategoriDto.GiderKategoriName);
            comboGiderTuru.ValueMember = nameof(GiderKategoriDto.Id);

            if (_duzenlenecekKayit == null)
                return;
            btnGiderKaydet.Visible = false;
            btnGiderGuncelle.Visible = true;
            txtGiderAciklama.Text = _duzenlenecekKayit.Aciklama;
            txtTutar.Text = _duzenlenecekKayit.Tutar.ToString("0.00");

            comboGiderTuru.SelectedIndex =
                comboGiderTuru.Items.Cast<GiderKategoriDto>()
                    .ToList()
                    .FindIndex(x => x.GiderKategoriName == _duzenlenecekKayit.GiderKategoriName);

            comboOdemeTipi.SelectedIndex =
                comboOdemeTipi.Items.Cast<OdemeTipiDto>()
                    .ToList()
                    .FindIndex(x => x.OdemeTipiName == _duzenlenecekKayit.OdemeYöntemiName);
        }
        private async void txtGiderKaydet_Click(object sender, EventArgs e)
        {
            if (!TextSecurityService.IsValid(txtGiderAciklama.RichTextBox.Text) || !TextSecurityService.IsValid(txtTutar.Text))
            {
                MessageBox.Show("Lütfen geçerli bir gider açıklaması ve tutar giriniz.");
                txtGiderAciklama.RichTextBox.Clear();
                return;
            }
            await KayitIslemi(true);
        }

        private async void txtGiderGuncelle_Click(object sender, EventArgs e)
        {
            if (!TextSecurityService.IsValid(txtGiderAciklama.RichTextBox.Text) || !TextSecurityService.IsValid(txtTutar.Text))
            {
                MessageBox.Show("Lütfen geçerli bir gider açıklaması ve tutar giriniz.");
                txtGiderAciklama.RichTextBox.Clear();
                return;
            }
            await KayitIslemi(false);
        }
        private async Task KayitIslemi(bool islem)
        {
            if (_islemSuruyor)
            {
                return;
            }

            _islemSuruyor = true;
            btnGiderKaydet.Enabled = false;
            btnGiderGuncelle.Enabled = false;

            bool sonuc = false;

            try
            {

                if (comboGiderTuru.SelectedItem is not GiderKategoriDto giderKategori)
                {
                    MessageBox.Show("Lütfen gider türünü seçiniz.");
                    comboGiderTuru.Focus();
                    return;
                }

                if (comboOdemeTipi.SelectedItem is not OdemeTipiDto odeme)
                {
                    MessageBox.Show("Lütfen ödeme yöntemini seçiniz.");
                    comboOdemeTipi.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtGiderAciklama.Text))
                {
                    MessageBox.Show("Gider açıklamasını giriniz.");
                    txtGiderAciklama.Focus();

                }

                if (!decimal.TryParse(txtTutar.Text, out decimal tutar))
                {
                    MessageBox.Show("Geçerli bir tutar giriniz.");
                    txtTutar.Focus();

                }


                var dto = new GiderDto
                {
                    GiderKategoriId = giderKategori.Id,
                    OdemeYöntemiId = Convert.ToInt32(odeme.Id),
                    Id = _duzenlenecekKayit?.Id ?? 0,
                    Aciklama = txtGiderAciklama.Text.Trim(),
                    Tutar = tutar,
                    OlusturmaTarihi = DateTime.Now,
                    UserId = Oturum.KullaniciId
                };


                if (islem)
                {
                    sonuc = await _giderService.GiderEkle(dto);
                }
                else
                {
                    sonuc = await _giderService.GiderGuncelle(dto);
                }

                // İşlem sonucu kullanıcıya bildirilir; aksi hâlde kaydet butonuna
                // basıldığında hiçbir geri bildirim olmuyordu.
                MessageBox.Show(
                    sonuc
                        ? (islem ? "Gider kaydı başarıyla eklendi." : "Gider kaydı başarıyla güncellendi.")
                        : (islem ? "Gider kaydı eklenemedi." : "Gider kaydı güncellenemedi."),
                    sonuc ? "Başarılı" : "Hata",
                    MessageBoxButtons.OK,
                    sonuc ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gider kaydı sırasında hata oluştu:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _islemSuruyor = false;

                if (!IsDisposed)
                {
                    btnGiderKaydet.Enabled = true;
                    btnGiderGuncelle.Enabled = true;
                }
            }
        }

    }
}



