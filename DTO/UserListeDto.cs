namespace IsTakip.DTO;

/// <summary>Ayarlar ekranındaki kullanıcı listesi için özet satır.</summary>
public class UserListeDto
{
    public int Id { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string RoleName { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    /// <summary>Grid'de gösterilen okunabilir durum metni.</summary>
    public string DurumMetni => IsActive ? "Aktif" : "Pasif";
}
