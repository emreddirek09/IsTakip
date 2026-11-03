using System.Data;
using System.Diagnostics;
using System.Management;

namespace IsTakip.Forms;

public partial class FormBilgisayarım : Form
{
    public FormBilgisayarım()
    {
        InitializeComponent();
    }

    private void FormBilgisayarım_Load(object sender, EventArgs e)
    {
        BilgisayarimHakkinda_Load();
    }

    private void BilgisayarimHakkinda_Load()
    {
        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = Environment.ProcessPath, // .NET Core / .NET 5+ için
            Verb = "runas",   //admin yetkisi ile çalıştırmak için
            UseShellExecute = true
        };

        DataTable table = new DataTable();
        table.Columns.Add("Özellik");
        table.Columns.Add("Değer");

        table.Rows.Add("Bilgisayar Adı", Environment.MachineName);
        table.Rows.Add("Kullanıcı Adı", Environment.UserName);

        using (ManagementObjectSearcher searcher =
            new ManagementObjectSearcher(
                "SELECT Caption, Version, OSArchitecture FROM Win32_OperatingSystem"))
        {
            foreach (ManagementObject obj in searcher.Get())
            {
                table.Rows.Add("Windows Sürümü", obj["Caption"]);
                table.Rows.Add("Windows Versiyonu", obj["Version"]);
                table.Rows.Add("Sistem Türü", obj["OSArchitecture"]);
            }
        }

        using (ManagementObjectSearcher searcher =
            new ManagementObjectSearcher(
                "SELECT Name FROM Win32_Processor"))
        {
            foreach (ManagementObject obj in searcher.Get())
            {
                table.Rows.Add("İşlemci", obj["Name"]);
                break;
            }
        }

        using (ManagementObjectSearcher searcher =
            new ManagementObjectSearcher(
                "SELECT TotalPhysicalMemory FROM Win32_ComputerSystem"))
        {
            foreach (ManagementObject obj in searcher.Get())
            {
                double ram = Convert.ToDouble(obj["TotalPhysicalMemory"]);
                table.Rows.Add("Toplam RAM",
                    Math.Round(ram / 1024 / 1024 / 1024, 2) + " GB");
            }
        }

        using (ManagementObjectSearcher searcher =
            new ManagementObjectSearcher(
                "SELECT Manufacturer, Model FROM Win32_ComputerSystem"))
        {
            foreach (ManagementObject obj in searcher.Get())
            {
                table.Rows.Add("Üretici", obj["Manufacturer"]);
                table.Rows.Add("Model", obj["Model"]);
            }
        }

        using (ManagementObjectSearcher searcher =
            new ManagementObjectSearcher(
                "SELECT SerialNumber, SMBIOSBIOSVersion FROM Win32_BIOS"))
        {
            foreach (ManagementObject obj in searcher.Get())
            {
                table.Rows.Add("BIOS Sürümü", obj["SMBIOSBIOSVersion"]);
                table.Rows.Add("Seri Numarası", obj["SerialNumber"]);
            }
        }


        dataGridView1.DataSource = table;
        dataGridView1.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;
        dataGridView1.ReadOnly = true;
        dataGridView1.AllowUserToAddRows = false;

    }





}
