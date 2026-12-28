//Validation rules ke liye
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
//Database mapping ke liye
//Jaise [Table], [DatabaseGenerated]
using System.ComponentModel.DataAnnotations.Schema;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PowerGridApp.Components
{
    [Table("Consumer")]
    public class Consumer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ConsumerId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // New address fields (replaces single Address)
        [Required]
        [StringLength(50)]
        public string HouseNo { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string AddressLine1 { get; set; } = string.Empty;

        [StringLength(255)]
        public string? AddressLine2 { get; set; }

        //[Required]
        [StringLength(100)]
        public string District { get; set; } = string.Empty;

        //[Required]
        [StringLength(100)]
        public string State { get; set; } = string.Empty;

        //[Required]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        //[Required]
        [StringLength(20)]
        public string PostalCode { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Landmark { get; set; }

        //[Required]
        [StringLength(20)]
        public string PhoneNo { get; set; } = string.Empty;

        [StringLength(150)]
        public string? EmailAddress { get; set; }

        // Navigation properties

         //   virtual → Lazy loading support
        // ICollection<Meter> → One‑to‑Many relationship
        public virtual ICollection<Meter>? Meters { get; set; }
        public virtual ICollection<Bill>? Bills { get; set; }
        public virtual ICollection<Outage>? Outages { get; set; }
    }
}
