using E_commerce.domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.domain.Contracts
{
    public interface IGenericRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
        void Add(TEntity entity);
        void Update(TEntity entity);

        void Delete(TEntity entity);

        Task<TEntity?> GetByIdAsync(TKey id , CancellationToken ct = default);
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<IReadOnlyList<TEntity>> GetAllWithSpecificationAsync(ISpecification<TEntity,TKey> specification  ,CancellationToken ct = default);
        Task<TEntity?> GetByIdWithSpecificationsAsync(ISpecification<TEntity, TKey> specification , CancellationToken ct = default);
        Task<int> GetProductCountWithSpecificationAsync( ISpecification<TEntity, TKey> specification ,CancellationToken ct = default);

    }
}
