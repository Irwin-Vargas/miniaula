using System.ComponentModel.DataAnnotations.Schema;

namespace MiniAula.Web.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        [ForeignKey("SessionId")] public Session? Session { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")] public User? User { get; set; }
        public DateTime MarcadoEn { get; set; } = DateTime.UtcNow;
        public string Estado { get; set; } = "asistio";
    }
}
