using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface IStudentIssueService : IGenericService<StudentIssue, int, StudentIssueDto>
    {
    }
}
