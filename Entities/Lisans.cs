using System;
using System.Collections.Generic;
using System.Text;

namespace IsTakip.Entities;

public class Lisans
{
    public int LisansId { get; set; }
    public string LisansKey { get; set; } = string.Empty;
    public DateTime ExpirationDate { get; set; } = DateTime.Now.AddDays(365);
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
}
