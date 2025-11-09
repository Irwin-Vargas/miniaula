using System.ComponentModel.DataAnnotations.Schema;

namespace MiniAula.Web.Models
{
    public class Assignment
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        [ForeignKey("CourseId")] public Course? Course { get; set; }
        public string Titulo { get; set; } = "";
        public string? Descripcion { get; set; }
        public DateTime FechaEntrega { get; set; }
    }
}
