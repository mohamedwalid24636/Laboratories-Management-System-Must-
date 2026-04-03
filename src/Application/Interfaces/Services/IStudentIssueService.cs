using Application.DTOs.StudentIssue;
using Domain.Models;

namespace Application.Interfaces.Services
{
    public interface IStudentIssueService : IGenericService<StudentIssue, int, StudentIssueDto>
    {
    }
}
