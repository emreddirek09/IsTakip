using IsTakip.Context;
using IsTakip.Forms;

namespace IsTakip
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {

            ApplicationConfiguration.Initialize();
             
            try
            {
                DatabaseBaslatici.Hazirla();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veritabanı hazırlanamadı:\n" + ex.Message,
                    "Başlatma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            Application.Run(new Form1());
        }
    }
}