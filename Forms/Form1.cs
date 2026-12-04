 
using IsTakip.Enum;
using IsTakip.Forms;
using IsTakip.Services;
using Krypton.Toolkit;
using Serilog; 

namespace IsTakip;

public partial class Form1 : BaseForm
{
    private readonly UserService _userService = new();
    private readonly LisansKontrol _lisansKontrol = new();
    private const int MaxPinLength = 4;
    private const int MaxDeneme = 3;
    private int denemeSayisi = 0;

    // Çift tıklama koruması: async işlem sürerken ikinci tıklama yok sayılır.
    private bool _girisSuruyor;

    // Açık olan ana form. Çıkışta yeni bir tane açmak yerine aynı örneği kapatırız.
    private AnaForm? _anaForm;

    public Form1()
    {
        Loglama.Baslat();
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        UyariGizle();
        SifreDurumunuGuncelle();
        lblFoodServe();

        this.ActiveControl = txtKullaniciAdi;
        txtKullaniciAdi.Select(); 
    }

    private bool isPasswordVisible = false;

    private void btnTogglePassword_Click(object sender, EventArgs e)
    {
        isPasswordVisible = !isPasswordVisible;

        if (isPasswordVisible)
        {
            txtNum.UseSystemPasswordChar = false;
            txtNum.PasswordChar = '\0';
            btnTogglePassword.Text = "👁";
        }
        else
        {
            txtNum.UseSystemPasswordChar = true;           
            btnTogglePassword.Text = "🙈";
        }
    } 

    private void lblFoodServe()
    {
        int startYear = 2026;
        int currentYear = DateTime.Now.Year;
        string yearText = currentYear > startYear ? $"{startYear}-{currentYear}" : $"{startYear}";

        lblFootServer.Text = $"Emre Direk © {yearText}";
    }
    private void btnGirisYap_Click(object sender, EventArgs e)
    {
        LoginControl();
    }

    private async void LoginControl()
    {
        // Çift tıklama / Enter + tıklama kombinasyonunda ikinci isteği engelle.
        if (_girisSuruyor)
        {
            return;
        }

        try
        {
            string? secilenKullanici = txtKullaniciAdi.Text?.Trim();

            if (string.IsNullOrEmpty(secilenKullanici))
            {
                UyariGoster(DilService.Cevir("Lütfen kullanıcı adını seçiniz."));
                txtKullaniciAdi.Focus();
                return;
            }

            if (txtNum.Text.Length == 0)
            {
                UyariGoster(DilService.Cevir("Lütfen Şifre giriniz."));
                txtNum.Focus();
                return;
            }

            _girisSuruyor = true;
            btnGirisYap.Enabled = false;

            var (kullanici, basarili) = await _userService.KullaniciGirisKontrolAsync(secilenKullanici, txtNum.Text);
            if (kullanici is null)
            {
                UyariGoster(DilService.Cevir("Kullanıcı bulunamadı. Yönetici ile iletişime geçiniz."));
                SifreTemizle();
                txtKullaniciAdi.Clear();
                return;
            }

            string _UserRoles = kullanici.UserRoles.Select(ur => ur.Role.RoleName == null ? string.Empty : ur.Role.RoleName).FirstOrDefault();


            if (basarili)
            {
                UyariGizle();

                if (kullanici.UserName == RoleEnum.Administrator.ToString())
                {
                    var _sonuc = await _lisansKontrol.LisansGuncelle();
                    SupportService.MesajGoster(_sonuc);
                    SifreTemizle();
                    return;
                }
                if (kullanici.UserName == RoleEnum.Admin.ToString())
                {
                    var (success, message) = await _lisansKontrol.AddLisans();
                    SupportService.MesajGoster((success, message));
                }

                var (lisans, gecerli) = await _lisansKontrol.LisansGecerliMi();
                if (!gecerli)
                {
                    if (lisans == null)
                    {
                        SupportService.MesajGoster((false, "Lisans bilgisi bulunamadı. Lütfen sistem yöneticinize başvurun."));
                        return;

                    }
                    else if (lisans.ExpirationDate < DateTime.Now)
                    {
                        SupportService.MesajGoster((false, "Lisans süresi dolmuş. Lütfen sistem yöneticinize başvurun."));
                        return;

                    }
                    else
                    {
                        SupportService.MesajGoster((false, "Lisans süresi dolmuş. Lütfen sistem yöneticinize başvurun."));
                        return;

                    }
                }


                Oturum.Baslat(secilenKullanici, _UserRoles);
                Oturum.KullaniciId = kullanici.UserId;
                Log.Information("Giriş yapan kullanıcı: {KullaniciAdi} | Rol: {RolAdi}",
                    Oturum.KullaniciAdi, Oturum.RolAdi);
                AnaFormAc();

                return;
            }

            denemeSayisi++;

            int kalan = MaxDeneme - denemeSayisi;

            if (kalan > 0)
            {
                string hatali = DilService.Cevir("Kullanıcı adı veya Şifre yanlış.");
                string kalanMetin = DilService.Cevir("Kalan deneme");
                UyariGoster($"{hatali} {kalanMetin}: {kalan}");
            }
            else
            {
                UyariGoster(DilService.Cevir("Çok fazla hatalı deneme. Terminal kilitlendi."));
            }

            SifreTemizle();
        }
        catch (Exception ex)
        {
            SupportService.HataKaydet("Giriş sırasında beklenmeyen bir hata oluştu.", ex);
            UyariGoster(DilService.Cevir("Giriş sırasında beklenmeyen bir hata oluştu."));
            SifreTemizle();
        }
        finally
        {
            _girisSuruyor = false;

            if (!IsDisposed)
            {
                btnGirisYap.Enabled = denemeSayisi < MaxDeneme;
            }
        }
    }

    /// <summary>
    /// Ana formu tek örnek olarak açar. Form kapandığında giriş ekranı geri gelir;
    /// böylece çıkışta mükerrer AnaForm örnekleri birikmez.
    /// </summary>
    private void AnaFormAc()
    {
        // Önceki örnek hâlâ açıksa (beklenmeyen durum) önce onu kapat.
        if (_anaForm is { IsDisposed: false })
        {
            _anaForm.FormClosed -= AnaForm_FormClosed;
            _anaForm.Close();
            _anaForm.Dispose();
        }

        var form = new AnaForm();

        _anaForm = form;
        form.FormClosed += AnaForm_FormClosed;

        form.Show();
        Hide();
    }

    private void AnaForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        if (sender is Form kapanan)
        {
            kapanan.FormClosed -= AnaForm_FormClosed;
        }

        _anaForm = null;
        Oturum.Bitir();
         if (IsDisposed)
        {
            return;
        }

         txtNum.Clear();
        txtKullaniciAdi.Clear();
        denemeSayisi = 0;
        UyariGizle();
        SifreDurumunuGuncelle();

        Show();
        WindowState = FormWindowState.Normal;
        Activate();
        txtKullaniciAdi.Focus();
    }

    private void btnGirisYapNumber_Click(object sender, EventArgs e)
    {
        try
        {
            if (sender is not KryptonButton button)
            {
                return;
            }

            if (txtNum.Text.Length >= MaxPinLength)
            {
                return;
            }

            UyariGizle();
            txtNum.Text += button.Values.Text;
            SifreDurumunuGuncelle();
        }
        catch (Exception ex)
        {
            UyariGoster("Hata: " + ex.Message);
            SifreTemizle();
        }
    }

    private void btnDEL_Click(object sender, EventArgs e)
    {
        try
        {
            UyariGizle();

            if (txtNum.Text.Length > 0)
            {
                txtNum.Text = txtNum.Text.Substring(0, txtNum.Text.Length - 1);
            }

            SifreDurumunuGuncelle();
        }
        catch (Exception ex)
        {
            UyariGoster("Hata: " + ex.Message);
            SifreTemizle();
        }
    }

    private void btnOK_Click(object sender, EventArgs e)
    {
        UyariGizle();
        SifreTemizle();
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        // Ana form kapanırken zaten loglandıysa mükerrer satır yazılmayı.
        if (Oturum.GirisYapildi)
        {
            Log.Information("Çıkış yapan kullanıcı: {KullaniciAdi} | Rol: {RolAdi}",
                Oturum.KullaniciAdi, Oturum.RolAdi);
        }

        Oturum.Bitir();
        Application.Exit();
        Loglama.Kapat();
    }

    private void SifreTemizle()
    {
        txtNum.Clear();

        SifreDurumunuGuncelle();
        txtNum.Focus();
    }

    private void SifreDurumunuGuncelle()
    {
        int uzunluk = txtNum.Text.Length;

        lblPinHint.Values.Text = uzunluk == 0
            ? Services.DilService.Cevir("4 haneli")
            : $"{uzunluk} / {MaxPinLength}";

        btnGirisYap.Enabled = denemeSayisi < MaxDeneme;
    }

    private void UyariGoster(string mesaj)
    {
        lblAlert.Values.Text = mesaj;
        pnlAlert.Visible = true;
    }

    private void UyariGizle()
    {
        pnlAlert.Visible = false;
        lblAlert.Values.Text = string.Empty;
    }

    private void txtNum_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
        {
            e.Handled = true;
            return;
        }

        if (e.KeyChar == (char)Keys.Enter)
        {
            e.Handled = true;
            LoginControl();
            return;
        }

        UyariGizle();
    }

     private void txtKullaniciAdi_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.SuppressKeyPress = true;
        e.Handled = true;

        if (txtNum.Text.Length == 0)
        {
            txtNum.Focus();
        }
        else
        {
            LoginControl();
        }
    }
     
}
