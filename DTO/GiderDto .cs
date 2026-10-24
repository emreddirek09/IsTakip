using IsTakip.DTO.Base;

namespace IsTakip.DTO
{
    public class GiderDto : BaseDto
    {
        public int GiderKategoriId { get; set; }
        public string GiderKategoriName { get; set; } = string.Empty;
        public int OdemeYöntemiId { get; set; }
        public string OdemeYöntemiName { get; set; } = string.Empty;
        public decimal Tutar { get; set; }
        public string? Aciklama { get; set; }
    }
}
