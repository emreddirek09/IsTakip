

using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Services;

public class ParametreService
{
    private readonly IsTakipDbContext _context;
    private readonly DbSet<AracTipi> _aracTipleri;
    private readonly DbSet<OdemeTipi> _odemeTipleri;
     
    public ParametreService()
    {
        _context = new IsTakipDbContext();

        _aracTipleri = _context.AracTipleri;
        _odemeTipleri = _context.OdemeTipleri;
    }   
    public async Task<List<AracTipiDto>> GetAllAracTipleri()
    {

        return await _aracTipleri.Select(at => new AracTipiDto
        {
            Id = at.AracTipiId,
            AracTipiName = at.AracTipiName
        }).ToListAsync  ();
    }

    public async Task<List<OdemeTipiDto>> GetAllOdemeTipleri()
    {
        return await _odemeTipleri.Select(ot => new OdemeTipiDto
        {
            Id = ot.OdemeTipiId,
            OdemeTipiName = ot.OdemeTipiName
        }).ToListAsync();
    }
}
