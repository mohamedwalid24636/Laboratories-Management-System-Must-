using Application.Services.Specifications;
using Application.Shared;
using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using Shared;

namespace Services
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





        public async Task<PaginatedResult<ReportDto>> GetAllReportsAsync(ReportQueryParams queryParams, CancellationToken cancellationToken = default)
        {
            var spec = new ReportIssueSpecification(queryParams);
            var Data = await GetAllAsync(spec, cancellationToken);
            var DataCount = Data.Count();

            var CountSpec = new ReportIssueCountSpecification(queryParams);
            var CountData = await GetAllAsync(spec, cancellationToken);
            var TotalCount = CountData.Count();

            return new PaginatedResult<ReportDto>(queryParams.PageNumber, queryParams.PageSize, TotalCount, Data);
        }
    }
}
