using E_commerce.domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.domain.Contracts
{
    public interface IUnitOfWork
    {
        Task<int> SavaChangesAsync(CancellationToken ct = default); 
        IGenericRepository<TEntity , TKey> GetRepository<TEntity , TKey>() where TEntity : BaseEntity<TKey>;

    }
}
