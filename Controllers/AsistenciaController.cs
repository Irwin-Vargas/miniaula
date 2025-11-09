using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniAula.Web.Models;

namespace MiniAula.Web.Controllers
{
    [Authorize]
    public class AsistenciaController(AppDbContext db) : Controller
    {
        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        private string CurrentRole =>
            User.FindFirstValue(ClaimTypes.Role) ?? "";



        [Authorize(Roles = "admin,docente")]
        [HttpGet]
        public async Task<IActionResult> Marcar(int? sessionId = null)
        {
            var sesionesQuery = db.Sessions
                .Include(s => s.Course)
                .OrderByDescending(s => s.FechaInicio);

            if (CurrentRole == "docente" && CurrentUserId.HasValue)
            {
                sesionesQuery = sesionesQuery
                    .Where(s => s.Course!.DocenteId == CurrentUserId.Value)
                    .OrderByDescending(s => s.FechaInicio);
            }

            var sesiones = await sesionesQuery.ToListAsync();
            ViewBag.Sesiones = sesiones;
            ViewBag.SessionId = sessionId;

            if (!sessionId.HasValue)
            {
                return View(Enumerable.Empty<Enrollment>());
            }

            var sesion = await db.Sessions
                .Include(s => s.Course)
                .FirstOrDefaultAsync(s => s.Id == sessionId.Value);

            if (sesion == null) return NotFound();

            var alumnos = await db.Enrollments
                .Where(e => e.CourseId == sesion.CourseId)
                .Include(e => e.User)
                .OrderBy(e => e.User!.Nombre)
                .ToListAsync();

            ViewBag.Sesion = sesion;
            return View(alumnos);
        }

        [Authorize(Roles = "admin,docente")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(int sessionId, int userId)
        {
            var sesion = await db.Sessions.FindAsync(sessionId);
            if (sesion == null) return NotFound();

            var yaExiste = await db.Attendances.AnyAsync(a =>
                a.SessionId == sessionId && a.UserId == userId);

            if (!yaExiste)
            {
                db.Attendances.Add(new Attendance
                {
                    SessionId = sessionId,
                    UserId = userId,
                    Estado = "asistio",
                    MarcadoEn = DateTime.UtcNow
                });
                await db.SaveChangesAsync();
                TempData["ok"] = "Asistencia registrada.";
            }
            else
            {
                TempData["ok"] = "El alumno ya tiene asistencia para esta sesión.";
            }

            return RedirectToAction(nameof(Marcar), new { sessionId });
        }



        [HttpGet]
        public async Task<IActionResult> Historial(int? courseId = null)
        {
            var role = CurrentRole;
            var userId = CurrentUserId;

            IQueryable<Attendance> query = db.Attendances
                .Include(a => a.Session)!.ThenInclude(s => s.Course)
                .Include(a => a.User);

            if (role == "estudiante" && userId.HasValue)
            {

                query = query.Where(a => a.UserId == userId.Value);
            }
            else if (role == "docente" && userId.HasValue)
            {

                query = query.Where(a => a.Session!.Course!.DocenteId == userId.Value);
            }


            if (courseId.HasValue)
            {
                query = query.Where(a => a.Session!.CourseId == courseId.Value);
            }

            var listado = await query
                .OrderByDescending(a => a.Session!.FechaInicio)
                .ToListAsync();


            IQueryable<Course> qCursos;

            if (role == "estudiante" && userId.HasValue)
            {
                qCursos = db.Enrollments
                    .Where(e => e.UserId == userId.Value)
                    .Select(e => e.Course!);
            }
            else if (role == "docente" && userId.HasValue)
            {
                qCursos = db.Courses.Where(c => c.DocenteId == userId.Value);
            }
            else
            {
                qCursos = db.Courses;
            }

            var cursos = await qCursos
                .Distinct()
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            ViewBag.Cursos = cursos;
            ViewBag.CourseId = courseId;
            ViewBag.Role = role;

            return View(listado);
        }
    }
}
