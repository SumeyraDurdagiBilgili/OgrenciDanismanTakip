using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OgrenciDanismanTakip.Data;

namespace OgrenciDanismanTakip.Controllers;

[Authorize(Roles = "Ogrenci")]
public class StudentController : BaseController
{
    private readonly IWebHostEnvironment _env;

    public StudentController(Db db, IWebHostEnvironment env) : base(db)
    {
        _env = env;
    }

    private int OgrenciId => Cid("OgrenciId");

    private int? GrupId()
    {
        var v = _db.Scalar("SELECT TOP 1 GrupID FROM GrupUyesi WHERE OgrenciID=@o", ("@o", OgrenciId));
        return v == null ? null : Convert.ToInt32(v);
    }

    // ODTS-26: bir gruba en fazla 2 öğrenci eklenebilir
    private bool UyeEkle(int grupId, int ogrenciId, string rol)
    {
        var sayi = Convert.ToInt32(_db.Scalar("SELECT COUNT(*) FROM GrupUyesi WHERE GrupID=@g", ("@g", grupId)));
        if (sayi >= 2) return false;
        _db.Exec("INSERT INTO GrupUyesi (GrupID, OgrenciID, GrupRol) VALUES (@g,@o,@r)",
            ("@g", grupId), ("@o", ogrenciId), ("@r", rol));
        return true;
    }

    public IActionResult Index()
    {
        var g = GrupId();
        if (g == null) return RedirectToAction(nameof(GrupOlustur));
        ViewBag.Grup = _db.One(
            @"SELECT g.GrupID, g.GrupAdi, g.ProjeBasligi, d.AdSoyad AS Danisman, d.Unvan, d.OfisNo
              FROM ProjeGrubu g LEFT JOIN Danisman d ON d.DanismanID = g.DanismanID
              WHERE g.GrupID=@g", ("@g", g));
        ViewBag.Uyeler = _db.Query(
            @"SELECT o.AdSoyad, o.OgrenciNo, u.GrupRol
              FROM GrupUyesi u JOIN Ogrenci o ON o.OgrenciID = u.OgrenciID
              WHERE u.GrupID=@g", ("@g", g));
        return View();
    }

    // ---------- Grup oluşturma + danışman seçimi (ODTS-26, ODTS-28) ----------
    private IActionResult GrupForm()
    {
        ViewBag.Danismanlar = _db.Query("SELECT DanismanID, Unvan, AdSoyad FROM Danisman ORDER BY AdSoyad");
        return View("GrupOlustur");
    }

    [HttpGet]
    public IActionResult GrupOlustur()
    {
        if (GrupId() != null) return RedirectToAction(nameof(Index));
        return GrupForm();
    }

    [HttpPost]
    public IActionResult GrupOlustur(string grupAdi, string projeBasligi, int danismanId, string? arkadasNo)
    {
        if (GrupId() != null) return RedirectToAction(nameof(Index));
        if (string.IsNullOrWhiteSpace(grupAdi) || string.IsNullOrWhiteSpace(projeBasligi))
        {
            ViewBag.Hata = "Grup adı ve proje başlığı boş olamaz.";
            return GrupForm();
        }

        int? arkadasId = null;
        if (!string.IsNullOrWhiteSpace(arkadasNo))
        {
            var a = _db.One("SELECT OgrenciID FROM Ogrenci WHERE OgrenciNo=@n", ("@n", arkadasNo.Trim()));
            if (a == null)
            {
                ViewBag.Hata = "Bu öğrenci numarası bulunamadı.";
                return GrupForm();
            }
            arkadasId = Convert.ToInt32(a["OgrenciID"]);
            if (arkadasId == OgrenciId)
            {
                ViewBag.Hata = "Kendinizi arkadaş olarak ekleyemezsiniz.";
                return GrupForm();
            }
            var varMi = Convert.ToInt32(_db.Scalar("SELECT COUNT(*) FROM GrupUyesi WHERE OgrenciID=@o", ("@o", arkadasId)));
            if (varMi > 0)
            {
                ViewBag.Hata = "Bu öğrenci zaten başka bir grupta.";
                return GrupForm();
            }
        }

        var gid = Convert.ToInt32(_db.Scalar(
            @"INSERT INTO ProjeGrubu (GrupAdi, ProjeBasligi, DanismanID, OlusturmaTarihi)
              OUTPUT INSERTED.GrupID VALUES (@a,@p,@d,GETDATE())",
            ("@a", grupAdi.Trim()), ("@p", projeBasligi.Trim()), ("@d", danismanId)));
        UyeEkle(gid, OgrenciId, "Lider");
        if (arkadasId != null) UyeEkle(gid, arkadasId.Value, "Uye");

        TempData["Mesaj"] = "Grup oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- Randevu (ODTS-3) ----------
    public IActionResult Randevu()
    {
        var g = GrupId();
        if (g == null) return RedirectToAction(nameof(GrupOlustur));
        ViewBag.Slotlar = _db.Query(
            @"SELECT s.SlotID, s.Tarih, s.BaslangicSaati, s.BitisSaati
              FROM DanismanSlot s JOIN ProjeGrubu g ON g.DanismanID = s.DanismanID
              WHERE g.GrupID=@g AND s.DoluMu=0
                AND NOT EXISTS (SELECT 1 FROM Randevu r WHERE r.SlotID=s.SlotID AND r.Durum IN ('Beklemede','Onaylandi'))
              ORDER BY s.Tarih, s.BaslangicSaati", ("@g", g));
        ViewBag.Randevular = _db.Query(
            @"SELECT r.RandevuID, r.Konu, r.Durum, r.TalepTarihi, r.GorusmeNotu, s.Tarih, s.BaslangicSaati, s.BitisSaati
              FROM Randevu r JOIN DanismanSlot s ON s.SlotID = r.SlotID
              WHERE r.GrupID=@g ORDER BY r.TalepTarihi DESC", ("@g", g));
        return View();
    }

    [HttpPost]
    public IActionResult RandevuTalep(int slotId, string konu)
    {
        var g = GrupId();
        if (g == null) return RedirectToAction(nameof(GrupOlustur));
        if (string.IsNullOrWhiteSpace(konu))
        {
            TempData["Hata"] = "Görüşme konusu boş olamaz.";
            return RedirectToAction(nameof(Randevu));
        }
        var uygun = Convert.ToInt32(_db.Scalar(
            @"SELECT COUNT(*) FROM DanismanSlot s JOIN ProjeGrubu g ON g.DanismanID = s.DanismanID
              WHERE s.SlotID=@s AND g.GrupID=@g AND s.DoluMu=0
                AND NOT EXISTS (SELECT 1 FROM Randevu r WHERE r.SlotID=s.SlotID AND r.Durum IN ('Beklemede','Onaylandi'))",
            ("@s", slotId), ("@g", g)));
        if (uygun == 0)
        {
            TempData["Hata"] = "Bu saat dolu ya da danışmanınıza ait değil.";
            return RedirectToAction(nameof(Randevu));
        }
        _db.Exec(
            "INSERT INTO Randevu (GrupID, SlotID, Konu, Durum, TalepTarihi) VALUES (@g,@s,@k,'Beklemede',GETDATE())",
            ("@g", g), ("@s", slotId), ("@k", konu.Trim()));
        TempData["Mesaj"] = "Randevu talebiniz danışmana iletildi.";
        return RedirectToAction(nameof(Randevu));
    }

    // ---------- Görevler ve teslim (ODTS-30, ODTS-6) ----------
    public IActionResult Gorevler()
    {
        var g = GrupId();
        if (g == null) return RedirectToAction(nameof(GrupOlustur));
        ViewBag.Gorevler = _db.Query(
            @"SELECT t.GorevID, t.Baslik, t.Aciklama, t.SonTeslimTarihi, t.Durum
              FROM ProjeGorevi t WHERE t.GrupID=@g ORDER BY t.SonTeslimTarihi", ("@g", g));
        ViewBag.Teslimler = _db.Query(
            @"SELECT x.TeslimID, x.GorevID, x.DosyaYolu, x.VersiyonNo, x.TeslimTarihi, x.GecTeslimMi, x.Durum,
                (SELECT TOP 1 f.Yorum FROM GeriBildirim f WHERE f.TeslimID=x.TeslimID ORDER BY f.Tarih DESC) AS Yorum,
                (SELECT TOP 1 f.Karar FROM GeriBildirim f WHERE f.TeslimID=x.TeslimID ORDER BY f.Tarih DESC) AS Karar
              FROM Teslim x WHERE x.GrupID=@g ORDER BY x.GorevID, x.VersiyonNo DESC", ("@g", g));
        return View();
    }

    [HttpPost]
    public IActionResult GorevDurum(int gorevId, string durum)
    {
        var g = GrupId();
        if (g == null || (durum != "Atandi" && durum != "DevamEdiyor"))
            return RedirectToAction(nameof(Gorevler));
        _db.Exec("UPDATE ProjeGorevi SET Durum=@d WHERE GorevID=@t AND GrupID=@g",
            ("@d", durum), ("@t", gorevId), ("@g", g));
        TempData["Mesaj"] = "Görev durumu güncellendi.";
        return RedirectToAction(nameof(Gorevler));
    }

    [HttpPost]
    public IActionResult TeslimYukle(int gorevId, IFormFile? dosya)
    {
        var g = GrupId();
        if (g == null) return RedirectToAction(nameof(GrupOlustur));

        var gorev = _db.One("SELECT GorevID, SonTeslimTarihi FROM ProjeGorevi WHERE GorevID=@t AND GrupID=@g",
            ("@t", gorevId), ("@g", g));
        if (gorev == null || dosya == null || dosya.Length == 0)
        {
            TempData["Hata"] = "Görev bulunamadı ya da dosya seçilmedi.";
            return RedirectToAction(nameof(Gorevler));
        }

        var son = _db.One(
            "SELECT TOP 1 Durum, VersiyonNo FROM Teslim WHERE GorevID=@t AND GrupID=@g ORDER BY VersiyonNo DESC",
            ("@t", gorevId), ("@g", g));
        if (son != null && (string?)son["Durum"] == "Onaylandi")
        {
            TempData["Hata"] = "Onaylanmış teslim değiştirilemez.";
            return RedirectToAction(nameof(Gorevler));
        }

        int ver = son == null ? 1 : Convert.ToInt32(son["VersiyonNo"]) + 1;
        var klasor = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(klasor);
        var ad = $"grup{g}_gorev{gorevId}_v{ver}_{Path.GetFileName(dosya.FileName)}";
        using (var fs = new FileStream(Path.Combine(klasor, ad), FileMode.Create))
            dosya.CopyTo(fs);

        bool gec = gorev["SonTeslimTarihi"] is DateTime sonTarih && DateTime.Now > sonTarih;
        _db.Exec(
            @"INSERT INTO Teslim (GorevID, GrupID, DosyaYolu, VersiyonNo, TeslimTarihi, GecTeslimMi, Durum)
              VALUES (@t,@g,@y,@v,GETDATE(),@gec,'Beklemede')",
            ("@t", gorevId), ("@g", g), ("@y", "/uploads/" + ad), ("@v", ver), ("@gec", gec));
        _db.Exec("UPDATE ProjeGorevi SET Durum='TeslimEdildi' WHERE GorevID=@t", ("@t", gorevId));

        TempData["Mesaj"] = gec ? $"Teslim yüklendi (versiyon {ver}), geç teslim olarak işaretlendi."
                                : $"Teslim yüklendi (versiyon {ver}).";
        return RedirectToAction(nameof(Gorevler));
    }
}
