using System; 
using System.Windows.Forms; 

namespace IsTakip
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Yeni düzen kendi içinde dock edilmiş paneller kullanıyor;
            // önceki tabControl1'e ihtiyaç kalmadı.
        }

        private string comboBoxUserName = "Emre";
        private string numberPass = "1234";
        private int numberCount = 0;
        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            LoginControl();
        }
        private void LoginControl()
        {
            try
            {
                if (comboBoxUser.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen kullanıcı adını seçiniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBoxUser.SelectedItem.ToString() == comboBoxUserName && txtNum.Text == numberPass)
                {
                    MessageBox.Show("Giriş Başarılı!");

                    new AnaForm().Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre yanlış!", "Hata", MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning);
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                LoginClear();
            }
        }
        private void btnGirisYapNumber_Click(object sender, EventArgs e)
        {
            try
            {
                if (numberCount < 4)
                {
                    numberCount++;
                    Button button = (Button)sender;
                    txtNum.Text += button.Text;

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Hata: " + ex.Message);
                LoginClear();
            }



        }

        private void btnDEL_Click(object sender, EventArgs e)
        {

            Button button2 = (Button)sender;
            try
            {

                if (numberCount <= 4 && numberCount != 0)
                {
                    numberCount--;
                    txtNum.Text = txtNum.Text.Substring(0, txtNum.Text.Length - 1);
                }
                else if (numberCount == 0)
                {

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
                LoginClear();

            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            LoginClear();
        }

        private void LoginClear()
        {
            txtNum.Clear();
            numberCount = 0;
        }

        private void txtNum_KeyPress(object sender, KeyPressEventArgs e)
        {
            numberCount = txtNum.Text.Length;

            if (numberCount == 4)
            {
                e.Handled = true;
                MessageBox.Show("Şifre en fazla 4 haneli olabilir!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoginClear();
            }
        }
    }
}
