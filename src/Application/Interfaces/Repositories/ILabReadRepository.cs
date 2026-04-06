using Domain.Models;

namespace Application.Interfaces.Repositories
{
    public interface ILabReadRepository
    {
        Task<IEnumerable<Lab>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Lab?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Lab?> GetByIdForDeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Lab>> GetByCategoryIdAsync(int categoryId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Lab>> GetByBuildingIdAsync(int buildingId, CancellationToken cancellationToken = default);
    }
}