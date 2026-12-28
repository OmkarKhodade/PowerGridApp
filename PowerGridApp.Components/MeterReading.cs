using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PowerGridApp.Components
{
    [Table("MeterReading")]
    public class MeterReading
    {
        [Key]
        public int ReadingId { get; set; }

        [Required]
        public int MeterId { get; set; }

        public DateTime ReadingDate { get; set; }

        public decimal UnitsConsumed { get; set; }

        // Navigation
        public virtual Meter? Meter { get; set; }
    }
}
