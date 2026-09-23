 

namespace IsTakip
{
    public partial class Home : Form
    {

        public Home()
        {
            InitializeComponent();
            grpGelir.Visible = false;
            grpGider.Visible = false;
        } 
        private void SetMenuTitle(string title)
        {
            groupBox1.Text = title;
        }
        private void güToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void anaSaydaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetMenuTitle("Ana Sayfa");
            grpGelir.Visible = false;
            grpGider.Visible = false;

        }

        private void gelirİşlemleriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetMenuTitle("Gelir İşlemleri");
            grpGelir.Visible = true;
            grpGider.Visible = false;
        }

        private void btnGelirEkle_Click(object sender, EventArgs e)
        {
            try
            { 
            }
            catch (Exception ex)
            {

                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                txtGelirAdi.Clear();  
            }

        }

        private void giderİşlemleriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetMenuTitle("Gider İşlemleri");

            grpGelir.Visible = false;
            grpGider.Visible = true;
        }

        private void raporlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetMenuTitle("Raporlar");
        
        }

        
    }
}
