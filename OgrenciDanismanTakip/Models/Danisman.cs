using System;
using System.Collections.Generic;

namespace OgrenciDanismanTakip.Models;

public partial class Danisman
{
    public int DanismanId { get; set; }

    public int KullaniciId { get; set; }

    public string Unvan { get; set; } = null!;

    public string AdSoyad { get; set; } = null!;

    public string? OfisNo { get; set; }

    public virtual ICollection<DanismanSlot> DanismanSlots { get; set; } = new List<DanismanSlot>();

    public virtual ICollection<GeriBildirim> GeriBildirims { get; set; } = new List<GeriBildirim>();

    public virtual Kullanici Kullanici { get; set; } = null!;

    public virtual ICollection<ProjeGorevi> ProjeGorevis { get; set; } = new List<ProjeGorevi>();

    public virtual ICollection<ProjeGrubu> ProjeGrubus { get; set; } = new List<ProjeGrubu>();
}
