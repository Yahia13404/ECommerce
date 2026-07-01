using E_commerce.domain.Common;
using E_commerce.domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Specification
{
    public abstract class BaseSpecification<TEntity, TKey> : ISpecification<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        #region Criteria
        public Expression<Func<TEntity, bool>> Crieteria { get; private set; }
        protected BaseSpecification(Expression<Func<TEntity, bool>> criteria = null )
        {
            Crieteria = criteria;
        }
        #endregion

        #region Include

        public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; private set; } = [];


        public void AddInclude(Expression<Func<TEntity, object>> includeExpression)
        {

            IncludeExpressions.Add(includeExpression);
        }
        #endregion

        #region OrderBy
        public Expression<Func<TEntity, object>> OrderBy { get; private set; }
        public void AddOrderBy(Expression<Func<TEntity, object>> ? orderBy)
        => OrderBy = orderBy; 
        public Expression<Func<TEntity, object>> OrderByDesc { get; private set; }
        public void AddOrderByDesc(Expression<Func<TEntity, object>>? orderByDesc)
       => OrderBy = orderByDesc;
        #endregion

    }
}
