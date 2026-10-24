using IsTakip.Forms;
using IsTakip.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IsTakip
{
    public partial class FormGilder : Form
    {
        public FormGilder()
        {
            InitializeComponent();
        }

        private async void FormGider_Load(object sender, EventArgs e)
        {
            this.ControlBox = false;
            GridViewAyarla();
            await GiderleriGetir();
        }

        private GiderService GiderRepository = new GiderService();
        private async void gelirKaydet_Click(object sender, EventArgs e)
        {

            try
            {
                using (GiderKaydi popup = new GiderKaydi())

                {
                    popup.StartPosition = FormStartPosition.CenterParent;
                    popup.MaximizeBox = false;
                    popup.MinimizeBox = false;
                    popup.ShowDialog(this);
                    popup.Dispose();

                    await GiderleriGetir();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void GridViewAyarla()
        {
            kryptonDataGridView1.AutoGenerateColumns = false;
            kryptonDataGridView1.Columns.Clear();
            kryptonDataGridView1.AllowUserToAddRows = false;
            kryptonDataGridView1.AllowUserToDeleteRows = false;
            kryptonDataGridView1.ReadOnly = true;
            kryptonDataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            kryptonDataGridView1.MultiSelect = false;
            kryptonDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



            kryptonDataGridView1.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colSil",
                HeaderText = "Sil",
                Text = "Sil",
                UseColumnTextForButtonValue = true,
                FillWeight = 20
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Visible = false
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTarih",
                HeaderText = "Tarih",
                DataPropertyName = "OlusturmaTarihi",
                DefaultCellStyle = { Format = "dd.MM.yyyy HH:mm" },
                FillWeight = 100
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colGiderTuru",
                HeaderText = "Gider Türü",
                DataPropertyName = "GiderKategoriName",
                FillWeight = 100
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colAciklama",
                HeaderText = "Gider Açıklama",
                DataPropertyName = "Aciklama",
                FillWeight = 100
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colOdemeYontemi",
                HeaderText = "Ödeme Yöntemi",
                DataPropertyName = "OdemeYöntemiName",
                FillWeight = 100
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTutar",
                HeaderText = "Tutar",
                DataPropertyName = "Tutar",
                DefaultCellStyle = { Format = "N2" },
                FillWeight = 100
            });

            kryptonDataGridView1.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colDuzenle",
                HeaderText = "İşlem",
                Text = "Düzenle",
                UseColumnTextForButtonValue = true,
                FillWeight = 100
            });

        }

        public async Task GiderleriGetir()
        {
            kryptonDataGridView1.DataSource = await GiderRepository.GetAllWithDetails();
        }

        private async void kryptonDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int giderId = Convert.ToInt32(
                kryptonDataGridView1.Rows[e.RowIndex].Cells["colId"].Value);

            string sutunAdi = kryptonDataGridView1.Columns[e.ColumnIndex].Name;

            if (sutunAdi == "colSil")
            {
                var cevap = MessageBox.Show(
                    "Bu gelir kaydını silmek istediğinize emin misiniz?",
                    "Kayıt Silme",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (cevap != DialogResult.Yes)
                    return;

                await GiderRepository.Delete(giderId);

                await GiderleriGetir();

                MessageBox.Show("Kayıt silindi.");
            }
            else if (sutunAdi == "colDuzenle")
            {
                var kayitlar = await GiderRepository.GetAllWithDetails();

                var kayit = kayitlar.FirstOrDefault(x => x.Id == giderId);

                if (kayit == null)
                {
                    MessageBox.Show("Kayıt bulunamadı.");
                    return;
                }

                using var form = new GiderKaydi(kayit);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    await GiderleriGetir();
                }

            }
        }
    }
}
