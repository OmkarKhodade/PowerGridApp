using System;
using System.Collections.Generic;
using System.Text;

namespace PowerGridApp.Components
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int BillId { get; set; }
        public virtual Bill? Bill { get; set; }

        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public string PaymentMethod { get; set; } = "Online Wallet"; // Dummy method
        public string TransactionStatus { get; set; } = "Success"; // For dummy flow
    }
}
