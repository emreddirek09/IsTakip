using IsTakip.Repositories;
using System;
using System.Linq;
using System.Windows.Forms;

namespace IsTakip;

public partial class FormGelİr : Form
{
    public FormGelİr()
    {
        InitializeComponent();
    }
    GelirService GelirRepository = new GelirService();

    private void FormGelir_Load(object sender, EventArgs e)
    {
        this.ControlBox = false;
        GelirListele();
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
                GelirListele();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

    }

    private void GelirListele()
    {
        try
        { 
            var gelirler = GelirRepository.GetAll();
            kryptonDataGridView1.DataSource = gelirler;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
     
}
