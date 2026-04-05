using Domain.Models;
using Domain.RepositoriesAbstractions;

namespace Services.Abstractions
{
    public interface IGenericService<TEntity, TKey, TDto> where TEntity : BaseEntity<TKey>
    {
        Task<IEnumerable<TDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<TDto?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);
        Task<int> AddAsync(TDto dto, CancellationToken cancellationToken = default);
        Task<int> UpdateAsync(TDto dto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(TKey id, CancellationToken cancellationToken = default);


        /*With Specification*/
        public Task<IEnumerable<TDto>> GetAllAsync(ISpecifications<TEntity, TKey> Spec, CancellationToken cancellationToken = default);
    }
}