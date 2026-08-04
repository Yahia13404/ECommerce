using E_commerce.domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Specification
{
    public class OrderSpecification :BaseSpecification<Order, Guid>
    {
        public OrderSpecification(string email ) : base(o => o.BuyerEmail == email)
        {
            AddInclude(o => o.DeliveryMethod);
            AddInclude(o => o.Items);

            AddOrderByDesc(o => o.OrderDate);

        }
        public OrderSpecification(Guid id , string email) : base(o => o.Id == id && o.BuyerEmail == email)
        {

            
        }
    }
}
