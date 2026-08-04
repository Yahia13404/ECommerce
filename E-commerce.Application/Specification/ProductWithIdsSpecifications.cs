using E_commerce.domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Specification
{
    public class ProductWithIdsSpecifications:BaseSpecification<Product , int>
    {
        public ProductWithIdsSpecifications(IEnumerable<int> Ids)
            : base(p => Ids.Contains(p.Id))
        {

            
        }
    }
}
