//using Microsoft.AspNetCore.Http;
//using CertificateManagement.Client.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainingManagement.Models
{
    public class Schools
    {
        [Key]
        public Guid SchoolsID { get; set; }

        [Required]
        [ForeignKey("Circuits")]
        public Guid CircuitID { get; set; }

        [Required]
        [StringLength(255)]
        public string SchoolName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string EmisNumber { get; set; } = string.Empty;

        // Navigation properties
        public virtual Circuits Circuits { get; set; } = null!;
        //public virtual ICollection<Sessions> Sessions { get; set; } = new List<Sessions>();
    }
}
