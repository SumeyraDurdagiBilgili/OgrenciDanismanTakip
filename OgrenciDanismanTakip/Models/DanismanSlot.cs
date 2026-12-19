using System;
using System.Collections.Generic;

namespace OgrenciDanismanTakip.Models;

public partial class DanismanSlot
{
    public int SlotId { get; set; }

    public int DanismanId { get; set; }

    public DateOnly Tarih { get; set; }

    public TimeOnly BaslangicSaati { get; set; }

    public TimeOnly BitisSaati { get; set; }

    public bool DoluMu { get; set; }

    public virtual Danisman Danisman { get; set; } = null!;

    public virtual ICollection<Randevu> Randevus { get; set; } = new List<Randevu>();
}
