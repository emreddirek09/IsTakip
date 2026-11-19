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
        }, true); // Lisans geçerli
    }


    public async Task<bool> AddLisans()
    {
        var lisans = new Lisans
        {
            LisansKey = new Random().Next(1000, 9999).ToString(),
            ExpirationDate = DateTime.Now.AddDays(30),
            IsActive = true,
            CreatedDate = DateTime.Now
        };
        await _lisanslar.AddAsync(lisans);
        await _context.SaveChangesAsync();
        LisansStatus = true;
        return true;
    }

}
