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
        DataTable table = new DataTable();

        table.Columns.Add("Özellik");
        table.Columns.Add("Değer");

        // Bilgisayar bilgileri
        table.Rows.Add("Bilgisayar Adı", Environment.MachineName);
        table.Rows.Add("Kullanıcı Adı", Environment.UserName);
        table.Rows.Add("İşlem Sistemi", Environment.Is64BitOperatingSystem ? "64 Bit" : "32 Bit");

        // Windows bilgileri
        using (ManagementObjectSearcher searcher =
            new ManagementObjectSearcher(
                "SELECT Caption, Version, OSArchitecture, LastBootUpTime FROM Win32_OperatingSystem"))
        {
            foreach (ManagementObject obj in searcher.Get())
            {
                table.Rows.Add("Windows Sürümü", obj["Caption"]);
                table.Rows.Add("Windows Versiyonu", obj["Version"]);
                table.Rows.Add("Sistem Türü", obj["OSArchitecture"]);

                if (obj["LastBootUpTime"] != null)
                {
                    DateTime bootTime = ManagementDateTimeConverter.ToDateTime(
                        obj["LastBootUpTime"].ToString());

                    table.Rows.Add("Son Açılış", bootTime.ToString("dd.MM.yyyy HH:mm"));
                }
            }
        }

        // İşlemci bilgileri
        using (ManagementObjectSearcher searcher =
            new ManagementObjectSearcher(
                "SELECT Name, NumberOfCores, NumberOfLogicalProcessors, LoadPercentage, MaxClockSpeed FROM Win32_Processor"))
        {
            foreach (ManagementObject obj in searcher.Get())
            {
                table.Rows.Add("İşlemci", obj["Name"]);
                table.Rows.Add("Fiziksel Çekirdek", obj["NumberOfCores"]);
                table.Rows.Add("Mantıksal İşlemci", obj["NumberOfLogicalProcessors"]);
                table.Rows.Add("CPU Kullanımı", obj["LoadPercentage"] + " %");
                table.Rows.Add("Maksimum CPU Hızı", obj["MaxClockSpeed"] + " MHz");
            }
        }

        // RAM bilgileri
        using (ManagementObjectSearcher searcher =
            new ManagementObjectSearcher(
                "SELECT TotalVisibleMemorySize, FreePhysicalMemory FROM Win32_OperatingSystem"))
        {
            foreach (ManagementObject obj in searcher.Get())
            {
                double total = Convert.ToDouble(obj["TotalVisibleMemorySize"]);
                double free = Convert.ToDouble(obj["FreePhysicalMemory"]);
                double used = total - free;

                table.Rows.Add("Toplam RAM",
                    Math.Round(total / 1024 / 1024, 2) + " GB");

                table.Rows.Add("Kullanılan RAM",
                    Math.Round(used / 1024 / 1024, 2) + " GB");

                table.Rows.Add("Boş RAM",
                    Math.Round(free / 1024 / 1024, 2) + " GB");

                table.Rows.Add("RAM Kullanımı",
                    Math.Round((used / total) * 100, 1) + " %");
            }
        }

        // Anakart ve bilgisayar modeli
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

        // Disk fiziksel bilgileri
        using (ManagementObjectSearcher searcher =
            new ManagementObjectSearcher(
                "SELECT Model, Size, InterfaceType, MediaType FROM Win32_DiskDrive"))
        {
            foreach (ManagementObject obj in searcher.Get())
            {
                table.Rows.Add("Disk Modeli", obj["Model"]);

                if (obj["Size"] != null)
                {
                    double size = Convert.ToDouble(obj["Size"]);

                    table.Rows.Add("Disk Kapasitesi",
                        Math.Round(size / 1024 / 1024 / 1024, 2) + " GB");
                }

            }
        }

        // Disk bölümleri ve boş alan
        using (ManagementObjectSearcher searcher =
            new ManagementObjectSearcher(
                "SELECT DeviceID, Size, FreeSpace FROM Win32_LogicalDisk WHERE DriveType=3"))
        {
            foreach (ManagementObject obj in searcher.Get())
            {
                if (obj["Size"] == null || obj["FreeSpace"] == null)
                    continue;

                double size = Convert.ToDouble(obj["Size"]);
                double free = Convert.ToDouble(obj["FreeSpace"]);

                if (size <= 0)
                    continue;

                table.Rows.Add(obj["DeviceID"] + " Toplam Alan",
                    Math.Round(size / 1024 / 1024 / 1024, 2) + " GB");

            }
        }

        // Ekran kartı
        using (ManagementObjectSearcher searcher =
            new ManagementObjectSearcher(
                "SELECT Name, DriverVersion FROM Win32_VideoController"))
        {
            foreach (ManagementObject obj in searcher.Get())
            {
                table.Rows.Add("Ekran Kartı", obj["Name"]);
                table.Rows.Add("Ekran Kartı Sürücüsü", obj["DriverVersion"]);
            }
        }



        // DataGridView ayarları
        kryptonDataGridView1.DataSource = table;
        kryptonDataGridView1.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        kryptonDataGridView1.ReadOnly = true;
        kryptonDataGridView1.AllowUserToAddRows = false;
        kryptonDataGridView1.AllowUserToDeleteRows = false;
        kryptonDataGridView1.RowHeadersVisible = false;
        kryptonDataGridView1.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;
    }
}
