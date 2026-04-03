using Application.DTOs.Software;
using Domain.Models;

namespace Application.Interfaces.Services
{
    public interface ISoftwareService : IGenericService<Software, int, SoftwareDto>
    {
    }
}
