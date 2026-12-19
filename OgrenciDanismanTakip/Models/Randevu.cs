using System;
using System.Collections.Generic;

namespace OgrenciDanismanTakip.Models;

public partial class Randevu
{
    public int RandevuId { get; set; }

    public int GrupId { get; set; }

    public int SlotId { get; set; }

    public string Konu { get; set; } = null!;

    public string Durum { get; set; } = null!;

    public DateTime? TalepTarihi { get; set; }

    public virtual ProjeGrubu Grup { get; set; } = null!;

    public virtual DanismanSlot Slot { get; set; } = null!;
}
