//using CertificateManagement.Client.Models;
using CertificateManagement.Client.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TrainingManagement.Models
{
    public class Sessions
    {
        [Key]
        public Guid SessionsID { get; set; }

        [Required]
        [StringLength(255)]
        public string Venue { get; set; } = string.Empty;

        [Required]
        public DateTime TrainingDate { get; set; }

        // Foreign keys
        public Guid DistrictsID { get; set; }
        public Guid CircuitsID { get; set; }

        // Navigation properties
        public virtual Districts? Districts { get; set; }
        public virtual Circuits? Circuits { get; set; }
        public virtual ICollection<SessionCourses> SessionCourses { get; set; } = new List<SessionCourses>();

        // ✅ Add this navigation property for Attendees
        public virtual ICollection<Attendees> Attendees { get; set; } = new List<Attendees>();


    }
}
