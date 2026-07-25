using E_commerce.domain.Common;
using E_commerce.domain.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Infrastructure.Repository
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity , TKey>(IQueryable<TEntity> InputQuery , ISpecification<TEntity , TKey> specification )
            where TEntity : BaseEntity<TKey>
        {
            var query = InputQuery;
            if (specification.IncludeExpressions.Count > 0)
            {

                query = specification.IncludeExpressions.Aggregate(query,(current , expression) =>  current.Include(expression));
                
                
            }

            if (specification.Crieteria != null)
            {
                query = query.Where(specification.Crieteria);
            }
            if (specification.OrderBy is not  null)
            {
                query = query.OrderBy(specification.OrderBy);
            }
            if (specification.OrderByDesc is not null)
            {
                query = query.OrderByDescending(specification.OrderByDesc);
            }
            if(specification.IsPaginated)
            {
                query = query.Skip(specification.Skip).Take(specification.Take);
            }   
            return query; 

        }
    }
}
