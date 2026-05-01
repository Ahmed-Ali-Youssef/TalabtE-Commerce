using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;

namespace Talabat.Core.Specifications
{
    public interface ISpecification<T> where T : BaseEntity
    {
         Expression<Func<T,bool>> Criteria { get; set; }
         List<Expression<Func<T,object>>> Includes { get; set; }
         Expression<Func<T, object>> OrderByAsc { get; set; }
         Expression<Func<T, object>> OrderByDesc { get; set; }
         int Take { get; set; }
         int Skip { get; set; }
         bool IsPaginationEnabled { get; set; }

        void ApplyPagination(int pageSize, int pageIndex);
    }
}
