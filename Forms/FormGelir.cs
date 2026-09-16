using System;
using System.Linq;
using System.Windows.Forms;

namespace IsTakip
{
    public partial class FormGelİr : Form
    {
        public FormGelİr()
        {
            InitializeComponent();
        }

        private void FormGelir_Load(object sender, EventArgs e)
        {
            this.ControlBox = false;
        }

        private void gelirKaydet_Click(object sender, EventArgs e)
        {

            try
            {
                using (GelirKaydi popup = new GelirKaydi())

                {
                    popup.StartPosition = FormStartPosition.CenterParent;
                    popup.MaximizeBox = false;
                    popup.MinimizeBox = false;
                    popup.ShowDialog(this);

                    popup.Dispose();


                    MessageBox.Show("Gelir kaydı başarıyla oluşturuldu.");

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }
    }

}
