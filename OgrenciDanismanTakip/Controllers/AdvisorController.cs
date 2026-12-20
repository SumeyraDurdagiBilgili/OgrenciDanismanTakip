using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OgrenciDanismanTakip.Data;

namespace OgrenciDanismanTakip.Controllers;

[Authorize(Roles = "Danisman")]
public class AdvisorController : BaseController
{
    public AdvisorController(Db db) : base(db) { }

    private int DanismanId => Cid("DanismanId");

    // ODTS-28 / ODTS-32: danışman yalnızca kendi gruplarını görür
    public IActionResult Index()
    {
        ViewBag.Gruplar = _db.Query(
            @"SELECT g.GrupID, g.GrupAdi, g.ProjeBasligi,
                (SELECT COUNT(*) FROM GrupUyesi u WHERE u.GrupID=g.GrupID) AS UyeSayisi,
                (SELECT COUNT(*) FROM ProjeGorevi t WHERE t.GrupID=g.GrupID) AS GorevSayisi,
                (SELECT COUNT(*) FROM ProjeGorevi t WHERE t.GrupID=g.GrupID AND t.Durum='Tamamlandi') AS Biten
              FROM ProjeGrubu g WHERE g.DanismanID=@d", ("@d", DanismanId));
        ViewBag.Uyeler = _db.Query(
            @"SELECT u.GrupID, o.AdSoyad, o.OgrenciNo, u.GrupRol
              FROM GrupUyesi u JOIN Ogrenci o ON o.OgrenciID=u.OgrenciID
              JOIN ProjeGrubu g ON g.GrupID=u.GrupID WHERE g.DanismanID=@d", ("@d", DanismanId));
        ViewBag.Bekleyen = Convert.ToInt32(_db.Scalar(
            @"SELECT COUNT(*) FROM Randevu r JOIN DanismanSlot s ON s.SlotID=r.SlotID
              WHERE s.DanismanID=@d AND r.Durum='Beklemede'", ("@d", DanismanId)));
        return View();
    }

    // ---------- Müsait saatler (ODTS-2) ----------
    public IActionResult Slotlar()
    {
        ViewBag.Slotlar = _db.Query(
            "SELECT SlotID, Tarih, BaslangicSaati, BitisSaati, DoluMu FROM DanismanSlot WHERE DanismanID=@d ORDER BY Tarih, BaslangicSaati",
            ("@d", DanismanId));
        return View();
    }

    [HttpPost]
    public IActionResult SlotEkle(DateTime tarih, TimeSpan baslangic, TimeSpan bitis)
    {
        if (bitis <= baslangic)
        {
            TempData["Hata"] = "Bitiş saati başlangıçtan sonra olmalı.";
            return RedirectToAction(nameof(Slotlar));
        }
        _db.Exec(
            "INSERT INTO DanismanSlot (DanismanID, Tarih, BaslangicSaati, BitisSaati, DoluMu) VALUES (@d,@t,@b,@e,0)",
            ("@d", DanismanId), ("@t", tarih.Date), ("@b", baslangic), ("@e", bitis));
        TempData["Mesaj"] = "Müsait saat eklendi.";
        return RedirectToAction(nameof(Slotlar));
    }

    // ---------- Randevu talepleri: onay / red / iptal (ODTS-4) ve görüşme notu (ODTS-5) ----------
    public IActionResult Randevular()
    {
        ViewBag.Randevular = _db.Query(
            @"SELECT r.RandevuID, r.Konu, r.Durum, r.TalepTarihi, r.GorusmeNotu,
                     g.GrupAdi, s.Tarih, s.BaslangicSaati, s.BitisSaati
              FROM Randevu r
              JOIN DanismanSlot s ON s.SlotID=r.SlotID
              JOIN ProjeGrubu g ON g.GrupID=r.GrupID
              WHERE s.DanismanID=@d ORDER BY r.TalepTarihi DESC", ("@d", DanismanId));
        return View();
    }

    [HttpPost]
    public IActionResult RandevuYanit(int id, string karar)
    {
        var r = _db.One(
            @"SELECT r.RandevuID, r.SlotID FROM Randevu r JOIN DanismanSlot s ON s.SlotID=r.SlotID
              WHERE r.RandevuID=@r AND s.DanismanID=@d", ("@r", id), ("@d", DanismanId));
        if (r == null) return RedirectToAction(nameof(Randevular));
        var slot = Convert.ToInt32(r["SlotID"]);

        if (karar == "Onayla")
        {
            _db.Exec("UPDATE Randevu SET Durum='Onaylandi' WHERE RandevuID=@r", ("@r", id));
            _db.Exec("UPDATE DanismanSlot SET DoluMu=1 WHERE SlotID=@s", ("@s", slot));
        }
        else if (karar == "Reddet")
        {
            _db.Exec("UPDATE Randevu SET Durum='Reddedildi' WHERE RandevuID=@r", ("@r", id));
        }
        else if (karar == "Iptal")
        {
            _db.Exec("UPDATE Randevu SET Durum='IptalEdildi' WHERE RandevuID=@r", ("@r", id));
            _db.Exec("UPDATE DanismanSlot SET DoluMu=0 WHERE SlotID=@s", ("@s", slot));
        }
        TempData["Mesaj"] = "Randevu güncellendi.";
        return RedirectToAction(nameof(Randevular));
    }

    [HttpPost]
    public IActionResult RandevuNot(int id, string not)
    {
        _db.Exec(
            @"UPDATE r SET r.GorusmeNotu=@n FROM Randevu r JOIN DanismanSlot s ON s.SlotID=r.SlotID
              WHERE r.RandevuID=@r AND s.DanismanID=@d", ("@n", not), ("@r", id), ("@d", DanismanId));
        TempData["Mesaj"] = "Görüşme notu kaydedildi.";
        return RedirectToAction(nameof(Randevular));
    }

    // ---------- Görev atama ve takip (ODTS-29, ODTS-31) ----------
    public IActionResult Gorevler()
    {
        ViewBag.Gruplar = _db.Query("SELECT GrupID, GrupAdi FROM ProjeGrubu WHERE DanismanID=@d", ("@d", DanismanId));
        ViewBag.Gorevler = _db.Query(
            @"SELECT t.GorevID, g.GrupAdi, t.Baslik, t.Aciklama, t.SonTeslimTarihi, t.Durum
              FROM ProjeGorevi t JOIN ProjeGrubu g ON g.GrupID=t.GrupID
              WHERE g.DanismanID=@d ORDER BY t.SonTeslimTarihi", ("@d", DanismanId));
        return View();
    }

    [HttpPost]
    public IActionResult GorevAta(int grupId, string baslik, string aciklama, DateTime sonTeslim)
    {
        var benim = Convert.ToInt32(_db.Scalar(
            "SELECT COUNT(*) FROM ProjeGrubu WHERE GrupID=@g AND DanismanID=@d", ("@g", grupId), ("@d", DanismanId)));
        if (benim == 0)
        {
            TempData["Hata"] = "Bu grup sizin sorumluluğunuzda değil.";
            return RedirectToAction(nameof(Gorevler));
        }
        if (string.IsNullOrWhiteSpace(baslik))
        {
            TempData["Hata"] = "Görev başlığı boş olamaz.";
            return RedirectToAction(nameof(Gorevler));
        }
        if (sonTeslim < DateTime.Now)
        {
            TempData["Hata"] = "Son teslim tarihi geçmişte olamaz.";
            return RedirectToAction(nameof(Gorevler));
        }
        _db.Exec(
            @"INSERT INTO ProjeGorevi (GrupID, DanismanID, Baslik, Aciklama, SonTeslimTarihi, Durum)
              VALUES (@g,@d,@b,@a,@s,'Atandi')",
            ("@g", grupId), ("@d", DanismanId), ("@b", baslik.Trim()), ("@a", aciklama), ("@s", sonTeslim));
        TempData["Mesaj"] = "Görev atandı.";
        return RedirectToAction(nameof(Gorevler));
    }

    // ---------- Teslim değerlendirme (ODTS-7) ----------
    public IActionResult Teslimler()
    {
        ViewBag.Teslimler = _db.Query(
            @"SELECT x.TeslimID, x.GorevID, t.Baslik, g.GrupAdi, x.DosyaYolu, x.VersiyonNo, x.TeslimTarihi, x.GecTeslimMi, x.Durum
              FROM Teslim x JOIN ProjeGorevi t ON t.GorevID=x.GorevID JOIN ProjeGrubu g ON g.GrupID=x.GrupID
              WHERE g.DanismanID=@d ORDER BY g.GrupAdi, x.GorevID, x.VersiyonNo DESC", ("@d", DanismanId));
        ViewBag.GeriBildirimler = _db.Query(
            @"SELECT f.TeslimID, f.Yorum, f.Karar, f.Tarih
              FROM GeriBildirim f JOIN Teslim x ON x.TeslimID=f.TeslimID JOIN ProjeGrubu g ON g.GrupID=x.GrupID
              WHERE g.DanismanID=@d ORDER BY f.Tarih DESC", ("@d", DanismanId));
        return View();
    }

    [HttpPost]
    public IActionResult Degerlendir(int teslimId, string karar, string? yorum)
    {
        var x = _db.One(
            @"SELECT x.TeslimID, x.GorevID FROM Teslim x JOIN ProjeGrubu g ON g.GrupID=x.GrupID
              WHERE x.TeslimID=@t AND g.DanismanID=@d", ("@t", teslimId), ("@d", DanismanId));
        if (x == null) return RedirectToAction(nameof(Teslimler));
        var onay = karar == "Onayla";
        if (!onay && string.IsNullOrWhiteSpace(yorum))
        {
            TempData["Hata"] = "Düzeltme isteği için açıklama yazmalısınız.";
            return RedirectToAction(nameof(Teslimler));
        }
        var kararMetni = onay ? "Onaylandi" : "DuzeltmeIstendi";
        _db.Exec(
            "INSERT INTO GeriBildirim (TeslimID, DanismanID, Yorum, Karar, Tarih) VALUES (@t,@d,@y,@k,GETDATE())",
            ("@t", teslimId), ("@d", DanismanId), ("@y", yorum ?? ""), ("@k", kararMetni));
        _db.Exec("UPDATE Teslim SET Durum=@k WHERE TeslimID=@t", ("@k", kararMetni), ("@t", teslimId));
        _db.Exec("UPDATE ProjeGorevi SET Durum=@k WHERE GorevID=@g",
            ("@k", onay ? "Tamamlandi" : "DuzeltmeIstendi"), ("@g", Convert.ToInt32(x["GorevID"])));
        TempData["Mesaj"] = onay ? "Teslim onaylandı." : "Düzeltme isteği gönderildi.";
        return RedirectToAction(nameof(Teslimler));
    }
}
