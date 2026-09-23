using IsTakip.DTO.Base;

namespace IsTakip.DTO
{
    public class GiderDto : BaseDto
    {
        public decimal Tutar { get; set; }
        public string? Aciklama { get; set; }
    }
}
