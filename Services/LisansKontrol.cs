using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using Microsoft.EntityFrameworkCore;
namespace IsTakip.Services;

public class LisansKontrol
{
    private readonly IsTakipDbContext _context;
    private readonly DbSet<Lisans> _lisanslar;
    public static bool LisansStatus { get; private set; } = false;
    public LisansKontrol()
    {
        _context = DbContextFactory.Olustur();
        _lisanslar = _context.Lisanslar;
    }

    public async Task<(LisansDto? Lisans, bool Gecerli)> LisansGecerliMi()
    {
        try
        {
            var lisans = await _lisanslar.FirstOrDefaultAsync();
            if (lisans == null)
            {
                LisansStatus = false;
                return (null, false);
            }
            if (!lisans.IsActive)
            {
                LisansStatus = false;
                return (new LisansDto
                {
                    LisansId = lisans.LisansId,
                    LisansKey = lisans.LisansKey,
                    ExpirationDate = lisans.ExpirationDate,
                    IsActive = lisans.IsActive,
                    CreatedDate = lisans.CreatedDate,
                    ResponseMessage = "Lisans aktif değil."
                }, false);
            }
            if (DateTime.Now > lisans.ExpirationDate)
            {
                LisansStatus = false;
                return (new LisansDto
                {
                    LisansId = lisans.LisansId,
                    LisansKey = lisans.LisansKey,
                    ExpirationDate = lisans.ExpirationDate,
                    IsActive = lisans.IsActive,
                    CreatedDate = lisans.CreatedDate,
                    ResponseMessage = "Lisans süresi dolmuş. Lütfen lisansınızı yenileyin."
                }, false); // Lisans süresi dolmuşsa geçersiz sayılır
            }
            LisansStatus = true;
            return (new LisansDto
            {
                LisansId = lisans.LisansId,
                LisansKey = lisans.LisansKey,
                ExpirationDate = lisans.ExpirationDate,
                IsActive = lisans.IsActive,
                CreatedDate = lisans.CreatedDate,
                ResponseMessage = "Lisans geçerli."
            }, true); 
        }
        catch (Exception)
        {
            throw;
        } 

    }

    public async Task<(bool Success, string Response)> LisansGuncelle()
    {
        try
        {
            var lisans = await _lisanslar.FirstOrDefaultAsync();
            if (lisans == null)
            {
                return (false, "Lisans bulunamadı.");
            } 
            lisans.ExpirationDate = DateTime.Now.AddDays(365); 
            lisans.IsActive = true;
            _lisanslar.Update(lisans);
            await _context.SaveChangesAsync();
            LisansStatus = true;
            return (true, "Lisans 365 gün olarak başarıyla güncellendi.");
        }
        catch (Exception)
        {
            throw;
        } 
    }

    public async Task<(bool Success, string Response)> AddLisans()
    {
        try
        {
            var lisans = new Lisans
            {
                LisansKey = new Random().Next(1000, 9999).ToString(),
                ExpirationDate = DateTime.Now.AddDays(30),
                IsActive = true,
                CreatedDate = DateTime.Now
            };
            if (!_lisanslar.Any())
            {
                await _lisanslar.AddAsync(lisans);
                await _context.SaveChangesAsync();
                LisansStatus = true;

                return (true, "Lisans başarıyla eklendi.");
            }
            TimeSpan kalanSure = _lisanslar.FirstOrDefault()?.ExpirationDate - DateTime.Now ?? TimeSpan.Zero;

            if (kalanSure <= TimeSpan.Zero)
            {
                return (false, "Lisans süresi dolmuş.");
            }

            string formatli = $"{kalanSure.Days:D2}:{kalanSure.Hours:D2}:{kalanSure.Minutes:D2}";
            return (false, DilService.Cevir("Lisans kalan süre {0} mevcut.", formatli));
        }
        catch (Exception)
        {

            throw;
        } 

    }

}
