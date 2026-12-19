using System;
using System.Collections.Generic;

namespace OgrenciDanismanTakip.Models;

public partial class ProjeGorevi
{
    public int GorevId { get; set; }

    public int GrupId { get; set; }

    public int DanismanId { get; set; }

    public string Baslik { get; set; } = null!;

    public string Aciklama { get; set; } = null!;

    public DateTime SonTeslimTarihi { get; set; }

    public string Durum { get; set; } = null!;

    public virtual Danisman Danisman { get; set; } = null!;

    public virtual ProjeGrubu Grup { get; set; } = null!;

    public virtual ICollection<Teslim> Teslims { get; set; } = new List<Teslim>();
}
