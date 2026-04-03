using Application.DTOs.Report;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

namespace Application.Services
{
    public class ReportService : GenericService<Report, int, ReportDto>, IReportService
    {
        public ReportService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Report
                  {
                      Id = dto.Id,
                      Description = dto.Description,
                      Status = dto.Status,
                      Type = dto.Type,
                      Date = dto.Date,
                      UserId = dto.UserId,
                      DeviceId = dto.DeviceId,
                      LabId = dto.LabId
                  },
                  entity => new ReportDto
                  {
                      Id = entity.Id,
                      Description = entity.Description,
                      Status = entity.Status,
                      Type = entity.Type,
                      Date = entity.Date,
                      UserId = entity.UserId,
                      DeviceId = entity.DeviceId,
                      LabId = entity.LabId
                  }
              )
        {
        }
    }
}
