using E_commerce.domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.domain.Entities.Products
{
    public class ProductsType:BaseEntity<int>
    {
        public string Name { get; set; } = null!;

    }
}
