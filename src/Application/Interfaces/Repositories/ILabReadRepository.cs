using Domain.Models;

namespace Domain.RepositoriesAbstractions
{
    public interface ILabReadRepository
    {
        Task<IEnumerable<Lab>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Lab?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    }
}