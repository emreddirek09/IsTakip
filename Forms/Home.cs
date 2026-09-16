using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IsTakip.Data;
using Betalgo.Ranul.OpenAI;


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
        GelirEkle gelirEkle = new GelirEkle();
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
                gelirEkle.GelirTablosuListesi.Add(new GelirGiderTablosu.GelirTablosu
                {
                    GelirAdi = txtGelirAdi.Text,
                    Id = gelirEkle.GelirTablosuListesi.Count + 1
                });
            }
            catch (Exception ex)
            {

                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                txtGelirAdi.Clear(); 
                foreach (var gelir in gelirEkle.GelirTablosuListesi)
                {
                    comboBox1.DataSource = gelirEkle.GelirTablosuListesi;
                    comboBox1.DisplayMember = "GelirAdi";
                    comboBox1.ValueMember = "Id";
                }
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
