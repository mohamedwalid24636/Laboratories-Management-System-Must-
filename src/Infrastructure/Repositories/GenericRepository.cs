using Domain.Models;
using Domain.RepositoriesAbstractions;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories
{

    public class GenericRepository<TEntity, TKey>(StoreDbContext _DbContext) : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task AddAsync(TEntity entity) => await _DbContext.Set<TEntity>().AddAsync(entity);

        public async Task<IEnumerable<TEntity>> GetAllAsync() => await _DbContext.Set<TEntity>().ToListAsync();

        public async Task<TEntity?> GetByIdAsync(TKey id) => await _DbContext.Set<TEntity>().FindAsync(id);

        public void Update(TEntity entity) => _DbContext.Set<TEntity>().Update(entity);

        public void Delete(TEntity entity) => _DbContext.Set<TEntity>().Remove(entity);




        // Specification Pattern Methods

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specifications)
        {
            return await SpecificationEvaluator.CreateQuery(_DbContext.Set<TEntity>(), specifications).ToListAsync();
        }



        public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specifications)
        {
            return await SpecificationEvaluator.CreateQuery(_DbContext.Set<TEntity>(), specifications).FirstOrDefaultAsync();

        }


    }
}
