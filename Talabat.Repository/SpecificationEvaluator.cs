using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Specifications;

namespace Talabat.Repository
{
    internal static class SpecificationEvaluator<T> where T : BaseEntity
    {
        public static IQueryable<T> GetQuery(IQueryable<T> dbSet,ISpecification<T> spec) 
        {
            var query = dbSet;
            if (spec.Criteria != null)
                query =  query.Where(spec.Criteria);

            if (spec.OrderByAsc is not null)
                query = query.OrderBy(spec.OrderByAsc);

            else if (spec.OrderByDesc is not null)
                query = query.OrderByDescending(spec.OrderByDesc);

            if(spec.IsPaginationEnabled)
                query= query.Skip(spec.Skip).Take(spec.Take);

            query = spec.Includes.Aggregate(query,(currentQuery,includeExp)=>currentQuery.Include(includeExp));


            return query;
        }
    }
}
