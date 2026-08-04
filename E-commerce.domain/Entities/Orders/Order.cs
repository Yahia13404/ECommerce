using E_commerce.domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.domain.Entities.Orders
{
    public class Order  :BaseEntity<Guid>
    {
        public string BuyerEmail { get; set; } = default!;
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public ICollection<OrderItem> Items { get; set; } = [];
        public OrderAddress ShippingAddress { get; set; } = default!;
        public DeliveryMethod DeliveryMethod { get; set; } = default!;

        [ForeignKey("DeliveryMethod")]
        public int DeliveryMethodId { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public string? PaymentIntentId { get; set; }

        public Decimal SubTotal { get; set; }

        public Decimal GetTotal()
        {
            return SubTotal + (DeliveryMethod?.Cost ?? 0);
        }
    }
}
