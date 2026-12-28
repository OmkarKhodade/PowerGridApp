using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PowerGridApp.Components
{
    [Table("ComplianceReport")]
    public class ComplianceReport
    {
        [Key]
        public int ReportId { get; set; }

        public DateTime ReportDate { get; set; }

        public decimal TotalUnitsConsumed { get; set; }

        public decimal RevenueGenerated { get; set; }

        [StringLength(255)]
        public string? Remarks { get; set; }
    }
}
