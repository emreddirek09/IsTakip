using IsTakip.DTO;
using IsTakip.Entities;
using IsTakip.Enum;
using IsTakip.Forms;
using IsTakip.Repositories;
using IsTakip.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IsTakip
{
    public partial class FormGilder : Form
    {
        public FormGilder()
        {
            InitializeComponent();
        }

        private async void FormGider_Load(object sender, EventArgs e)
        {
            this.ControlBox = false;
            GridViewAyarla();
            await GetGiderOzetleri();
        }

        private GiderService GiderRepository = new GiderService();
        private int AktifSayfa = 1;
        private int _SayfaBasinaGosterim = 15;
        private int toplamSayfa = 1;

        // Çift tıklama koruması: bir DB işlemi veya modal pencere açıkken
        // ikinci tıklama yok sayılır.
        private bool _islemSuruyor;
        private void SayfaDurumunuGuncelle(int toplamKayit)
        {
            btnOncekiSayfa.Enabled = AktifSayfa > 1;
            btnSonrakiSayfa.Enabled = AktifSayfa < toplamSayfa;
            string sayfa = Services.DilService.Cevir("Sayfa");
            string toplam = Services.DilService.Cevir("Toplam");
            string kayit = Services.DilService.Cevir("kayıt");

            lblToplamKayit.Text = $"{sayfa} {AktifSayfa} / {toplamSayfa}   ({toplam} {toplamKayit} {kayit})";
        }
        private async Task GetGiderOzetleri()
        {
            if (Oturum.RolAdi == RoleEnum.Admin.ToString() || Oturum.RolAdi == RoleEnum.Staff.ToString())
            {

                lblToplamGider.Text =
                    $"{await GiderRepository.GetTotalGider():0} ₺";

                lblNakitGider.Text =
                    $"{await GiderRepository.GetNakitGider():0} ₺";

                lblKartGider.Text =
                   $"{await GiderRepository.GetKartGider():0} ₺";

                lblGunlukGider.Text =
                    $"{await GiderRepository.GetTotalGiderByDateRange():0} ₺";

            }

            var sonuc = await GiderRepository.GetAllWithDetails2(new GiderDto { sayfaNumarasi = AktifSayfa, sayfaBasinaKayit = _SayfaBasinaGosterim });
            kryptonDataGridView1.DataSource = sonuc.Kayitlar;
            toplamSayfa = (int)Math.Ceiling((double)sonuc.ToplamKayitSayisi / _SayfaBasinaGosterim);
            if (toplamSayfa == 0) toplamSayfa = 1;
            SayfaDurumunuGuncelle(sonuc.ToplamKayitSayisi);
        }

        private async void gelirKaydet_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor)
                return;

            _islemSuruyor = true;

            try
            {
                // using: pencere kapandığında Dispose edilir (ikinci kez çağırmaya gerek yok).
                using (GiderKaydi popup = new GiderKaydi())
                {
                    popup.StartPosition = FormStartPosition.CenterParent;
                    popup.MaximizeBox = false;
                    popup.MinimizeBox = false;
                    popup.ShowDialog(this);

                    await GetGiderOzetleri();
                }
            }
            catch (Exception ex)
            {
                SupportService.HataGoster(DilService.Cevir("Gider kaydı işlemi sırasında bir hata oluştu."), ex);
            }
            finally
            {
                _islemSuruyor = false;
            }
        }

        private void GridViewAyarla()
        {
            kryptonDataGridView1.AutoGenerateColumns = false;
            kryptonDataGridView1.Columns.Clear();
            kryptonDataGridView1.AllowUserToAddRows = false;
            kryptonDataGridView1.AllowUserToDeleteRows = false;
            kryptonDataGridView1.ReadOnly = true;
            kryptonDataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            kryptonDataGridView1.MultiSelect = false;
            kryptonDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



            kryptonDataGridView1.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colSil",
                HeaderText = IsTakip.Services.DilService.Cevir("Kaldır"),
                Text = IsTakip.Services.DilService.Cevir("Kaldır"),
                UseColumnTextForButtonValue = true,
                FillWeight = 20,
                MinimumWidth = 55
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = DilService.Cevir("ID"),
                DataPropertyName = "Id",
                Visible = false
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTarih",
                HeaderText = DilService.Cevir("Tarih"),
                DataPropertyName = "OlusturmaTarihi",
                DefaultCellStyle = { Format = "dd.MM.yyyy HH:mm" },
                FillWeight = 100
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colGiderTuru",
                HeaderText = DilService.Cevir("Gider Türü"),
                DataPropertyName = "GiderKategoriName",
                FillWeight = 100
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colAciklama",
                HeaderText = DilService.Cevir("Gider Açıklama"),
                DataPropertyName = "Aciklama",
                FillWeight = 100
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colOdemeYontemi",
                HeaderText = DilService.Cevir("Ödeme Yöntemi"),
                DataPropertyName = nameof(GiderDto.OdemeYöntemiName),
                FillWeight = 100
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTutar",
                HeaderText = DilService.Cevir("Tutar"),
                DataPropertyName = "Tutar",
                DefaultCellStyle = { Format = "N2" },
                FillWeight = 100
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colDuzenle",
                HeaderText = IsTakip.Services.DilService.Cevir("İşlem"),
                Text = IsTakip.Services.DilService.Cevir("Düzenle"),
                UseColumnTextForButtonValue = true,
                FillWeight = 100,
                MinimumWidth = 85
            });

        }


        private async void kryptonDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || _islemSuruyor)
                return;

            int giderId = Convert.ToInt32(
                kryptonDataGridView1.Rows[e.RowIndex].Cells["colId"].Value);

            string sutunAdi = kryptonDataGridView1.Columns[e.ColumnIndex].Name;

            if (sutunAdi == "colSil")
            {
                if (!SupportService.SilmeOnayiVer(DilService.Cevir("Bu gider kaydını silmek istediğinize emin misiniz?")))
                {
                    return;
                }

                _islemSuruyor = true;

                try
                {
                    bool silindi = await GiderRepository.Delete(giderId);

                    if (silindi)
                    {
                        await GetGiderOzetleri();
                        SupportService.MesajGoster((true, DilService.Cevir("Gider kaydı başarıyla silindi.")));

                    }
                }
                catch (Exception ex)
                {
                    SupportService.HataGoster(DilService.Cevir("Gider kaydı silinirken bir hata oluştu."), ex);
                }
                finally
                {
                    _islemSuruyor = false;
                }
            }
            else if (sutunAdi == "colDuzenle")
            {
                _islemSuruyor = true;

                try
                {
                    var response = await GiderRepository.GetAllWithDetails2(new GiderDto { sayfaNumarasi = AktifSayfa, sayfaBasinaKayit = _SayfaBasinaGosterim });

                    List<GiderDto> aa = response.Kayitlar;

                    var kayit = aa.FirstOrDefault(x => x.Id == giderId);

                    if (kayit == null)
                    {
                        SupportService.MesajGoster((false, "Kayıt bulunamadı.")); 
                        return;
                    }

                    using var form = new GiderKaydi(kayit);

                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        await GetGiderOzetleri();
                    }
                }
                catch (Exception ex)
                {
                    SupportService.HataGoster(DilService.Cevir("Gider kaydı düzenlenirken bir hata oluştu."), ex);
                }
                finally
                {
                    _islemSuruyor = false;
                }
            }
        }

        private async void btnOncekiSayfa_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor)
                return;

            if (AktifSayfa > 1)
            {
                _islemSuruyor = true;

                try
                {
                    AktifSayfa--;
                    await GetGiderOzetleri();
                }
                finally
                {
                    _islemSuruyor = false;
                }
            }

        }

        private async void btnSonrakiSayfa_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor)
                return;

            if (AktifSayfa < toplamSayfa)
            {
                _islemSuruyor = true;

                try
                {
                    AktifSayfa++;
                    await GetGiderOzetleri();
                }
                finally
                {
                    _islemSuruyor = false;
                }
            }
        }
    }
}
