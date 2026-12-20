using Microsoft.AspNetCore.Mvc;
using OgrenciDanismanTakip.Data;

namespace OgrenciDanismanTakip.Controllers;

public abstract class BaseController : Controller
{
    protected readonly Db _db;

    protected BaseController(Db db)
    {
        _db = db;
    }

    protected int Cid(string type) =>
        int.TryParse(User.FindFirst(type)?.Value, out var v) ? v : 0;
}
