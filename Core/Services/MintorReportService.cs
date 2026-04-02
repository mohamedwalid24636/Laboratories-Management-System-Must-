using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using Shared;

namespace Services
{
    public class MintorReportService : GenericService<MintorReport, int, MintorReportDto>, IMintorReportService
    {
        public MintorReportService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new MintorReport
                  {
                      Id = dto.Id,
                      State = dto.State,
                      RequiredSoftWare = dto.RequiredSoftWare,
                      RequiredHardWare = dto.RequiredHardWare,
                      CreatedAt = dto.CreatedAt,
                      AdminId = dto.AdminId,
                      TeatcherId = dto.TeacherId
                  },
                  entity => new MintorReportDto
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
