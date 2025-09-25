using CertificateManagement.Client.Pages;
using System.ComponentModel.DataAnnotations;

namespace CertificateManagement.Dtos
{
    public class AttendeeDto
    {
        public Guid AttendeesID { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Surname { get; set; } = string.Empty;

        [Required]
        [StringLength(8, MinimumLength = 8, ErrorMessage = "Persal Number must be exactly 8 digits")]
        public string PersalNumber { get; set; } = string.Empty;

        public string EmailAddress { get; set; } = string.Empty;

        [Required]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Contact Number must be exactly 10 digits")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Contact Number must contain only digits")]
        public string ContactNumber { get; set; } = string.Empty;

        [Required]
        public string SchoolName { get; set; } = string.Empty;

        public Guid CoursesID { get; set; }    // FK as GUID
        public Courses Courses { get; set; }

        public Guid SessionsID { get; set; }

        public DateTime DateCreated { get; set; }
    }
}