using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace PowerGridApp.Components
{
    [Table("Meter")]
    public class Meter
    {
        [Key]
        public int MeterId { get; set; }

        [Required]
        public int ConsumerId { get; set; }

        [StringLength(50)]
        public string MeterNumber { get; set; } = string.Empty;

        public DateTime InstallationDate { get; set; }

        // Navigation
        public virtual Consumer? Consumer { get; set; }
        public virtual ICollection<MeterReading>? MeterReadings { get; set; }
    }
}
