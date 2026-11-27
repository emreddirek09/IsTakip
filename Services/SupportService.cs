using Krypton.Toolkit;
using Serilog;

namespace IsTakip.Services;

public class SupportService
{
    public static int SatirIdGetir(KryptonDataGridView grid, int satirIndex, string kolonAdi)
    {
        object? deger = grid.Rows[satirIndex].Cells[kolonAdi].Value;
        return deger is null || deger == DBNull.Value ? 0 : Convert.ToInt32(deger);
    }

    public static string SatirMetinGetir(KryptonDataGridView grid, int satirIndex, string kolonAdi)
    {
        object? deger = grid.Rows[satirIndex].Cells[kolonAdi].Value;
        return deger is null || deger == DBNull.Value ? string.Empty : deger.ToString() ?? string.Empty;
    }
     
    public static bool KendiHesabiMi(string kullaniciAdi)
    {
        return !string.IsNullOrWhiteSpace(Oturum.KullaniciAdi)
            && string.Equals(Oturum.KullaniciAdi, kullaniciAdi, StringComparison.OrdinalIgnoreCase);
    }

    public static bool SilmeOnayiVer(string mesaj)
    {
        return MessageBox.Show(mesaj, "Silme Onayı", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    public static void MesajGoster((bool Basarili, string Mesaj) sonuc)
    {
        if (sonuc.Basarili)
            BilgiGoster(sonuc.Mesaj);
        else
            HataGoster(sonuc.Mesaj);
    }

    public static void BilgiGoster(string mesaj)
    {
        MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static void HataGoster(string mesaj)
    {
        // Uygulamadaki tüm kullanıcı hataları buradan geçtiği için tek noktadan günlüğe yazılır.
        Log.Warning("Kullanıcıya hata gösterildi: {Mesaj}", mesaj);

        MessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
