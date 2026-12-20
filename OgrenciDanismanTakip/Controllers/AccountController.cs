using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using OgrenciDanismanTakip.Data;

namespace OgrenciDanismanTakip.Controllers;

public class AccountController : BaseController
{
    public AccountController(Db db) : base(db) { }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string eposta, string sifre)
    {
        var u = _db.One(
            "SELECT KullaniciID, Eposta, Rol FROM Kullanici WHERE Eposta=@e AND SifreHash=@s",
            ("@e", eposta?.Trim()), ("@s", sifre));
        if (u == null)
        {
            ViewBag.Hata = "E-posta veya şifre hatalı.";
            return View();
        }

        var kid = Convert.ToInt32(u["KullaniciID"]);
        var rol = (string)u["Rol"]!;
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, kid.ToString()),
            new(ClaimTypes.Name, (string)u["Eposta"]!),
            new(ClaimTypes.Role, rol)
        };

        if (rol == "Danisman")
        {
            var d = _db.One("SELECT DanismanID, AdSoyad FROM Danisman WHERE KullaniciID=@k", ("@k", kid));
            if (d != null)
            {
                claims.Add(new Claim("DanismanId", Convert.ToInt32(d["DanismanID"]).ToString()));
                claims.Add(new Claim("Ad", (string)d["AdSoyad"]!));
            }
        }
        else if (rol == "Ogrenci")
        {
            var o = _db.One("SELECT OgrenciID, AdSoyad FROM Ogrenci WHERE KullaniciID=@k", ("@k", kid));
            if (o != null)
            {
                claims.Add(new Claim("OgrenciId", Convert.ToInt32(o["OgrenciID"]).ToString()));
                claims.Add(new Claim("Ad", (string)o["AdSoyad"]!));
            }
        }

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));

        return rol switch
        {
            "Danisman" => RedirectToAction("Index", "Advisor"),
            "Ogrenci" => RedirectToAction("Index", "Student"),
            _ => RedirectToAction("Index", "Home")
        };
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
}
