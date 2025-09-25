using Microsoft.AspNetCore.Components.Server.Circuits;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TrainingManagement.Models
{
    public class Districts
    {
        [Key]
        public Guid DistrictsID { get; set; }

        [Required]
        public string DistrictName { get; set; } = string.Empty;

        // Navigation property
        public virtual ICollection<Circuits> Circuits { get; set; } = new List<Circuits>();
    }
}
