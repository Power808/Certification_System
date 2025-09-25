using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainingManagement.Models
{
    public class SessionCourses
    {
        [Key]
        public Guid SessionCourseID { get; set; }

        [Required]
        public Guid SessionsID { get; set; }

        [Required]
        public Guid CoursesID { get; set; }

        public virtual Sessions Sessions { get; set; } = null!;
        public virtual Courses Courses { get; set; } = null!;
    }
}
