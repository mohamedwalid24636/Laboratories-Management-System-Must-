namespace Application.Interfaces.Services
{
    public interface IGenericService<TEntity, TKey, TDto>
    {
        Task<IEnumerable<TDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<TDto?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);
        Task<int> AddAsync(TDto dto, CancellationToken cancellationToken = default);
        Task<int> UpdateAsync(TDto dto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(TKey id, CancellationToken cancellationToken = default);
    }
}