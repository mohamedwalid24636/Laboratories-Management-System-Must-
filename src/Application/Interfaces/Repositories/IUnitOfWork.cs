using Domain.Models;

namespace Application.Interfaces.Repositories
{
    public interface IUnitOfWork
    {

        IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>;
        Task<int> SaveChangesAsync();


    }
}
