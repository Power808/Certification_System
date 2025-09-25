using System;
using System.ComponentModel.DataAnnotations;

namespace TrainingManagement.Models
{
    public class Attendees
    {
        public Guid AttendeesID { get; set; }  // PK as GUID

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Surname { get; set; } = string.Empty;

        [Required]
        [StringLength(8, MinimumLength = 8)]
        public string PersalNumber { get; set; } = string.Empty;

        [StringLength(255)]
        public string EmailAddress { get; set; } = string.Empty;

        [Required]
        [StringLength(10, MinimumLength = 10)]
        public string ContactNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string SchoolName { get; set; } = string.Empty;

        public Guid SessionsID { get; set; }   // FK as GUID
        public Sessions Sessions { get; set; }

        public Guid CoursesID { get; set; }    // FK as GUID
        public Courses Courses { get; set; }

        public DateTime DateCreated { get; set; }
    }
}