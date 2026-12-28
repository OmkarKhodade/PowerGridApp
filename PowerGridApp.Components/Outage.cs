using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PowerGridApp.Components
{
    public enum OutageStatus { REPORTED, IN_PROGRESS, RESTORED }

    [Table("Outage")]
    public class Outage
    {
        [Key]
        public int OutageId { get; set; }

        [Required]
        public int ConsumerId { get; set; }

        public DateTime OutageDate { get; set; }

        public DateTime? RestorationDate { get; set; }

        public OutageStatus Status { get; set; } = OutageStatus.REPORTED;

        // Navigation
        public virtual Consumer? Consumer { get; set; }
    }
}
