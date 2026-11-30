using IsTakip.DTO;
using IsTakip.Entities;
using IsTakip.Repositories;
using IsTakip.Services;
using Microsoft.EntityFrameworkCore;
using IsTakip.Enum;

namespace IsTakip;

public partial class FormGelİr : Form
{
    public FormGelİr()
    {
        InitializeComponent();
    }
    private GelirService GelirRepository = new GelirService();
    private readonly GelirService _gelirService = new GelirService();
    private readonly DbSet<Gelir> _gelirler;
    private int AktifSayfa = 1;
    private int _SayfaBasinaGosterim = 15;
    private int toplamSayfa = 1;

    // Çift tıklama koruması: bir DB işlemi veya modal pencere açıkken
    // ikinci tıklama yok sayılır. Aksi hâlde iki kayıt penceresi açılabilir,
    // iki silme isteği art arda gidebilir veya sayfa iki kez değişebilir.
    private bool _islemSuruyor;
    private async void FormGelir_Load(object sender, EventArgs e)
    {
        this.ControlBox = false;
        GridViewAyarla();
        await GetGelirOzetleri();
    }
    private void SayfaDurumunuGuncelle(int toplamKayit)
    {
        btnOncekiSayfa.Enabled = AktifSayfa > 1;
        btnSonrakiSayfa.Enabled = AktifSayfa < toplamSayfa;
        lblToplamKayit.Text = $"Sayfa {AktifSayfa} / {toplamSayfa}   (Toplam {toplamKayit} kayıt)";
    }
    private async Task GetGelirOzetleri()
    {
        if (Oturum.RolAdi == RoleEnum.Admin.ToString() || Oturum.RolAdi == RoleEnum.Staff.ToString())
        {
            
            lblTumGelir.Text =
                $"{await _gelirService.TumGelir():0} ₺";

            lblNakitGelir.Text =
                $"{await _gelirService.NakitGelir():0} ₺";

            lblKartGelir.Text =
                $"{await _gelirService.KartGelir():0} ₺";
        }
        var sonuc = await _gelirService.GetSayfaliGelirler(new GelirFiltreDto { sayfaNumarasi = AktifSayfa, sayfaBasinaKayit = _SayfaBasinaGosterim });
        kryptonDataGridView1.DataSource = sonuc.Kayitlar;
        toplamSayfa = (int)Math.Ceiling((double)sonuc.ToplamKayitSayisi / _SayfaBasinaGosterim);
        if (toplamSayfa == 0) toplamSayfa = 1;
        SayfaDurumunuGuncelle(sonuc.ToplamKayitSayisi);
    }

    private async void gelirKaydet_Click(object sender, EventArgs e)
    {
        if (_islemSuruyor)
        {
            return;
        }

        _islemSuruyor = true;

        try
        {
            using var popup = new GelirKaydi();
            popup.ShowDialog();
            await GetGelirOzetleri();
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

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colCount",
            HeaderText = "ID",
            DataPropertyName = "ToplamKayitSayisi",
            Visible = false
        });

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
            Name = "colGelirTuru",
            HeaderText = "Gelir Türü",
            DataPropertyName = "GelirTuru"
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

        kryptonDataGridView1.Columns.Add(new DataGridViewButtonColumn
        {
            Name = "colDuzenle",
            HeaderText = "İşlem",
            Text = "Düzenle",
            UseColumnTextForButtonValue = true,
            FillWeight = 40,
            MinimumWidth = 85
        });

    }


    private async void kryptonDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || _islemSuruyor)
            return;

        int gelirId = Convert.ToInt32(
            kryptonDataGridView1.Rows[e.RowIndex].Cells["colId"].Value);

        string sutunAdi = kryptonDataGridView1.Columns[e.ColumnIndex].Name;

        if (sutunAdi == "colSil")
        {
            var cevap = MessageBox.Show(
                "Bu gelir kaydını silmek istediğinize emin misiniz?",
                "Kayıt Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (cevap != DialogResult.Yes)
                return;

            _islemSuruyor = true;

            try
            {
                await GelirRepository.Delete(gelirId);

                await GetGelirOzetleri();

                MessageBox.Show("Kayıt silindi.");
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
        else if (sutunAdi == "colDuzenle")
        {
            _islemSuruyor = true;

            try
            {
                var sonuc = await _gelirService.GetSayfaliGelirler(new GelirFiltreDto { sayfaNumarasi = AktifSayfa, sayfaBasinaKayit = _SayfaBasinaGosterim });

                List<GelirListeDto> aa = sonuc.Kayitlar;

                var kayit = aa.FirstOrDefault(x => x.Id == gelirId);

                if (kayit == null)
                {
                    MessageBox.Show("Kayıt bulunamadı.");
                    return;
                }

                using var form = new GelirKaydi(kayit);
                form.ShowDialog();

                await GetGelirOzetleri();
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
                await GetGelirOzetleri();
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
                await GetGelirOzetleri();
            }
            finally
            {
                _islemSuruyor = false;
            }
        }
    }
}
