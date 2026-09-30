using IsTakip.DTO;
using IsTakip.Repositories;
using System;
using System.Linq;
using System.Windows.Forms;

namespace IsTakip
{
    public partial class GelirKaydi : Form
    {
        public GelirKaydi()
        {
            InitializeComponent();
        }
        GelirService _gelir = new GelirService();

        private void GelirKaydi_Load(object sender, EventArgs e)
        {

        }
        private void btnGelirKaydi_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(txtAracTuru.Text))
                {
                    MessageBox.Show("Araç türünü giriniz.");
                    txtAracTuru.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtYapilanIslem.Text))
                {
                    MessageBox.Show("Yapılan işlemi giriniz.");
                    txtYapilanIslem.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtOdemeYontemi.Text))
                {
                    MessageBox.Show("Ödeme yöntemini giriniz.");
                    txtOdemeYontemi.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMüsteriAdi.Text))
                {
                    MessageBox.Show("Müşteri adını giriniz.");
                    txtMüsteriAdi.Focus();
                    return;
                }

                if (!decimal.TryParse(txtTutar.Text, out decimal tutar))
                {
                    MessageBox.Show("Geçerli bir tutar giriniz.");
                    txtTutar.Focus();
                    return;
                }
                if (!long.TryParse(txtMusteriTelefon.Text, out long musteriTelefon))
                {
                    MessageBox.Show("Geçerli bir müşteri telefon numarası giriniz.");
                    txtMusteriTelefon.Focus();
                    return;
                }
                var result = _gelir.Add(new GelirDto
                {
                    AracTürü = txtAracTuru.Text.Trim(),
                    YapılanIslem = txtYapilanIslem.Text.Trim(),
                    OdemeYöntemi = txtOdemeYontemi.Text.Trim(),
                    MusteriAdı = txtMüsteriAdi.Text.Trim(),
                    MusteriTelefon = musteriTelefon,
                    Plaka = txtPlaka.Text.Trim(),
                    MusteriHakkinda = txtMüsteriHakkinda.Text.Trim(),
                    Tutar = tutar,
                    OlusturmaTarihi = DateTime.Now
                });
                 
                //if (result == Microsoft.EntityFrameworkCore.EntityState.Added)
                //{
                //    MessageBox.Show("Gelir kaydı başarıyla oluşturuldu.");
                //    this.Close();
                //}
                //else
                //{
                //    MessageBox.Show("Gelir kaydı oluşturulamadı.");
                //}

            }
            catch (Exception ex)
            {
                MessageBox.Show("Gelir kaydı eklenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }
    }
 
}
