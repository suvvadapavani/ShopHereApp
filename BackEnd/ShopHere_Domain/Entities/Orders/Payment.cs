using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopHere_DomainLayer.Entities.Orders
{
    public class Payment
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } // CreditCard, PayPal, etc.
        public DateTime PaymentDate { get; set; }
    }
}
