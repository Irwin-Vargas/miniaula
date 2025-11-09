using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniAula.Web.Models;

namespace MiniAula.Web.Controllers
{
    [Authorize]
    public class CursosController(AppDbContext db) : Controller
    {
        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        private string CurrentRole =>
            User.FindFirstValue(ClaimTypes.Role) ?? "";


        public async Task<IActionResult> Index()
        {
            IQueryable<Course> query = db.Courses.Include(c => c.Docente);

            var role = CurrentRole;
            var userId = CurrentUserId;

            if (role == "docente" && userId.HasValue)
            {

                query = query.Where(c => c.DocenteId == userId.Value);
            }
            else if (role == "estudiante" && userId.HasValue)
            {

                query = query.Where(c =>
                    db.Enrollments.Any(e => e.CourseId == c.Id && e.UserId == userId.Value));
            }
            else if (role == "admin")
            {

            }

            var cursos = await query.ToListAsync();
            return View(cursos);
        }

        [Authorize(Roles = "admin,docente")]
        public IActionResult Crear() => View();

        [HttpPost]
        [Authorize(Roles = "admin,docente")]
        public async Task<IActionResult> Crear(Course c)
        {
            if (!ModelState.IsValid) return View(c);


            if (CurrentRole == "docente" && CurrentUserId.HasValue)
            {
                c.DocenteId = CurrentUserId;
            }

            db.Courses.Add(c);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
