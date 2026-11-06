namespace IsTakip.DTO;

public class GelirKategoriDto
{
    public int Id { get; set; }

    public string GelirKategoriName { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public string DurumMetni => IsActive ? "Aktif" : "Pasif";
}
