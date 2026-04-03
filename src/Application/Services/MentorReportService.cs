using Application.DTOs.MentorReport;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

namespace Application.Services
{
    public class MentorReportService : GenericService<MentorReport, int, MentorReportDto>, IMentorReportService
    {
        public MentorReportService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new MentorReport
                  {
                      Id = dto.Id,
                      State = dto.State,
                      RequiredSoftWare = dto.RequiredSoftWare,
                      RequiredHardWare = dto.RequiredHardWare,
                      CreatedAt = dto.CreatedAt,
                      AdminId = dto.AdminId,
                      TeatcherId = dto.TeacherId
                  },
                  entity => new MentorReportDto
                  {
                      Id = entity.Id,
                      State = entity.State,
                      RequiredSoftWare = entity.RequiredSoftWare,
                      RequiredHardWare = entity.RequiredHardWare,
                      CreatedAt = entity.CreatedAt,
                      AdminId = entity.AdminId,
                      TeacherId = entity.TeatcherId
                  }
              )
        {
        }
    }
}
