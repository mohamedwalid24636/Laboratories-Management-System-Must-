using Application.Shared;
using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface IStudentIssueService : IGenericService<StudentIssue, int, StudentIssueDto>
    {
        public Task<PaginatedResult<StudentIssueDto>> GetStudentsAsync(IssueQueryParams queryParams, CancellationToken cancellationToken = default);
    }
}
