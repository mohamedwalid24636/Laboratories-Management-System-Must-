using Application.DTOs.MentorReport;
using Domain.Models;

namespace Application.Interfaces.Services
{
    public interface IMentorReportService : IGenericService<MentorReport, int, MentorReportDto>
    {
    }
}
