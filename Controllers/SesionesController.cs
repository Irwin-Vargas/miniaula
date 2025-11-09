using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniAula.Web.Models;

namespace MiniAula.Web.Controllers
{
    public class SesionesController(AppDbContext db) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var items = await db.Sessions
                .Include(s => s.Course)
                .OrderByDescending(s => s.Id)
                .ToListAsync();
            return View(items);
        }

        public IActionResult Crear() => View();

        [HttpPost]
        public async Task<IActionResult> Crear(Session s)
{
    if (!ModelState.IsValid) return View(s);


    s.FechaInicio = ToUtc(s.FechaInicio);
    s.FechaFin    = ToUtc(s.FechaFin);


    if (s.FechaFin <= s.FechaInicio)
    {
        ModelState.AddModelError(string.Empty, "La fecha fin debe ser mayor que la fecha inicio.");
        return View(s);
    }

    db.Sessions.Add(s);
    await db.SaveChangesAsync();
    return RedirectToAction(nameof(Index));
}

private static DateTime ToUtc(DateTime dt)
{

    if (dt.Kind == DateTimeKind.Unspecified)
        return DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime();
    if (dt.Kind == DateTimeKind.Local)
        return dt.ToUniversalTime();
    return dt; 
}

        [HttpPost]
        public async Task<IActionResult> GenerarCodigo(int id)
        {
            var s = await db.Sessions.FindAsync(id);
            if (s is null) return NotFound();

            s.Codigo6 = Random.Shared.Next(100000, 999999).ToString();
            s.CodigoExpiraEn = DateTime.UtcNow.AddMinutes(15);
            await db.SaveChangesAsync();
            TempData["ok"] = $"Código generado: {s.Codigo6} (expira {s.CodigoExpiraEn:HH:mm} UTC)";
            return RedirectToAction(nameof(Index));
        }
    }
}
