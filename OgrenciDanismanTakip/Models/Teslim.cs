using System;
using System.Collections.Generic;

namespace OgrenciDanismanTakip.Models;

public partial class Teslim
{
    public int TeslimId { get; set; }

    public int GorevId { get; set; }

    public int GrupId { get; set; }

    public string DosyaYolu { get; set; } = null!;

    public int VersiyonNo { get; set; }

    public DateTime? TeslimTarihi { get; set; }

    public bool GecTeslimMi { get; set; }

    public string Durum { get; set; } = null!;

    public virtual ICollection<GeriBildirim> GeriBildirims { get; set; } = new List<GeriBildirim>();

    public virtual ProjeGorevi Gorev { get; set; } = null!;

    public virtual ProjeGrubu Grup { get; set; } = null!;
}
