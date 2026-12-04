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

        // Servisler işlem başına kendi DbContext'ini açar; dispose gerekmez.
        private readonly ParametreService _parametre = new ParametreService();
        private readonly GiderService _giderService = new GiderService();
        private readonly GiderDto? _duzenlenecekKayit;
        private bool _islemSuruyor;

        /// <summary>
        /// Formda kaydedilmemiş kullanıcı girdisi var mı?
        /// Dil değişiminde form yeniden oluşturulmadan önce çağrılır.
        /// </summary>
        public bool KaydedilmemisVeriVarMi()
        {
            if (_duzenlenecekKayit is not null)
            {
                return false;
            }

            return !string.IsNullOrWhiteSpace(txtGiderAciklama.Text)
                || !string.IsNullOrWhiteSpace(txtTutar.Text);
        }

        private async void GiderKaydi_Load(object sender, EventArgs e)
        {
            // Bu form modal açıldığı için BaseForm/OpenChildForm çevirisinden geçmez.
            DilService.FormuCevir(this);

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
            await KayitIslemi(true);
        }

        private async void txtGiderGuncelle_Click(object sender, EventArgs e)
        { 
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
                    SupportService.MesajGoster((false, DilService.Cevir("Lütfen gider türünü seçiniz.")));
                    comboGiderTuru.Focus();
                    return;
                }

                if (comboOdemeTipi.SelectedItem is not OdemeTipiDto odeme)
                {
                    SupportService.MesajGoster((false, DilService.Cevir("Lütfen ödeme yöntemini seçiniz.")));
                    comboOdemeTipi.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtGiderAciklama.Text))
                {
                    SupportService.MesajGoster((false, DilService.Cevir("Gider açıklamasını giriniz.")));
                    txtGiderAciklama.Focus();
                    return;
                }

                if (!decimal.TryParse(txtTutar.Text, out decimal tutar))
                {
                    SupportService.MesajGoster((false, DilService.Cevir("Geçerli bir tutar giriniz.")));
                    txtTutar.Focus();
                    return;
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

                    SupportService.MesajGoster((sonuc, sonuc
                        ? DilService.Cevir("Gider kaydı başarıyla eklendi.")
                        : DilService.Cevir("Gider kaydı eklenemedi.")));

                    this.Close();
                }
                else
                {
                    sonuc = await _giderService.GiderGuncelle(dto);

                    SupportService.MesajGoster((sonuc, sonuc
                        ? DilService.Cevir("Gider kaydı başarıyla güncellendi.")
                        : DilService.Cevir("Gider kaydı güncellenemedi.")));
                }
            }
            catch (Exception ex)
            {
                SupportService.MesajGoster((false,
                    DilService.Cevir("Gider kaydı sırasında hata oluştu:") + "\n" + ex.Message));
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



