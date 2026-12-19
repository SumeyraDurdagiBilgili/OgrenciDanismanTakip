using System;
using System.Collections.Generic;

namespace OgrenciDanismanTakip.Models;

public partial class ProjeGrubu
{
    public int GrupId { get; set; }

    public string GrupAdi { get; set; } = null!;

    public string ProjeBasligi { get; set; } = null!;

    public int DanismanId { get; set; }

    public DateTime? OlusturmaTarihi { get; set; }

    public virtual Danisman Danisman { get; set; } = null!;

    public virtual ICollection<GrupUyesi> GrupUyesis { get; set; } = new List<GrupUyesi>();

    public virtual ICollection<ProjeGorevi> ProjeGorevis { get; set; } = new List<ProjeGorevi>();

    public virtual ICollection<Randevu> Randevus { get; set; } = new List<Randevu>();

    public virtual ICollection<Teslim> Teslims { get; set; } = new List<Teslim>();
}
