using Application.DTOs.Request;
using Domain.Models;

namespace Application.Interfaces.Services
{
    public interface IRequestService : IGenericService<Request, int, RequestDto>
    {
        Task<IEnumerable<RequestDto>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    }
}
