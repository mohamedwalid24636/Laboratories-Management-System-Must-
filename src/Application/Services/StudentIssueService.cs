using Application.DTOs.StudentIssue;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

namespace Application.Services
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
    }
}
