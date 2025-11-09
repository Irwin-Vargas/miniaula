using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniAula.Web.Models;

namespace MiniAula.Web.Controllers
{
    [Authorize(Roles = "admin,docente")]
    public class MatriculasController(AppDbContext db) : Controller
    {

        public async Task<IActionResult> Index(int courseId)
        {
            var curso = await db.Courses
                .Include(c => c.Docente)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (curso == null) return NotFound();

            var matriculas = await db.Enrollments
                .Where(e => e.CourseId == courseId)
                .Include(e => e.User)
                .ToListAsync();

            ViewBag.Curso = curso;
            return View(matriculas);
        }


        public async Task<IActionResult> Agregar(int courseId)
        {
            var curso = await db.Courses
                .Include(c => c.Docente)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (curso == null) return NotFound();

  
            var alumnosMatriculadosIds = await db.Enrollments
                .Where(e => e.CourseId == courseId)
                .Select(e => e.UserId)
                .ToListAsync();

            var alumnosDisponibles = await db.Users
                .Where(u => u.Rol == "estudiante" && !alumnosMatriculadosIds.Contains(u.Id))
                .OrderBy(u => u.Nombre)
                .ToListAsync();

            ViewBag.Curso = curso;
            ViewBag.Alumnos = alumnosDisponibles;
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agregar(int courseId, int userId)
        {
            var existe = await db.Enrollments
                .AnyAsync(e => e.CourseId == courseId && e.UserId == userId);

            if (!existe)
            {
                db.Enrollments.Add(new Enrollment
                {
                    CourseId = courseId,
                    UserId = userId
                });
                await db.SaveChangesAsync();
                TempData["ok"] = "Alumno matriculado correctamente.";
            }

            return RedirectToAction(nameof(Index), new { courseId });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id, int courseId)
        {
            var mat = await db.Enrollments.FindAsync(id);
            if (mat != null)
            {
                db.Enrollments.Remove(mat);
                await db.SaveChangesAsync();
                TempData["ok"] = "Matrícula eliminada.";
            }
            return RedirectToAction(nameof(Index), new { courseId });
        }
    }
}
