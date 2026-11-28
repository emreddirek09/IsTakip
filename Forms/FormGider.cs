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
            lblToplamKayit.Text = $"Sayfa {AktifSayfa} / {toplamSayfa}   (Toplam {toplamKayit} kayıt)";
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
                using (GiderKaydi popup = new GiderKaydi())

                {
                    popup.StartPosition = FormStartPosition.CenterParent;
                    popup.MaximizeBox = false;
                    popup.MinimizeBox = false;
                    popup.ShowDialog(this);
                    popup.Dispose();

                    await GetGiderOzetleri();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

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
                HeaderText = "Sil",
                Text = "Sil",
                UseColumnTextForButtonValue = true,
                FillWeight = 20,
                MinimumWidth = 55
            });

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
                DataPropertyName = "OlusturmaTarihi",
                DefaultCellStyle = { Format = "dd.MM.yyyy HH:mm" },
                FillWeight = 100
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colGiderTuru",
                HeaderText = "Gider Türü",
                DataPropertyName = "GiderKategoriName",
                FillWeight = 100
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colAciklama",
                HeaderText = "Gider Açıklama",
                DataPropertyName = "Aciklama",
                FillWeight = 100
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colOdemeYontemi",
                HeaderText = "Ödeme Yöntemi",
                DataPropertyName = "OdemeYöntemiName",
                FillWeight = 100
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTutar",
                HeaderText = "Tutar",
                DataPropertyName = "Tutar",
                DefaultCellStyle = { Format = "N2" },
                FillWeight = 100
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colDuzenle",
                HeaderText = "İşlem",
                Text = "Düzenle",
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
                var cevap = MessageBox.Show(
                    "Bu gider kaydını silmek istediğinize emin misiniz?",
                    "Kayıt Silme",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (cevap != DialogResult.Yes)
                    return;

                _islemSuruyor = true;

                try
                {
                    bool silindi = await GiderRepository.Delete(giderId);

                    if (silindi)
                    {
                        await GetGiderOzetleri();
                        SupportService.MesajGoster((true, "Gider kaydı başarıyla silindi."));

                    }
                }
                catch (Exception ex)
                {
                    SupportService.MesajGoster((false, "Gider kaydı silinirken bir hata oluştu: " + ex.Message)); 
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
                    SupportService.HataGoster("Gider kaydı düzenlenirken bir hata oluştu: " + ex.Message); 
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
