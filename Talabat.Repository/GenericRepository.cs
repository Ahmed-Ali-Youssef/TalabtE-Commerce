using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Repositories.Contract;
using Talabat.Core.Specifications;
using Talabat.Repository.Data;

namespace Talabat.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        public GenericRepository(StoreContext _dbContext)
        {
            DbContext = _dbContext;
        }

        public StoreContext DbContext { get; }

        public async Task<IReadOnlyList<T>> GetAllAsync()
            => await DbContext.Set<T>().ToListAsync();

        public async Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> spec)
            => await ApplySpec(spec).ToListAsync();

        public async Task<T?> GetAsync(int id)
           => await DbContext.Set<T>().FindAsync(id);

        public async Task<int> GetCountAsync(ISpecification<T> spec)
            => await ApplySpec(spec).CountAsync();

        public async Task<T?> GetWithSpecAsync(ISpecification<T> spec)
          => await ApplySpec( spec).FirstOrDefaultAsync();

        private IQueryable<T> ApplySpec( ISpecification<T> spec)
           => SpecificationEvaluator<T>.GetQuery(DbContext.Set<T>(), spec);

    }
}
