
using IsTakip.Services;
using Krypton.Toolkit;

namespace IsTakip;

public partial class Form1 : Form
{
    UserService _userService = new UserService();
    private const int MaxPinLength = 4;
    private const int MaxDeneme = 3;
    private int denemeSayisi = 0;

    public Form1()
    {
        InitializeComponent();

    }

    private void Form1_Load(object sender, EventArgs e)
    {
        UyariGizle();
        SifreDurumunuGuncelle();

        this.ActiveControl = txtKullaniciAdi;
        txtKullaniciAdi.Select();
    }

    private void btnGirisYap_Click(object sender, EventArgs e)
    {
        LoginControl();
    }

    private async void LoginControl()
    {
        try
        {
            string? secilenKullanici = txtKullaniciAdi.Text;

            if (string.IsNullOrEmpty(secilenKullanici))
            {
                UyariGoster("Lütfen kullanıcı adını seçiniz.");
                txtKullaniciAdi.Focus();
                return;
            }

            if (txtNum.Text.Length == 0)
            {
                UyariGoster("Lütfen Şifre giriniz.");
                txtNum.Focus();
                return;
            }



            if (await _userService.KullaniciGirisKontrolAsync(txtKullaniciAdi.Text.Trim(), txtNum.Text))
            {
                UyariGizle();
                denemeSayisi = 0;

                Environment.SetEnvironmentVariable("USERNAME", txtKullaniciAdi.Text.Trim(), EnvironmentVariableTarget.Process);
                 
                new AnaForm().Show();
                this.Hide();
                return;
            }

            denemeSayisi++;

            int kalan = MaxDeneme - denemeSayisi;

            if (kalan > 0)
            {
                UyariGoster($"Kullanıcı adı veya Şifre yanlış. Kalan deneme: {kalan}");
            }
            else
            {
                UyariGoster("Çok fazla hatalı deneme. Terminal kilitlendi.");
                btnGirisYap.Enabled = false;
            }

            LoginClear();
        }
        catch (Exception ex)
        {
            UyariGoster("Giriş sırasında beklenmeyen bir hata oluştu: " + ex.Message);
            LoginClear();
        }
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
            LoginClear();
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
            LoginClear();
        }
    }

    private void btnOK_Click(object sender, EventArgs e)
    {
        UyariGizle();
        LoginClear();
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        Environment.SetEnvironmentVariable("USERNAME", null, EnvironmentVariableTarget.Process);
        Application.Exit();
    }


    private void LoginClear()
    {
        txtNum.Clear();
        txtKullaniciAdi.Clear();
        SifreDurumunuGuncelle();
        txtKullaniciAdi.Focus(); 
        Environment.SetEnvironmentVariable("USERNAME", null); 
    }

    private void SifreDurumunuGuncelle()
    {
        int uzunluk = txtNum.Text.Length;

        lblPinHint.Values.Text = uzunluk == 0
            ? $"{MaxPinLength} haneli"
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
}
