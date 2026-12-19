using System;
using System.Collections.Generic;

namespace OgrenciDanismanTakip.Models;

public partial class Kullanici
{
    public int KullaniciId { get; set; }

    public string Eposta { get; set; } = null!;

    public string SifreHash { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public DateTime? OlusturmaTarihi { get; set; }

    public virtual Danisman? Danisman { get; set; }

    public virtual Ogrenci? Ogrenci { get; set; }
}
