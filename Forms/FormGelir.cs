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
        string sayfa = Services.DilService.Cevir("Sayfa");
        string toplam = Services.DilService.Cevir("Toplam");
        string kayit = Services.DilService.Cevir("kayıt");

        lblToplamKayit.Text = $"{sayfa} {AktifSayfa} / {toplamSayfa}   ({toplam} {toplamKayit} {kayit})";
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
            SupportService.HataGoster(DilService.Cevir("Kayıt işlemi sırasında bir hata oluştu."), ex);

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
            HeaderText = DilService.Cevir("ID"),
            DataPropertyName = "ToplamKayitSayisi",
            Visible = false
        });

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
            DataPropertyName = "Tarih",
            DefaultCellStyle = { Format = "dd.MM.yyyy HH:mm" }
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colMusteri",
            HeaderText = DilService.Cevir("Müşteri Adı"),
            DataPropertyName = "MusteriAdi"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colMusteriTelefon",
            HeaderText = DilService.Cevir("Müşteri Telefon"),
            DataPropertyName = "MusteriTelefon"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colGelirTuru",
            HeaderText = DilService.Cevir("Gelir Türü"),
            DataPropertyName = "GelirTuru"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colIslem",
            HeaderText = DilService.Cevir("Yapılan İşlem"),
            DataPropertyName = "YapilanIslem"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colOdeme",
            HeaderText = DilService.Cevir("Ödeme Yöntemi"),
            DataPropertyName = "OdemeYontemi"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colPlaka",
            HeaderText = DilService.Cevir("Plaka"),
            DataPropertyName = "Plaka"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTutar",
            HeaderText = DilService.Cevir("Tutar"),
            DataPropertyName = "Tutar",
            DefaultCellStyle = { Format = "N2" },
            FillWeight = 50
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewButtonColumn
        {
            Name = "colDuzenle",
            HeaderText = IsTakip.Services.DilService.Cevir("İşlem"),
            Text = IsTakip.Services.DilService.Cevir("Düzenle"),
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
            if (!SupportService.SilmeOnayiVer(DilService.Cevir("Bu gelir kaydını silmek istediğinize emin misiniz?")))
            {
                return;
            }

            _islemSuruyor = true;

            try
            {
                await GelirRepository.Delete(gelirId);

                await GetGelirOzetleri();

                SupportService.BilgiGoster(
                    IsTakip.Services.DilService.Cevir("Kayıt silindi.")
                );

            }
            catch (Exception ex)
            {
                SupportService.HataGoster(DilService.Cevir("Kayıt işlemi sırasında bir hata oluştu."), ex);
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
                    SupportService.HataGoster(DilService.Cevir("Kayıt bulunamadı."));
                    return;
                }

                using var form = new GelirKaydi(kayit);
                form.ShowDialog();

                await GetGelirOzetleri();
            }
            catch (Exception ex)
            {
                SupportService.HataGoster(DilService.Cevir("Kayıt işlemi sırasında bir hata oluştu."), ex);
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
