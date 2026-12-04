using Krypton.Toolkit;
using Serilog;

namespace IsTakip.Services;

/// <summary>
/// Kullanıcıya gösterilen tüm mesajların tek çıkış noktası.
///
/// Sorumluluklar:
/// - Mesajı aktif dile çevirmek (<see cref="DilService.Cevir(string)"/>).
/// - MessageBox başlıklarını da çevirmek.
/// - Hataları Serilog'a yazmak (teknik ayrıntı log'da, kullanıcıya sade mesaj).
///
/// Servisler yalnızca Türkçe kaynak mesaj üretir; çeviri burada, gösterim
/// anında yapılır. Böylece her servisi ayrı ayrı değiştirmek gerekmez.
/// </summary>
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

    /// <summary>Onay diyalogu. Metin ve başlık aktif dile çevrilir.</summary>
    public static bool SilmeOnayiVer(string mesaj)
    {
        return MessageBox.Show(
            DilService.Cevir(mesaj),
            DilService.Cevir("Silme Onayı"),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    /// <summary>Özel başlıklı Evet/Hayır onayı. Varsayılan seçim "Hayır".</summary>
    public static bool OnayAl(string mesaj, string baslik)
    {
        return MessageBox.Show(
            DilService.Cevir(mesaj),
            DilService.Cevir(baslik),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    /// <summary>Servis sonucunu tipine göre bilgi veya hata olarak gösterir.</summary>
    public static void MesajGoster((bool Basarili, string Mesaj) sonuc)
    {
        if (sonuc.Basarili)
        {
            BilgiGoster(sonuc.Mesaj);
        }
        else
        {
            HataGoster(sonuc.Mesaj);
        }
    }

    public static void BilgiGoster(string mesaj)
    {
        // Bilgi mesajı hata değildir; uyarı seviyesinde yazılırsa gerçek
        // uyarılar log içinde kaybolur.
        Log.Information("Kullanıcıya bilgi gösterildi: {Mesaj}", mesaj);

        MessageBox.Show(
            DilService.Cevir(mesaj),
            DilService.Cevir("Bilgi"),
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    /// <summary>
    /// Hata olmayan ama kullanıcının dikkatini gerektiren mesajlar
    /// (örn. "lisansın bitmesine 29 gün kaldı"). Info simgesiyle gösterilir,
    /// log'a Information seviyesinde yazılır.
    /// </summary>
    public static void UyariGoster(string mesaj)
    {
        Log.Information("Kullanıcıya uyarı gösterildi: {Mesaj}", mesaj);

        MessageBox.Show(
            DilService.Cevir(mesaj),
            DilService.Cevir("Uyarı"),
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    public static void HataGoster(string mesaj)
    {
        // Teknik ayrıntı log'da tutulur; kullanıcıya çevrilmiş mesaj gösterilir.
        Log.Warning("Kullanıcıya hata gösterildi: {Mesaj}", mesaj);

        MessageBox.Show(
            DilService.Cevir(mesaj),
            DilService.Cevir("Hata"),
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    /// <summary>
    /// Beklenmeyen bir istisna için kullanıcıya sade mesaj gösterir;
    /// ayrıntı yalnızca günlüğe yazılır (kural: exception detayı kullanıcıya gösterilmez).
    /// </summary>
    public static void HataGoster(string mesaj, Exception ex)
    {
        Log.Error(ex, "Kullanıcı işlemi başarısız: {Mesaj}", mesaj);
        HataGoster(mesaj);
    }

    /// <summary>Teknik hata ayrıntısını kullanıcıya göstermeden loglayan yardımcı.</summary>
    public static void HataKaydet(string islem, Exception ex, string? ek = null)
    {
        Log.Error(ex, "{Islem}{Ek}", islem, string.IsNullOrWhiteSpace(ek) ? string.Empty : " | " + ek);
    }
}
