

namespace IsTakip.DTO;

public class GiderKategoriDto
{
    public int Id { get; set; }
    public string GiderKategoriName { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public string DurumMetni => IsActive ? "Aktif" : "Pasif";
}
