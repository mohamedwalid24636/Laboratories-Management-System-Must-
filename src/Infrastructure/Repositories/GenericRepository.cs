using Application.Interfaces.Repositories;
using Domain.Models;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Persistence.Repositories
{

    public class GenericRepository<TEntity, TKey>(StoreDbContext _DbContext) : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task AddAsync(TEntity entity) => await _DbContext.Set<TEntity>().AddAsync(entity);

        public async Task<IEnumerable<TEntity>> GetAllAsync() => await _DbContext.Set<TEntity>().ToListAsync();

        public async Task<TEntity?> GetByIdAsync(TKey id) => await _DbContext.Set<TEntity>().FindAsync(id);

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate) => await _DbContext.Set<TEntity>().FirstOrDefaultAsync(predicate);

        public async Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate) => await _DbContext.Set<TEntity>().Where(predicate).ToListAsync();

        public void Update(TEntity entity)
        {
            // Prevent "already being tracked" when the same entity was loaded earlier in the request.
            var localTrackedEntity = _DbContext.ChangeTracker
                .Entries<TEntity>()
                .FirstOrDefault(e => EqualityComparer<TKey>.Default.Equals(e.Entity.Id, entity.Id));

            if (localTrackedEntity is not null)
                localTrackedEntity.State = EntityState.Detached;

            _DbContext.Set<TEntity>().Update(entity);
        }

        public void Delete(TEntity entity) => _DbContext.Set<TEntity>().Remove(entity);

    }
}
