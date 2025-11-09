using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniAula.Web.Models
{
    public class Course
    {
        public int Id { get; set; }
        [Required] public string Nombre { get; set; } = "";
        public string? Descripcion { get; set; }
        public int? DocenteId { get; set; }
        [ForeignKey("DocenteId")] public User? Docente { get; set; }
    }
}
