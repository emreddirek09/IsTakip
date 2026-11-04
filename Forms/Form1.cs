using System;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace IsTakip
{
    public partial class Form1 : Form
    {
        // Mevcut kimlik doğrulama mekanizması korunuyor (P0-4 ayrı bir karar).
        private string comboBoxUserName = "Emre";
        private string numberPass = "1234";

        private const int MaxPinLength = 4;
        private const int MaxDeneme = 3;

        private int denemeSayisi = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // DropDownList stilinde Text ataması seçim yapmaz; indeks ile seçiyoruz.
            comboBoxUser.SelectedIndex = comboBoxUser.Items.IndexOf(comboBoxUserName);
            if (comboBoxUser.SelectedIndex < 0 && comboBoxUser.Items.Count > 0)
            {
                comboBoxUser.SelectedIndex = 0;
            }

            UyariGizle();
            SifreDurumunuGuncelle();
            txtNum.Focus();
        }

        // =========================================================
        // GİRİŞ
        // =========================================================

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            LoginControl();
        }

        private void LoginControl()
        {
            try
            {
                string? secilenKullanici = comboBoxUser.SelectedItem as string;

                if (string.IsNullOrEmpty(secilenKullanici))
                {
                    UyariGoster("Lütfen kullanıcı adını seçiniz.");
                    comboBoxUser.Focus();
                    return;
                }

                if (txtNum.Text.Length == 0)
                {
                    UyariGoster("Lütfen PIN giriniz.");
                    txtNum.Focus();
                    return;
                }

                if (secilenKullanici == comboBoxUserName && txtNum.Text == numberPass)
                {
                    UyariGizle();
                    denemeSayisi = 0;

                    new AnaForm().Show();
                    this.Hide();
                    return;
                }

                denemeSayisi++;

                int kalan = MaxDeneme - denemeSayisi;

                if (kalan > 0)
                {
                    UyariGoster($"Kullanıcı adı veya PIN yanlış. Kalan deneme: {kalan}");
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

        // =========================================================
        // TUŞ TAKIMI
        // =========================================================

        private void btnGirisYapNumber_Click(object sender, EventArgs e)
        {
            try
            {
                // Yeni tasarımda kontroller KryptonButton; (Button)sender cast'i çalışma
                // zamanında InvalidCastException verirdi.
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
            Application.Exit();
        }

        // =========================================================
        // YARDIMCILAR
        // =========================================================

        private void LoginClear()
        {
            txtNum.Clear();
            SifreDurumunuGuncelle();
            txtNum.Focus();
        }

        private void SifreDurumunuGuncelle()
        {
            int uzunluk = txtNum.Text.Length;

            lblPinHint.Values.Text = uzunluk == 0
                ? $"{MaxPinLength} haneli"
                : $"{uzunluk} / {MaxPinLength}";

            // Dört hane girilince giriş butonu vurgulanır.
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

            // Klavyeden yazıldığında da önceki hata mesajı kalksın.
            UyariGizle();
        }
    }
}
