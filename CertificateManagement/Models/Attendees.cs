using System;
using System.ComponentModel.DataAnnotations;

namespace TrainingManagement.Models
{
    public class Attendees
    {
        public Guid AttendeesID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string PersalNumber { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string SchoolName { get; set; } = string.Empty;

        // Foreign Keys
        public Guid CoursesID { get; set; }
        public Guid SessionsID { get; set; }

        public DateTime DateCreated { get; set; }

        // Navigation Properties
        public Sessions Sessions { get; set; }
        public Courses Courses { get; set; }  // ✅ This should be a Courses object, not string
    }
}