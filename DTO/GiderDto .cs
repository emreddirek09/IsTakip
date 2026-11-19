using IsTakip.DTO.Base;

namespace IsTakip.DTO
{
    public class GiderDto : BaseDto
    {
        public int? GiderKategoriId { get; set; } = null;
        public string GiderKategoriName { get; set; } = string.Empty;
        public int? OdemeYöntemiId { get; set; } = null;
        public string OdemeYöntemiName { get; set; } = string.Empty;
        public decimal Tutar { get; set; }
        public string? Aciklama { get; set; }
        public int sayfaNumarasi { get; set; } = 1;
        public int sayfaBasinaKayit { get; set; } = 10;
        public int UserId { get; set; } = 0;
    }
}
