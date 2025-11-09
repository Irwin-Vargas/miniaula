using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniAula.Web.Models;

namespace MiniAula.Web.Controllers
{
    [Authorize]
    public class TareasController(AppDbContext db) : Controller
    {
        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        private string CurrentRole =>
            User.FindFirstValue(ClaimTypes.Role) ?? "";


        public async Task<IActionResult> Index(int? courseId = null)
        {
            var role = CurrentRole;
            var userId = CurrentUserId;

            IQueryable<Assignment> query = db.Assignments
                .Include(a => a.Course);

            if (courseId.HasValue)
                query = query.Where(a => a.CourseId == courseId.Value);

            if (role == "docente" && userId.HasValue)
            {

                query = query.Where(a => a.Course!.DocenteId == userId.Value);
            }
            else if (role == "estudiante" && userId.HasValue)
            {
     
                query = query.Where(a =>
                    db.Enrollments.Any(e => e.CourseId == a.CourseId && e.UserId == userId.Value));
            }

            var tareas = await query
                .OrderByDescending(a => a.FechaEntrega)
                .ToListAsync();

            if (role == "estudiante" && userId.HasValue)
            {
                var entregadas = await db.Submissions
                    .Where(s => s.UserId == userId.Value)
                    .Select(s => s.AssignmentId)
                    .Distinct()
                    .ToListAsync();

                ViewBag.Entregadas = new HashSet<int>(entregadas);
            }
            else
            {
                ViewBag.Entregadas = new HashSet<int>();
            }

            return View(tareas);
        }

        [Authorize(Roles = "admin,docente")]
        public IActionResult Crear() => View();

        [HttpPost]
        [Authorize(Roles = "admin,docente")]
        public async Task<IActionResult> Crear(Assignment a)
        {
            if (!ModelState.IsValid) return View(a);

            a.FechaEntrega = NormalizeToUtc(a.FechaEntrega);

            db.Assignments.Add(a);
            await db.SaveChangesAsync();
            TempData["ok"] = "Tarea creada";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Entregar(int id)
        {
            var userId = CurrentUserId;
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            var tarea = await db.Assignments
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (tarea == null) return NotFound();

            var entrega = await db.Submissions
                .FirstOrDefaultAsync(s => s.AssignmentId == id && s.UserId == userId.Value);

            ViewBag.Tarea = tarea;
            return View(entrega ?? new Submission { AssignmentId = id });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Entregar(int id, string contenido)
        {
            var userId = CurrentUserId;
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(contenido))
            {
                TempData["error"] = "Debes escribir la respuesta o el enlace de tu entrega.";
                return RedirectToAction(nameof(Entregar), new { id });
            }

            var tarea = await db.Assignments.FindAsync(id);
            if (tarea == null) return NotFound();

            var entrega = await db.Submissions
                .FirstOrDefaultAsync(s => s.AssignmentId == id && s.UserId == userId.Value);

            if (entrega == null)
            {
                entrega = new Submission
                {
                    AssignmentId = id,
                    UserId = userId.Value,
                    Contenido = contenido,
                    EnviadoEn = DateTime.UtcNow
                };
                db.Submissions.Add(entrega);
            }
            else
            {
                entrega.Contenido = contenido;
                entrega.EnviadoEn = DateTime.UtcNow;
            }

            await db.SaveChangesAsync();
            TempData["ok"] = "Tarea enviada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        private static DateTime NormalizeToUtc(DateTime dt)
        {
            if (dt.Kind == DateTimeKind.Unspecified)
                return DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime();
            if (dt.Kind == DateTimeKind.Local)
                return dt.ToUniversalTime();
            return dt; 
        }
    }
}
