using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.domain.Common
{
    public class BaseEntity<TKey>
    {
        public TKey Id { get; set; } = default!;


    } 
}
