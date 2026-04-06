using Application.DTOs.Report;
using Domain.Models;

namespace Application.Interfaces.Services
{
    public interface IReportService : IGenericService<Report, int, ReportDto>
    {
        Task<IEnumerable<ReportDto>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    }
}
