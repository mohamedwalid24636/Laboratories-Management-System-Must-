using Domain.Models;
using Domain.RepositoriesAbstractions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery, ISpecifications<TEntity, TKey> specifications) where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery;

            #region Apply criteria             

            if (specifications.Criteria != null)
            {
                query = query.Where(specifications.Criteria);
            }

            #endregion

            #region Apply OrderBy

            if (specifications.OrderBy != null)
                query = query.OrderBy(specifications.OrderBy);

            if (specifications.OrderByDescending != null)
                query = query.OrderBy(specifications.OrderByDescending);

            #endregion

            #region Apply includes

            // <-- ByAggregate Function --> 

            if (specifications.IncludeExpressions != null && specifications.IncludeExpressions.Count > 0)
            {
                query = specifications.IncludeExpressions.Aggregate(query, (CurrentQuery, IncludeExp) => CurrentQuery.Include(IncludeExp));
            }


            // Aggregate ( Seek => "The Start", CurrentQuery , New Part That Will Be Added)


            #endregion

            #region Apply Pagination 

            if (specifications.IsPagination)
            {
                query = query.Skip(specifications.Skip).Take(specifications.Take);
            }

            #endregion

            return query;
        }
    }
}
