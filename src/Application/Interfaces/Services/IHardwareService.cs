using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface IHardwareService : IGenericService<Hardware, int, HardwareDto>
    {
    }
}
