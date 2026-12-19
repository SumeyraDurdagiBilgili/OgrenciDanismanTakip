using System;
using System.Collections.Generic;

namespace OgrenciDanismanTakip.Models;

public partial class GeriBildirim
{
    public int GeriBildirimId { get; set; }

    public int TeslimId { get; set; }

    public int DanismanId { get; set; }

    public string Yorum { get; set; } = null!;

    public string Karar { get; set; } = null!;

    public DateTime? Tarih { get; set; }

    public virtual Danisman Danisman { get; set; } = null!;

    public virtual Teslim Teslim { get; set; } = null!;
}
