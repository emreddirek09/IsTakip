using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Services;

/// <summary>
/// Lisans doğrulama. Her metot kendi <see cref="IsTakipDbContext"/>'ini açar ve kapatır.
/// <see cref="LisansStatus"/> uygulama genelinde okunan statik bir bayraktır.
/// </summary>
public class LisansKontrol
{
    public static bool LisansStatus { get; private set; }

    private static IsTakipDbContext Yeni() => DbContextFactory.Olustur();

    public async Task<(LisansDto? Lisans, bool Gecerli)> LisansGecerliMi()
    {
        using var context = Yeni();

        Lisans? lisans = await context.Lisanslar.AsNoTracking().FirstOrDefaultAsync();

        if (lisans == null)
        {
            LisansStatus = false;
            return (null, false);
        }

        if (!lisans.IsActive)
        {
            LisansStatus = false;
            return (Donustur(lisans, "Lisans aktif değil."), false);
        }

        if (DateTime.Now > lisans.ExpirationDate)
        {
            LisansStatus = false;
            return (Donustur(lisans, "Lisans süresi dolmuş. Lütfen lisansınızı yenileyin."), false);
        }

        LisansStatus = true;
        return (Donustur(lisans, "Lisans geçerli."), true);
    }

    private static LisansDto Donustur(Lisans lisans, string mesaj) => new()
    {
        LisansId = lisans.LisansId,
        LisansKey = lisans.LisansKey,
        ExpirationDate = lisans.ExpirationDate,
        IsActive = lisans.IsActive,
        CreatedDate = lisans.CreatedDate,
        ResponseMessage = mesaj
    };

    public async Task<(bool Success, string Response)> LisansGuncelle()
    {
        using var context = Yeni();

        Lisans? lisans = await context.Lisanslar.FirstOrDefaultAsync();

        if (lisans == null)
        {
            return (false, "Lisans bulunamadı.");
        }

        lisans.ExpirationDate = DateTime.Now.AddDays(365);
        lisans.IsActive = true;

        await context.SaveChangesAsync();
        LisansStatus = true;

        return (true, "Lisans 365 gün olarak başarıyla güncellendi.");
    }

    public async Task<(bool Success, string Response)> AddLisans()
    {
        using var context = Yeni();

        if (!await context.Lisanslar.AnyAsync())
        {
            context.Lisanslar.Add(new Lisans
            {
                LisansKey = new Random().Next(1000, 9999).ToString(),
                ExpirationDate = DateTime.Now.AddDays(30),
                IsActive = true,
                CreatedDate = DateTime.Now
            });

            await context.SaveChangesAsync();
            LisansStatus = true;

            return (true, "Lisans başarıyla eklendi.");
        }

        Lisans? mevcut = await context.Lisanslar.AsNoTracking().FirstOrDefaultAsync();
        TimeSpan kalanSure = (mevcut?.ExpirationDate ?? DateTime.Now) - DateTime.Now;

        if (kalanSure <= TimeSpan.Zero)
        {
            return (false, "Lisans süresi dolmuş.");
        }

        // Lisans hâlâ geçerli: bu bir hata değil, "yapacak bir şey yok"
        // durumudur. true döndürülür ki kullanıcıya hata simgesiyle değil,
        // bilgi mesajı olarak gösterilsin.
        string formatli = $"{kalanSure.Days:D2}:{kalanSure.Hours:D2}:{kalanSure.Minutes:D2}";
        return (true, DilService.Cevir("Lisans kalan süre {0} mevcut.", formatli));
    }
}
