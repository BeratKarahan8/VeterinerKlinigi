using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.Controllers;

[Authorize(Roles = Roller.Admin)]
public class YonetimController : Controller
{
    private readonly UygulamaDbContext _db;
    private readonly UserManager<Kullanici> _kullanicilar;

    public YonetimController(UygulamaDbContext db, UserManager<Kullanici> kullanicilar)
    {
        _db = db;
        _kullanicilar = kullanicilar;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Yönetim";
        ViewBag.Klinik = await _db.Klinikler.CountAsync();
        ViewBag.Hizmet = await _db.Hizmetler.CountAsync();
        ViewBag.Hekim = await _db.Hekimler.CountAsync();
        ViewBag.Hayvan = await _db.Hayvanlar.CountAsync();
        ViewBag.Randevu = await _db.Randevular.CountAsync();

        var kullanicilar = await _kullanicilar.Users.OrderBy(k => k.Email).ToListAsync();
        var satirlar = new List<KullaniciSatiri>();
        foreach (var k in kullanicilar)
        {
            var roller = await _kullanicilar.GetRolesAsync(k);
            satirlar.Add(new KullaniciSatiri
            {
                AdSoyad = k.AdSoyad,
                Eposta = k.Email ?? "",
                Rol = string.Join(", ", roller),
                McpAnahtari = k.McpAnahtari ?? ""
            });
        }

        return View(satirlar);
    }

    public class KullaniciSatiri
    {
        public string AdSoyad { get; set; } = "";
        public string Eposta { get; set; } = "";
        public string Rol { get; set; } = "";
        public string McpAnahtari { get; set; } = "";
    }
}
