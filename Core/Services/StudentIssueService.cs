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
                      AdminId = dto.AdminId,
                      UserId = dto.UserId
                  },
                  entity => new StudentIssueDto
                  {
                      Id = entity.Id,
                      IssueType = entity.IssueType,
                      Description = entity.Describtion,
                      CreatedAt = entity.CreatedAt,
                      AdminId = entity.AdminId,
                      UserId = entity.UserId
                  }
              )
        {
        }
    }
}
