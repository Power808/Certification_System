using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainingManagement.Models
{
    public class Circuits
    {
        [Key]
        public Guid CircuitsID { get; set; }

        [Required]
        public string CircuitName { get; set; } = string.Empty;

        public Guid DistrictsID { get; set; }
        public virtual Districts Districts { get; set; } = null!;

        // Navigation properties
        
        public virtual ICollection<Schools> Schools { get; set; } = new List<Schools>();
    }
}
