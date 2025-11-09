using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniAula.Web.Models;

namespace MiniAula.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _db;

        public HomeController(ILogger<HomeController> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        private string CurrentRole =>
            User.FindFirstValue(ClaimTypes.Role) ?? "";

        public async Task<IActionResult> Index()
        {
            var vm = new DashboardViewModel
            {
                Role = CurrentRole,
                NombreUsuario = User.Identity?.Name ?? "Invitado"
            };

            var nowUtc = DateTime.UtcNow;
            var today = nowUtc.Date;
            var userId = CurrentUserId;

            if (vm.Role == "docente" && userId.HasValue)
            {
                vm.CursosDocente = await _db.Courses
                    .CountAsync(c => c.DocenteId == userId.Value);

                vm.TareasActivasDocente = await _db.Assignments
                    .CountAsync(a => a.Course!.DocenteId == userId.Value &&
                                     a.FechaEntrega > nowUtc);

                vm.SesionesHoyDocente = await _db.Sessions
                    .CountAsync(s => s.Course!.DocenteId == userId.Value &&
                                     s.FechaInicio.Date == today);
            }
            else if (vm.Role == "estudiante" && userId.HasValue)
            {
                vm.CursosAlumno = await _db.Enrollments
                    .CountAsync(e => e.UserId == userId.Value);


                var pendientes = await (
                    from a in _db.Assignments
                    join e in _db.Enrollments on a.CourseId equals e.CourseId
                    where e.UserId == userId.Value
                          && a.FechaEntrega > nowUtc
                          && !_db.Submissions.Any(s =>
                              s.AssignmentId == a.Id && s.UserId == userId.Value)
                    select a
                ).CountAsync();

                vm.TareasPendientesAlumno = pendientes;

                var cursosIds = _db.Enrollments
                    .Where(e => e.UserId == userId.Value)
                    .Select(e => e.CourseId)
                    .Distinct();

                var sesionesTotales = await _db.Sessions
                    .CountAsync(s => cursosIds.Contains(s.CourseId) &&
                                     s.FechaInicio <= nowUtc);

                if (sesionesTotales > 0)
                {
                    var asistencias = await _db.Attendances
                        .Include(a => a.Session)
                        .CountAsync(a =>
                            a.UserId == userId.Value &&
                            a.Session!.FechaInicio <= nowUtc &&
                            a.Estado.ToLower() == "asistio");

                    vm.AsistenciaGeneralAlumno = (double)asistencias / sesionesTotales * 100.0;
                }
                else
                {
                    vm.AsistenciaGeneralAlumno = 0;
                }
            }
            else if (vm.Role == "admin")
            {
                vm.TotalUsuarios = await _db.Users.CountAsync();
                vm.TotalCursos = await _db.Courses.CountAsync();
                vm.TotalTareas = await _db.Assignments.CountAsync();
            }

            return View(vm);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
