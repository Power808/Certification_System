using System.ComponentModel.DataAnnotations;

namespace CertificateManagement.Client.Dtos
{
    public class SessionCoursesDto
    {
        public Guid SessionCourseID { get; set; }

        [Required]
        public Guid SessionsID { get; set; }

        [Required]
        public Guid CoursesID { get; set; }

        [Required]
        [StringLength(255)]
        public string CourseName { get; set; } = string.Empty;

        public DateTime DateAdded { get; set; }

        // Navigation properties for display purposes
        public string? SessionVenue { get; set; }
        public string? DistrictName { get; set; }
        public string? CircuitName { get; set; }
        public DateTime? SessionTrainingDate { get; set; }

        // Computed properties for UI display
        public string SessionDisplayName => !string.IsNullOrEmpty(SessionVenue)
            ? $"{SessionVenue} - {SessionTrainingDate?.ToString("dd MMM yyyy")}"
            : "Unknown Session";

        public string FormattedDateAdded => DateAdded.ToString("dd MMM yyyy");
    }
}