using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface IRequestService : IGenericService<Request, int, RequestDto>
    {
    }
}
