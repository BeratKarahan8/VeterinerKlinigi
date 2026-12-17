using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;

namespace VeterinerKlinik.ViewComponents;

// Layout'taki aşı uyarısı. Veriyi kendi çeker; sayfa controller'ı buna karışmaz.
public class YaklasanAsiViewComponent : ViewComponent
{
    private readonly UygulamaDbContext _db;

    public YaklasanAsiViewComponent(UygulamaDbContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (User.Identity?.IsAuthenticated != true)
            return Content(string.Empty);

        var id = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var sinir = bugun.AddDays(30);

        var liste = await _db.AsiKayitlari
            .Include(a => a.Hayvan)
            .Where(a => a.Hayvan!.SahipId == id
                        && a.SonrakiDozTarihi != null
                        && a.SonrakiDozTarihi >= bugun
                        && a.SonrakiDozTarihi <= sinir)
            .OrderBy(a => a.SonrakiDozTarihi)
            .Take(5)
            .ToListAsync();

        if (liste.Count == 0)
            return Content(string.Empty);

        return View(liste);
    }
}
