using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface ISoftwareService : IGenericService<Software, int, SoftwareDto>
    {
    }
}
