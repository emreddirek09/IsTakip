using IsTakip.DTO;
using IsTakip.Services;
using Krypton.Toolkit;

namespace IsTakip.Forms;

/// <summary>
/// Ayarlar ekranı: kullanıcı, gelir kategorisi ve gider kategorisi yönetimi.
/// Her bölümde listeleme, ekleme, silme ve aktif/pasif (enable) işlemleri vardır.
/// </summary>
public partial class FormAyarlar : Form
{
    private const int MinSifreUzunlugu = 4;

    private const string ColId = "colId";
    private const string ColDurumDegistir = "colDurumDegistir";
    private const string ColSil = "colSil";

    private readonly ParametreService _parametreService = new();
    private readonly UserService _userService = new();

    // Çift tıklama koruması: bir DB işlemi sürerken ikinci tıklama yok sayılır.
    // Aksi hâlde iki ekleme isteği aynı anda geçer, iki silme isteği art arda
    // çalışır ve "Durum Değiştir" iki kez tetiklenip değişikliği geri alır.
    private bool _islemSuruyor;

    public FormAyarlar()
    {
        InitializeComponent();
    }

    private async void FormAyarlar_Load(object sender, EventArgs e)
    {
        comboKullaniciRole.DropDownStyle = ComboBoxStyle.DropDownList;

        GridListeleriniAyarla();
        await RolleriYukleAsync();
        await TumListeleriYenileAsync();
    }

    // =========================================================
    // GRID KURULUMU
    // =========================================================

    private void GridListeleriniAyarla()
    {
        KullaniciGridiAyarla();
        GridiAyarla(DataGridViewGelirTuruList, "Gelir Türleri",
            nameof(GelirTuruDto.GelirTuruName));
        GridiAyarla(DataGridViewGiderKategriList, "Gider Kategorisi",
            nameof(GiderKategoriDto.GiderKategoriName));
    }

    private static void OrtakGridAyarlari(KryptonDataGridView grid)
    {
        grid.AutoGenerateColumns = false;
        grid.Columns.Clear();
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = Color.White;
        grid.EnableHeadersVisualStyles = false;
    }

    private void KullaniciGridiAyarla()
    {
        KryptonDataGridView grid = DataGridViewKullaniciList;
        OrtakGridAyarlari(grid);

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = ColId,
            DataPropertyName = nameof(UserListeDto.Id),
            Visible = false
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colKullaniciAdi",
            HeaderText = "Kullanıcı Adı",
            DataPropertyName = nameof(UserListeDto.UserName),
            FillWeight = 90
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colRol",
            HeaderText = "Rol",
            DataPropertyName = nameof(UserListeDto.RoleName),
            FillWeight = 70
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colDurum",
            HeaderText = "Durum",
            DataPropertyName = nameof(UserListeDto.DurumMetni),
            FillWeight = 45
        });

        grid.Columns.Add(new DataGridViewButtonColumn
        {
            Name = ColDurumDegistir,
            HeaderText = "Durum Değiştir",
            Text = "Değiştir",
            UseColumnTextForButtonValue = true,
            FillWeight = 60
        });

        grid.Columns.Add(new DataGridViewButtonColumn
        {
            Name = ColSil,
            HeaderText = "Sil",
            Text = "Sil",
            UseColumnTextForButtonValue = true,
            FillWeight = 40
        });

        grid.CellContentClick -= DataGridViewKullaniciList_CellContentClick;
        grid.CellContentClick += DataGridViewKullaniciList_CellContentClick;
    }

    private void GridiAyarla(KryptonDataGridView grid, string baslik, string adOzelligi)
    {
        OrtakGridAyarlari(grid);

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = ColId,
            DataPropertyName = nameof(GelirKategoriDto.Id),
            Visible = false
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colAd",
            HeaderText = baslik,
            DataPropertyName = adOzelligi,
            FillWeight = 170
        });

        if (baslik== "Gider Kategorisi")
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDurum",
                HeaderText = "Durum",
                DataPropertyName = nameof(GelirKategoriDto.DurumMetni),
                FillWeight = 50
            });

            grid.Columns.Add(new DataGridViewButtonColumn
            {
                Name = ColDurumDegistir,
                HeaderText = "Durum Değiştir",
                Text = "Değiştir",
                UseColumnTextForButtonValue = true,
                FillWeight = 60
            });
        }
       

        grid.Columns.Add(new DataGridViewButtonColumn
        {
            Name = ColSil,
            HeaderText = "Sil",
            Text = "Sil",
            UseColumnTextForButtonValue = true,
            FillWeight = 40
        });

        // Gelir ve gider gridleri aynı olay imzasını kullanır; ayrı ayrı bağlanır.
        grid.CellContentClick -= DataGridViewGelirKategriList_CellContentClick;
        grid.CellContentClick -= DataGridViewGiderKategriList_CellContentClick;

        if (ReferenceEquals(grid, DataGridViewGelirTuruList))
            grid.CellContentClick += DataGridViewGelirKategriList_CellContentClick;
        else
            grid.CellContentClick += DataGridViewGiderKategriList_CellContentClick;
    }

    // =========================================================
    // VERİ YÜKLEME
    // =========================================================

    private async Task RolleriYukleAsync()
    {
        try
        {
            List<RoleDto> roller = await _parametreService.GetAllRoles();

            comboKullaniciRole.DataSource = roller;
            comboKullaniciRole.DisplayMember = nameof(RoleDto.RoleName);
            comboKullaniciRole.ValueMember = nameof(RoleDto.Id);
            comboKullaniciRole.SelectedIndex = -1;

            if (roller.Count == 0)
            {
                comboKullaniciRole.SelectedIndex = -1;
                btnKullaniciEkle.Enabled = false;
                SupportService.HataGoster("Kayıtlı rol bulunamadı. Kullanıcı ekleyebilmek için önce rol tanımlanmalıdır.");
            }
            else
            {
                btnKullaniciEkle.Enabled = true;
            }
        }
        catch (Exception ex)
        {
            SupportService.HataGoster("Roller yüklenirken hata oluştu:\n" + ex.Message);
        }
    }

    private async Task TumListeleriYenileAsync()
    {
        await KullanicilariYukleAsync();
        await GelirTuruYukleAsync();
        await GiderKategorileriniYukleAsync();
    }

    private async Task KullanicilariYukleAsync()
    {
        try
        {
            DataGridViewKullaniciList.DataSource = await _userService.GetKullaniciListesiAsync();
        }
        catch (Exception ex)
        {
            SupportService.HataGoster("Kullanıcılar yüklenirken hata oluştu:\n" + ex.Message);
        }
    }

    private async Task GelirTuruYukleAsync()
    {
        try
        {
            DataGridViewGelirTuruList.DataSource = await _parametreService.GetAllGelirTurleri();
        }
        catch (Exception ex)
        {
            SupportService.HataGoster("Gelir türleri yüklenirken hata oluştu:\n" + ex.Message);
        }
    }

    private async Task GiderKategorileriniYukleAsync()
    {
        try
        {
            DataGridViewGiderKategriList.DataSource = await _parametreService.GetGiderKategorileriAsync();
        }
        catch (Exception ex)
        {
            SupportService.HataGoster("Gider kategorileri yüklenirken hata oluştu:\n" + ex.Message);
        }
    }

    // =========================================================
    // KULLANICI İŞLEMLERİ
    // =========================================================

    private async void btnKullaniciEkle_Click(object sender, EventArgs e)
    {
        if (_islemSuruyor)
        {
            return;
        }

        _islemSuruyor = true;
        btnKullaniciEkle.Enabled = false;

        try
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtKullaniciSifre.Text;

            if (comboKullaniciRole.SelectedValue is not int roleId)
            {
                SupportService.HataGoster("Lütfen bir rol seçin.");
                comboKullaniciRole.Focus();
                return;
            }

            if (txtKullaniciSifre.Text.Length < MinSifreUzunlugu || txtKullaniciSifre.Text.Length > MinSifreUzunlugu)
            {
                SupportService.HataGoster($"Şifre en az {MinSifreUzunlugu} karakter olmalıdır.");
                txtKullaniciSifre.Focus();
                return;
            }

            var sonuc = await _userService.KullaniciEkleAsync(kullaniciAdi, sifre, roleId);

            if (!sonuc.Basarili)
            {
                SupportService.HataGoster(sonuc.Mesaj);
                return;
            }

            txtKullaniciAdi.Clear();
            txtKullaniciSifre.Clear();
            comboKullaniciRole.SelectedIndex = -1;

            await KullanicilariYukleAsync();
            SupportService.BilgiGoster(sonuc.Mesaj);
        }
        catch (Exception ex)
        {
            SupportService.HataGoster("Kullanıcı eklenirken hata oluştu:\n" + ex.Message);
        }
        finally
        {
            _islemSuruyor = false;

            if (!IsDisposed)
            {
                btnKullaniciEkle.Enabled = true;
            }
        }
    }

    private async void DataGridViewKullaniciList_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || _islemSuruyor)
            return;

        string kolon = DataGridViewKullaniciList.Columns[e.ColumnIndex].Name;
        int id = SupportService.SatirIdGetir(DataGridViewKullaniciList, e.RowIndex, "colId");

        if (id <= 0)
            return;

        string kullaniciAdi = SupportService.SatirMetinGetir(
            DataGridViewKullaniciList, e.RowIndex, "colKullaniciAdi");

        // Kullanıcı kendi hesabını silemez/pasifleştiremez; aksi hâlde
        // oturum açıkken yetkisini kaybedip bir daha giriş yapamaz.
        if (SupportService.KendiHesabiMi(kullaniciAdi))
        {
            SupportService.HataGoster("Açık oturumdaki hesabınız üzerinde bu işlemi yapamazsınız.");
            return;
        }

        _islemSuruyor = true;
        DataGridViewKullaniciList.Enabled = false;

        try
        {
            if (kolon == ColSil)
            {
                if (!SupportService.SilmeOnayiVer($"'{kullaniciAdi}' kullanıcısı silinsin mi?"))
                    return;

                var sonuc = await _userService.KullaniciSilAsync(id);
                await KullanicilariYukleAsync();
                SupportService.MesajGoster(sonuc);
            }
            else if (kolon == ColDurumDegistir)
            {
                var sonuc = await _userService.KullaniciDurumDegistirAsync(id);
                await KullanicilariYukleAsync();
                SupportService.MesajGoster(sonuc);
            }
        }
        catch (Exception ex)
        {
            SupportService.HataGoster("İşlem sırasında hata oluştu:\n" + ex.Message);
        }
        finally
        {
            _islemSuruyor = false;

            if (!IsDisposed)
            {
                DataGridViewKullaniciList.Enabled = true;
            }
        }
    } 
    private async void BtnGelirKategoriEkle_Click(object sender, EventArgs e)
    {
        if (_islemSuruyor)
        {
            return;
        }

        _islemSuruyor = true;
        BtnGelirTuruEkle.Enabled = false;

        try
        {
            var sonuc = await _parametreService.GelirTuruEkleAsync(txtGelirTuruAdi.Text);

            if (!sonuc.Basarili)
            {
                SupportService.HataGoster(sonuc.Mesaj);
                return;
            }

            txtGelirTuruAdi.Clear();
            await GelirTuruYukleAsync();
            SupportService.BilgiGoster(sonuc.Mesaj);
        }
        catch (Exception ex)
        {
            SupportService.HataGoster("Gelir kategorisi eklenirken hata oluştu:\n" + ex.Message);
        }
        finally
        {
            _islemSuruyor = false;

            if (!IsDisposed)
            {
                BtnGelirTuruEkle.Enabled = true;
            }
        }
    }

    private async void DataGridViewGelirKategriList_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || _islemSuruyor)
            return;

        string kolon = DataGridViewGelirTuruList.Columns[e.ColumnIndex].Name;
        int id = SupportService.SatirIdGetir(DataGridViewGelirTuruList, e.RowIndex, "colId");

        if (id <= 0)
            return;

        string gelirTuruAdi = SupportService.SatirMetinGetir(DataGridViewGelirTuruList, e.RowIndex, "colAd");

        _islemSuruyor = true;
        DataGridViewGelirTuruList.Enabled = false;

        try
        {
            if (kolon == ColSil)
            {
                if (!SupportService.SilmeOnayiVer($"'{gelirTuruAdi}' gelir türü silinsin mi?"))
                    return;

                var sonuc = await _parametreService.GelirTuruSilAsync(id);
                await GelirTuruYukleAsync();
                SupportService.MesajGoster(sonuc);
            } 
        }
        catch (Exception ex)
        {
            SupportService.HataGoster("İşlem sırasında hata oluştu:\n" + ex.Message);
        }
        finally
        {
            _islemSuruyor = false;

            if (!IsDisposed)
            {
                DataGridViewGelirTuruList.Enabled = true;
            }
        }
    }
     
    private async void btnGiderKategoriEkle_Click(object sender, EventArgs e)
    {
        if (_islemSuruyor)
        {
            return;
        }

        _islemSuruyor = true;
        btnGiderKategoriEkle.Enabled = false;

        try
        {
            var sonuc = await _parametreService.GiderKategoriEkleAsync(txtGiderKategoriAdi.Text);

            if (!sonuc.Basarili)
            {
                SupportService.HataGoster(sonuc.Mesaj);
                return;
            }

            txtGiderKategoriAdi.Clear();
            await GiderKategorileriniYukleAsync();
            SupportService.BilgiGoster(sonuc.Mesaj);
        }
        catch (Exception ex)
        {
            SupportService.HataGoster("Gider kategorisi eklenirken hata oluştu:\n" + ex.Message);
        }
        finally
        {
            _islemSuruyor = false;

            if (!IsDisposed)
            {
                btnGiderKategoriEkle.Enabled = true;
            }
        }
    }

    private async void DataGridViewGiderKategriList_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || _islemSuruyor)
            return;

        string kolon = DataGridViewGiderKategriList.Columns[e.ColumnIndex].Name;
        int id = SupportService.SatirIdGetir(DataGridViewGiderKategriList, e.RowIndex, "colId");

        if (id <= 0)
            return;

        string kategoriAdi = SupportService.SatirMetinGetir(DataGridViewGiderKategriList, e.RowIndex, "colAd");

        _islemSuruyor = true;
        DataGridViewGiderKategriList.Enabled = false;

        try
        {
            if (kolon == ColSil)
            {
                if (!SupportService.SilmeOnayiVer($"'{kategoriAdi}' gider kategorisi silinsin mi?"))
                    return;

                var sonuc = await _parametreService.GiderKategoriSilAsync(id);
                await GiderKategorileriniYukleAsync();
                SupportService.MesajGoster(sonuc);
            }
            else if (kolon == ColDurumDegistir)
            {
                var sonuc = await _parametreService.GiderKategoriDurumDegistirAsync(id);
                await GiderKategorileriniYukleAsync();
                SupportService.MesajGoster(sonuc);
            }
        }
        catch (Exception ex)
        {
            SupportService.HataGoster("İşlem sırasında hata oluştu:\n" + ex.Message);
        }
        finally
        {
            _islemSuruyor = false;

            if (!IsDisposed)
            {
                DataGridViewGiderKategriList.Enabled = true;
            }
        }
    }
   
}
