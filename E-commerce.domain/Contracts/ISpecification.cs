using E_commerce.domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.domain.Contracts
{
    public interface ISpecification<TEntity , TKey> where TEntity : BaseEntity<TKey>
    {
        List<Expression<Func<TEntity , object>>> IncludeExpressions { get; }
        Expression<Func<TEntity, bool>>  Crieteria{ get; }
        Expression<Func<TEntity, object>> OrderBy { get; }
        Expression<Func<TEntity, object>> OrderByDesc { get; }
        int Take { get; }
        int Skip { get; }
        bool IsPaginated { get; }

    }
}
