using E_commerce.domain.Common;
using E_commerce.domain.Contracts;
using E_commerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Infrastructure.Repository
{
    public class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _Repos  = [] ; 
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
           var TypeName = typeof(TEntity).Name;
            if(_Repos.TryGetValue(TypeName , out object oldRepo)  ) 
                return (IGenericRepository<TEntity,TKey>)  oldRepo; 
            var newRpeo = new GenericRepository<TEntity , TKey>(dbContext);
            _Repos[TypeName ] = newRpeo;    
            return newRpeo;

        }

        public Task<int> SavaChangesAsync(CancellationToken ct = default)
        {
            return dbContext.SaveChangesAsync();
        }
    }
}
