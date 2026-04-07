using Application.DTOs.Report;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

namespace Application.Services
{
    public class ReportService : GenericService<Report, int, ReportDto>, IReportService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReportService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Report
                  {
                      Id = dto.Id,
                      Description = dto.Description,
                      ImageUrl = dto.ImageUrl,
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
                      ImageUrl = entity.ImageUrl,
                      Status = entity.Status,
                      Type = entity.Type,
                      Date = entity.Date,
                      UserId = entity.UserId,
                      DeviceId = entity.DeviceId,
                      LabId = entity.LabId
                  }
              )
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ReportDto>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            var repo = _unitOfWork.GetRepository<Report, int>();
            var entities = await repo.FindAsync(r => r.UserId == userId);

            return entities.Select(entity => new ReportDto
            {
                Id = entity.Id,
                Description = entity.Description,
                ImageUrl = entity.ImageUrl,
                Status = entity.Status,
                Type = entity.Type,
                Date = entity.Date,
                UserId = entity.UserId,
                DeviceId = entity.DeviceId,
                LabId = entity.LabId
            });
        }
    }
}
