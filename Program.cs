using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using MiniAula.Web.Models;

var builder = WebApplication.CreateBuilder(args);

// MVC + EF
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    var cs = builder.Configuration.GetConnectionString("Default");
    opt.UseNpgsql(cs);
});

// 🔐 Autenticación por cookies
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opt =>
    {
        opt.LoginPath = "/Account/Login";
        opt.LogoutPath = "/Account/Logout";
        opt.AccessDeniedPath = "/Account/AccessDenied";
        opt.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// 🔧 Crear BD y hacer seeding básico
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Users.Any())
    {
        static string Hash(string plain)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plain));
            return Convert.ToHexString(bytes);
        }

        var admin = new User
        {
            Nombre = "Administrador",
            Email = "admin@miniaula.test",
            HashPassword = Hash("Admin123*"),
            Rol = "admin"
        };

        var docente = new User
        {
            Nombre = "Docente Demo",
            Email = "docente@miniaula.test",
            HashPassword = Hash("Docente123*"),
            Rol = "docente"
        };

        var estudiante = new User
        {
            Nombre = "Alumno Demo",
            Email = "alumno@miniaula.test",
            HashPassword = Hash("Alumno123*"),
            Rol = "estudiante"
        };

        db.Users.AddRange(admin, docente, estudiante);
        db.SaveChanges();

        // Curso demo asignado al docente
        var curso = new Course
        {
            Nombre = "Introducción a Programación",
            Descripcion = "Curso de ejemplo",
            DocenteId = docente.Id
        };
        db.Courses.Add(curso);
        db.SaveChanges();

        // Matricular al alumno demo en el curso de ejemplo
        db.Enrollments.Add(new Enrollment
        {
            CourseId = curso.Id,
            UserId = estudiante.Id
        });
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
