using System.ComponentModel.DataAnnotations.Schema;

namespace MiniAula.Web.Models
{
    public class Submission
    {
        public int Id { get; set; }
        public int AssignmentId { get; set; }
        [ForeignKey("AssignmentId")] public Assignment? Assignment { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")] public User? User { get; set; }
        public string Contenido { get; set; } = "";
        public DateTime EnviadoEn { get; set; } = DateTime.UtcNow;
        public decimal? Nota { get; set; }
    }
}
