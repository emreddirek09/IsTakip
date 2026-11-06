using IsTakip.DTO;
using IsTakip.Services;
using Krypton.Toolkit;

namespace IsTakip.Forms;

public partial class FormAyarlar : Form
{
    public FormAyarlar()
    {
        InitializeComponent();
    }

    private readonly ParametreService _parametreService = new ParametreService();
    private void FormAyarlar_Load(object sender, EventArgs e)
    {
        FiltreVerileriniYukle();
    }
    private async Task FiltreVerileriniYukle()
    {
        try
        {
            comboKullaniciRole.DataSource = await _parametreService.GetAllRoles();
            comboKullaniciRole.DisplayMember = nameof(RoleDto.RoleName);
            comboKullaniciRole.ValueMember = nameof(RoleDto.Id);
             
            comboKullaniciRole.SelectedIndex = -1; 
        }
        catch (Exception ex)
        {
            MessageBox.Show("Filtre verileri yüklenirken hata oluştu:\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void GridViewAyarla()
    {
        DataGridView1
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
            Name = "colCount",
            HeaderText = "ID",
            DataPropertyName = "ToplamKayitSayisi",
            Visible = false
        });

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
            DataPropertyName = "Tarih",
            DefaultCellStyle = { Format = "dd.MM.yyyy HH:mm" }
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
            DefaultCellStyle = { Format = "N2" },
            FillWeight = 50
        });

        kryptonDataGridView1.Columns.Add(new DataGridViewButtonColumn
        {
            Name = "colDuzenle",
            HeaderText = "İşlem",
            Text = "Düzenle",
            UseColumnTextForButtonValue = true,
            FillWeight = 40
        });

    }


}
