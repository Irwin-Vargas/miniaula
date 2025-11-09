using System.ComponentModel.DataAnnotations.Schema;

namespace MiniAula.Web.Models
{

    public class Enrollment
    {
        public int Id { get; set; }

        public int CourseId { get; set; }
        [ForeignKey("CourseId")] public Course? Course { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")] public User? User { get; set; }
    }
}
