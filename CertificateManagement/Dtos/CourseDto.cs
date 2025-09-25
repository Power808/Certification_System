using TrainingManagement.Models;

namespace CertificateManagement.Dtos
{
    public class CourseDto
    {
        public Guid CoursesID { get; set; }
        public string CourseName { get; set; } = string.Empty;

        //  for session-specific course assignment
        public Guid SessionsID { get; set; }
    }

}
