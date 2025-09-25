namespace CertificateManagement.Dtos
{
    public class SessionDto
    {
        public Guid SessionsID { get; set; }
        public string Venue { get; set; } = string.Empty;
        public DateTime TrainingDate { get; set; }

        public Guid DistrictsID { get; set; }
        public string DistrictName { get; set; } = string.Empty;

        public Guid CircuitsID { get; set; }
        public string CircuitName { get; set; } = string.Empty;

        // Courses for AddCourses page
        public List<CourseDto> Courses { get; set; } = new List<CourseDto>();
    }

}
