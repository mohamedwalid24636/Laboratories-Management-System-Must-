using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface IReportService : IGenericService<Report, int, ReportDto>
    {
    }
}
