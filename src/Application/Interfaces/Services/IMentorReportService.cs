using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface IMentorReportService : IGenericService<MentorReport, int, MentorReportDto>
    {
    }
}
