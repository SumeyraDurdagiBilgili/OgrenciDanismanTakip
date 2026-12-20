using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OgrenciDanismanTakip.Models;

namespace OgrenciDanismanTakip.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.IsInRole("Ogrenci")) return RedirectToAction("Index", "Student");
        if (User.IsInRole("Danisman")) return RedirectToAction("Index", "Advisor");
        if (User.Identity?.IsAuthenticated == true) return View();
        return RedirectToAction("Login", "Account");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
