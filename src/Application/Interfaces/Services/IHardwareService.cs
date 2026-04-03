using Application.DTOs.Hardware;
using Domain.Models;

namespace Application.Interfaces.Services
{
    public interface IHardwareService : IGenericService<Hardware, int, HardwareDto>
    {
    }
}
