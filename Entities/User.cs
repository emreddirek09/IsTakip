namespace IsTakip.Entities;

public class User
{
    public int UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public ICollection<UserRole> UserRoles { get; set; }
        = new List<UserRole>();
    public ICollection<Gider> Giderler { get; set; }
        = new List<Gider>();
    public ICollection<Gelir> Gelirler { get; set; }
        = new List<Gelir>();
}