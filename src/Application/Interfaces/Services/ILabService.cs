using Application.DTOs.Lab;

namespace Application.Interfaces.Services
{
    public interface ILabService
    {
        Task<IEnumerable<LabDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<LabDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<LabDto>> GetByCategoryIdAsync(int categoryId, CancellationToken cancellationToken = default);
        Task<IEnumerable<LabDto>> GetByBuildingIdAsync(int buildingId, CancellationToken cancellationToken = default);
        Task<int> AddAsync(LabCreateDto dto, CancellationToken cancellationToken = default);
        Task<int> UpdateAsync(int id, LabUpdateDto dto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
