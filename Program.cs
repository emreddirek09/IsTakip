using IsTakip.Forms;

namespace IsTakip
{
    internal static class Program
    { 
        [STAThread]
        static void Main()
        {
           
            ApplicationConfiguration.Initialize();
            Application.Run(new FormAyarlar());
        }
    }
}