using System;
using System.Collections.Generic;

namespace OgrenciDanismanTakip.Models;

public partial class Ogrenci
{
    public int OgrenciId { get; set; }

    public int KullaniciId { get; set; }

    public string OgrenciNo { get; set; } = null!;

    public string AdSoyad { get; set; } = null!;

    public string? Bolum { get; set; }

    public virtual GrupUyesi? GrupUyesi { get; set; }

    public virtual Kullanici Kullanici { get; set; } = null!;
}
