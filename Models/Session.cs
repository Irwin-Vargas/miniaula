using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniAula.Web.Models
{
    public class Session
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        [ForeignKey("CourseId")] public Course? Course { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string? Codigo6 { get; set; }
        public DateTime? CodigoExpiraEn { get; set; }
    }
}
