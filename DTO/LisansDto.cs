 

namespace IsTakip.DTO;

public class LisansDto
{
    public int LisansId { get; set; }
    public string LisansKey { get; set; } = string.Empty;
    public DateTime ExpirationDate { get; set; } = DateTime.Now.AddDays(365);
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string ResponseMessage { get; set; } = string.Empty;
}
