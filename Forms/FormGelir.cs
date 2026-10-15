using IsTakip.Entities;
using IsTakip.Repositories;
using Microsoft.EntityFrameworkCore;
using System; 

namespace IsTakip;

public partial class FormGelİr : Form
{
    public FormGelİr()
    {
        InitializeComponent();
    }
    GelirService GelirRepository = new GelirService();
    private readonly DbSet<Gelir> _gelirler;
    private int? _duzenlenenGelirId = null; 
    private void FormGelir_Load(object sender, EventArgs e)
    {
        this.ControlBox = false;
        GelirleriGetir();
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
                GelirleriGetir();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

    }

    private void GelirleriGetir()
    {
        GridViewAyarla();

        kryptonDataGridView1.DataSource = GelirRepository.GetAllWithDetails();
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

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colId",
            HeaderText = "ID",
            DataPropertyName = "Id",
            FillWeight = 40
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTarih",
            HeaderText = "Tarih",
            DataPropertyName = "Tarih",
            DefaultCellStyle = { Format = "dd.MM.yyyy HH:mm" },
            FillWeight = 90
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colMusteri",
            HeaderText = "Müşteri Adı",
            DataPropertyName = "MusteriAdi"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colMusteriTelefon",
            HeaderText = "Müşteri Telefon",
            DataPropertyName = "MusteriTelefon"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colArac",
            HeaderText = "Araç Türü",
            DataPropertyName = "AracTuru"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colIslem",
            HeaderText = "Yapılan İşlem",
            DataPropertyName = "YapilanIslem"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colOdeme",
            HeaderText = "Ödeme Yöntemi",
            DataPropertyName = "OdemeYontemi"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colPlaka",
            HeaderText = "Plaka",
            DataPropertyName = "Plaka"
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTutar",
            HeaderText = "Tutar",
            DataPropertyName = "Tutar",
            DefaultCellStyle = { Format = "N2" }
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewButtonColumn
        {
            Name = "colDuzenle",
            HeaderText = "İşlem",
            Text = "Düzenle",
            UseColumnTextForButtonValue = true,
            FillWeight = 60
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewButtonColumn
        {
            Name = "colSil",
            HeaderText = "Sil",
            Text = "Sil",
            UseColumnTextForButtonValue = true,
            FillWeight = 40
        });
    }
     

    private void kryptonDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        int gelirId = Convert.ToInt32(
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

            GelirRepository.Delete(gelirId);

            GelirleriGetir();

            MessageBox.Show("Kayıt silindi.");
        }
        else if (sutunAdi == "colDuzenle")
        {
            var kayit = GelirRepository.GetAllWithDetails()
                .FirstOrDefault(x => x.Id == gelirId);

            if (kayit == null)
            {
                MessageBox.Show("Kayıt bulunamadı.");
                return;
            }

            using var form = new GelirKaydi(kayit);

            if (form.ShowDialog() == DialogResult.OK)
            {
                GelirleriGetir();
            }
        }
    }
}
