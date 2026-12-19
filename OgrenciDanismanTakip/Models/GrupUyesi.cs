using System;
using System.Collections.Generic;

namespace OgrenciDanismanTakip.Models;

public partial class GrupUyesi
{
    public int UyeId { get; set; }

    public int GrupId { get; set; }

    public int OgrenciId { get; set; }

    public string? GrupRol { get; set; }

    public virtual ProjeGrubu Grup { get; set; } = null!;

    public virtual Ogrenci Ogrenci { get; set; } = null!;
}
