using CertificateManagement.Client.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TrainingManagement.Models
{
    public class Courses
    {
        [Key]
        public Guid CoursesID { get; set; }

        [Required]
        public string CourseName { get; set; } = string.Empty;

        // Navigation property for many-to-many with Sessions
        public virtual ICollection<SessionCourses> SessionCourses { get; set; } = new List<SessionCourses>();

        public ICollection<Attendees> Attendees { get; set; } = new List<Attendees>();

    }
}
