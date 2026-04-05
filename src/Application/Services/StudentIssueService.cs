using Application.Services.Specifications;
using Application.Shared;
using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using Shared;

namespace Services
{
    public class StudentIssueService : GenericService<StudentIssue, int, StudentIssueDto>, IStudentIssueService
    {
        public StudentIssueService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new StudentIssue
                  {
                      Id = dto.Id,
                      IssueType = dto.IssueType,
                      Describtion = dto.Description,
                      CreatedAt = dto.CreatedAt,
                      UserId = dto.UserId
                  },
                  entity => new StudentIssueDto
                  {
                      Id = entity.Id,
                      IssueType = entity.IssueType,
                      Description = entity.Describtion,
                      CreatedAt = entity.CreatedAt,
                      UserId = entity.UserId
                  }
              )
        {
        }

        public async Task<PaginatedResult<StudentIssueDto>> GetStudentsAsync(IssueQueryParams queryParams , CancellationToken cancellationToken = default)
        {
            var spec = new StudentIssueSpecification(queryParams);
            var Data = await GetAllAsync(spec, cancellationToken);
            var DataCount = Data.Count();


            var CountSpec = new StudentIssueCountSpecification(queryParams);
            var TotalData = await GetAllAsync(spec, cancellationToken);
            var TotalDataCount = TotalData.Count();

            return new PaginatedResult<StudentIssueDto>(DataCount, queryParams.PageNumber, TotalDataCount, Data);
        }


    }



}

