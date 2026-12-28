using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PowerGridApp.Components
{
    public enum PaymentStatus { PENDING, PAID }

    [Table("Bill")]
    public class Bill
    {
        [Key]
        public int BillId { get; set; }

        [Required]
        public int ConsumerId { get; set; }

        public DateTime BillingDate { get; set; }

        public decimal UnitsConsumed { get; set; }

        public decimal TotalAmount { get; set; }

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.PENDING;

        // Navigation
        public virtual Consumer? Consumer { get; set; }
    }
}
