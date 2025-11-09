using System.ComponentModel.DataAnnotations;

namespace MiniAula.Web.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required] public string Nombre { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required] public string HashPassword { get; set; } = "";
        [Required] public string Rol { get; set; } = "estudiante";
    }
}
